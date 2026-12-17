"""Tracking uses isolated files; no real module, SQL writes or firmware commands."""
import datetime
import json
import os
import subprocess
from pathlib import Path
from smoke_web import Smoke

t=Smoke()
device='12345678-1234-1234-1234-123456789abc'
other_device='12345678-1234-1234-1234-123456789abd'
def create(entity,body):
    return t.expect(t.request('POST','/api/'+entity,body),201,'fixture '+entity)
def ingest(run,records,expected=200,**extra):
    return t.expect(t.request('POST',f'/api/tracking/run/{run}/records',dict(records=records,deviceId=device,**extra)),expected,'ingest '+str(expected))
def get(run):
    result=t.expect(t.request('GET','/api/tracking/run/'+run),200,'tracking snapshot')
    # Response clock is deliberately volatile; immutable operational state is not.
    if 'timing' in result:
        datetime.datetime.fromisoformat(result['timing'].pop('serverNow'))
    return result
try:
    t.start()
    t.expect(t.request('GET','/api/tracking/bootstrap'),401,'authenticated tracking')
    t.login()
    m=create('MACHINERY',dict(MachineName='Area A',MachineNumber=1))
    c=create('COMPONENTS',dict(ComponentName='Equipment A',MachineryID=m['MachineID']))
    l=create('LUBRICANTS',dict(LubricantName='Grease'))
    base=dict(ComponentID=c['ComponentID'],LubricantsID=l['LubricantID'],GreaseQuantity=10,GreaseTolerance=1,MachineStatus='Stopped',PointType=1,Status='ACTIVATED',GreaseUnit='gr')
    p=create('TRANSPONDERS',dict(base,TransponderName='Point A',RFID='101'))
    p2=create('TRANSPONDERS',dict(base,TransponderName='Point B',RFID='102'))
    g=create('GROUP_TRANSPONDERS',dict(Nom='Group',ListeNumMachine=str(m['MachineID']),NumLubrifiant=l['LubricantID'],EtatMachine='Stopped',Status='ACTIVATED'))
    plan=create('SCHEDULES',dict(SchedulesName='Test route',PlannedDate='2026-12-04',GroupTransponderID=str(g['NumGroupTransponder']),Status='ACTIVATED'))
    bootstrap=t.expect(t.request('GET','/api/tracking/bootstrap'),200,'installation identity before module registration')
    system_id=bootstrap['system']['id'];assert len(system_id)==36
    # Seed only this temporary server, with a synthetic trusted issuer; never bypass production validation.
    t.stop()
    public_key=t.directory/'test-issuer.pem'
    test_dll=Path(__file__).resolve().parents[2]/'tests/ModuleLicensing/bin/Debug/net10.0/MintLicensingTests.dll'
    if not test_dll.exists():
        raise RuntimeError('Build tests/ModuleLicensing/MintLicensingTests.csproj before tracking HTTP tests.')
    subprocess.run(['dotnet',str(test_dll),'--seed-client',str(t.directory/'store'/'Licensing'),system_id,str(public_key),'777','778','888'],check=True)
    os.environ['MINT_VIJA_PUBLIC_KEY_FILE']=str(public_key)
    t.start();t.login()
    module=create('MODULE',dict(ModuleName='Test module',NumSerie='777',Statut='ACTIVATED'))
    disabled=create('MODULE',dict(ModuleName='Disabled',NumSerie='778',Statut='DISABLED'))
    bootstrap=t.expect(t.request('GET','/api/tracking/bootstrap'),200,'choices')
    assert len(bootstrap['planning'])==1 and len(bootstrap['modules'])==1
    system_id=bootstrap['system']['id'];assert len(system_id)==36
    body=dict(planningId=plan['PlanningID'],moduleId=module['IdModule'])
    t.expect(t.request('POST','/api/tracking/start',dict(body,planningId='bad')),400,'typed planning id')
    t.expect(t.request('POST','/api/tracking/start',dict(body,moduleId=disabled['IdModule'])),409,'disabled module denied')
    run=t.expect(t.request('POST','/api/tracking/start',body),200,'start immutable route')
    rid=run['id'];assert len(run['points'])==2 and not run['events'] and run['baseline'] is None
    assert run['systemId']==system_id
    settings_url=f'/api/tracking/run/{rid}/connection'
    t.expect(t.request('POST',settings_url,dict(moduleIp='8.8.8.8',mode='browser')),400,'connection rejects public IP')
    t.expect(t.request('POST',settings_url,dict(moduleIp='192.168.25.33',mode='bad')),400,'connection rejects unknown mode')
    t.expect(t.request('POST',settings_url,dict(moduleIp='192.168.25.33',mode='browser')),200,'save shared connection settings')
    assert get(rid)['connectionSettings']['moduleIp']=='192.168.25.33'

    t.expect(t.request('POST',f'/api/tracking/run/{rid}/bind',dict(deviceId=device,deviceName='Wrong system',systemId='different-system')),409,'binding cannot cross systems')
    ingest(rid,[],409)
    bound=t.expect(t.request('POST',f'/api/tracking/run/{rid}/bind',dict(deviceId=device,deviceName='Phone A')),200,'bind phone to module and route')
    assert bound['collector']['name']=='Phone A' and bound['collector']['online'] and 'deviceId' not in bound['collector']
    module_read_url=f'/api/tracking/run/{rid}/module-read'
    t.expect(t.request('POST',module_read_url,dict(deviceId=other_device)),409,'route Wi-Fi bridge rejects unbound device before hardware access')
    t.expect(t.request('POST',module_read_url,dict(deviceId=device,ip='192.168.25.71')),400,'bridge target cannot be supplied by client')
    t.expect(t.request('POST',module_read_url,dict(deviceId=device,probe='yes')),400,'bridge probe must be boolean')
    t.expect(t.request('POST',module_read_url,dict(deviceId=device)),409,'browser-only route cannot implicitly switch to server bridge')
    diagnostic_url=f'/api/tracking/run/{rid}/collector-failure'
    t.expect(t.request('POST',diagnostic_url,dict(deviceId=other_device,message='Unbound')),409,'unbound collector cannot report transport state')
    t.expect(t.request('POST',diagnostic_url,dict(deviceId=device,message='')),400,'empty collector diagnosis rejected')
    t.expect(t.request('POST',diagnostic_url,dict(deviceId=device,message='Phone could not reach module Wi-Fi')),200,'phone transport failure visible to desktop')
    failed=get(rid)
    assert failed['collectorDiagnostic']['message']=='Phone could not reach module Wi-Fi' and failed.get('lastCollectedAt') is None and failed['baseline'] is None
    assert failed['lubricator'] is None and failed['performingLubrication'] is None,'Diagnostic never fabricates module/operator activity'
    t.expect(t.request('POST',f'/api/tracking/run/{rid}/bind',dict(deviceId=other_device,deviceName='Phone B')),409,'concurrent phone denied')
    t.expect(t.request('POST',f'/api/tracking/run/{rid}/bind',dict(deviceId='bad',deviceName='Phone B')),400,'invalid device denied')
    t.expect(t.request('POST',f'/api/tracking/run/{rid}/records',dict(records=[],deviceId=other_device)),409,'unbound sender denied')
    duplicate=t.expect(t.request('POST','/api/tracking/start',body),200,'create second observation')
    t.expect(t.request('POST',f'/api/tracking/run/{duplicate["id"]}/bind',dict(deviceId=other_device,deviceName='Phone B')),409,'same module cannot collect in two routes')
    old=dict(Tag='101',Quantidade=10,Usuario='OP')
    baseline=ingest(rid,[old]);assert baseline['baseline'] and not baseline['events']
    assert baseline['collectorDiagnostic'] is None,'Actual validated reading clears the previous transport failure'
    assert baseline['lubricator'] is None and baseline['performingLubrication'] is None
    assert baseline['lastRecordLubricator']=='OP' and baseline['moduleStatus']['state']=='unsupported'
    live=dict(version=1,serial='777',bootId='boot0001',sequence=1,uptimeMs=1000,userId='6000000001',userName='Carlos',lubricating=True,mode='route')
    sample=datetime.datetime.now(datetime.timezone.utc).isoformat()
    observed=ingest(rid,[old],serial='777',moduleStatus=live,moduleStatusCollectedAt=sample)
    assert observed['lubricator']=='Carlos' and observed['performingLubrication'] is True
    assert observed['lastRecordLubricator']=='OP'
    before_live=get(rid)
    ingest(rid,[old],409,serial='777',moduleStatus=dict(live,serial='888'),moduleStatusCollectedAt=sample)
    assert get(rid)==before_live,'Wrong status serial must not mutate the observation'
    binary_reply=json.loads((Path(__file__).resolve().parents[2]/'tests/fixtures/module-status-v2-emulated.json').read_text(encoding='utf-8'))
    binary_status=binary_reply['result']['ModuleStatus']
    observed=ingest(rid,[old],serial='777',moduleStatus=binary_status,moduleStatusCollectedAt=datetime.datetime.now(datetime.timezone.utc).isoformat())
    assert observed['lubricator']=='Carlos' and observed['performingLubrication'] is True
    assert observed['moduleStatus']['source']=='direct-snapshot-v134' and observed['moduleStatus']['mode']=='unknown'
    # Canonical key order does not turn the initial register into a new event.
    assert not ingest(rid,[dict(Usuario='OP',Quantidade=10,Tag='101')])['events']
    b=dict(Tag='102',Quantidade=10,Usuario='OP')
    result=ingest(rid,[old,b]);assert len(result['events'])==1 and result['events'][0]['pointId']==p2['TransponderID'] and result['events'][0]['status']=='done'
    assert len(ingest(rid,[old,b])['events'])==1,'Replay is idempotent'
    issue=dict(Tag='102',Quantidade=0,Usuario='OP')
    result=ingest(rid,[old,b,issue]);assert result['events'][-1]['status']=='issue'
    unknown=dict(Tag='NOT-IN-ROUTE',Quantidade=10)
    result=ingest(rid,[old,b,issue,unknown]);assert result['events'][-1]['status']=='unmatched' and result['events'][-1]['pointId'] is None
    before=get(rid);ingest(rid,[old,b,issue,unknown],409,serial='wrong');assert get(rid)==before
    ingest(rid,[],409);assert get(rid)==before,'Buffer reset does not fabricate events'
    ingest(rid,[old,b,issue,unknown,dict(Tag='bad')],400);assert get(rid)==before
    ingest(rid,[dict(Tag='new',Quantidade=10)]*4,409);assert get(rid)==before
    # A second identical register is a distinct occurrence, without duplicating replay.
    result=ingest(rid,[old,b,issue,unknown,old]);assert result['events'][-1]['pointId']==p['TransponderID']
    assert ingest(rid,[old,b,issue,unknown,old])['eventCount']==4
    t.expect(t.request('GET','/api/tracking/run/'+rid,extra_headers={'X-Mint-Source':'sqlserver'}),404,'source isolation')
    t.expect(t.request('GET','/api/tracking/run/not-a-guid'),400,'path validation')
    html=t.expect(t.request('GET','/api/tracking/collector?ip=192.168.25.33'),200,'local browser collector')
    assert 'tracking-collector.js' in html and 'http://192.168.25.33' in t.last_headers['Content-Security-Policy']
    assert "frame-ancestors 'self'" in t.last_headers['Content-Security-Policy']
    t.expect(t.request('GET','/api/tracking/collector?ip=8.8.8.8'),400,'public IP collector denied')
    t.expect(t.request('POST','/api/tracking/read',{}),409,'test source cannot operate real module')
    before=get(rid);t.stop();t.start();t.login();assert get(rid)==before,'Tracking survives process restart'
    # Advance the fixture's last-seen timestamp, not the real server clock.
    saved=t.directory/'store'/'RouteTracking'/'local'/f'{rid}.json'
    stored=json.loads(saved.read_text(encoding='utf-8'))
    stored['collector']['lastSeenAt']=(datetime.datetime.now(datetime.timezone.utc)-datetime.timedelta(seconds=61)).isoformat()
    saved.write_text(json.dumps(stored),encoding='utf-8')
    assert not get(rid)['collector']['online'],'No new data for 60 seconds is displayed offline'
    rebound=t.expect(t.request('POST',f'/api/tracking/run/{rid}/bind',dict(deviceId=other_device,deviceName='Replacement phone')),200,'replace offline collector')
    assert rebound['collector']['name']=='Replacement phone' and rebound['eventCount']==4
    ingest(rid,[old,b,issue,unknown,old],409)
    result=t.expect(t.request('POST',f'/api/tracking/run/{rid}/records',dict(records=[old,b,issue,unknown,old],deviceId=other_device)),200,'replacement resumes without losing baseline')
    assert result['eventCount']==4
    desktop=t.client
    def enroll(route,device_id):
        code=t.expect(t.request('POST',f'/api/tracking/run/{route}/phone-code',{},client=desktop),200,'generate single use phone code')['code']
        client=t.new_client()
        t.expect(t.request('POST','/api/session/login',dict(password=t.password,phone=True,deviceId=device_id,deviceName='Field phone',pairingCode=code),client=client),200,'enroll phone at login')
        return client
    first_phone=enroll(rid,other_device);t.client=first_phone
    assert get(rid)['connectionSettings']['moduleIp']=='192.168.25.33','Generating phone code preserves shared IP'
    # Fake GPS fixtures only: no real location permission or hardware access.
    def gps(**fields):
        return dict(latitude=-19.47,longitude=-42.53,accuracy=12,capturedAt=datetime.datetime.now(datetime.timezone.utc).isoformat(),**fields)
    def phone(location=None,consent=True):
        return dict(deviceId=other_device,deviceName='GPS phone',requiresLocation=True,locationConsent=consent,location=location or gps())
    base_url=f'/api/tracking/run/{rid}'
    t.expect(t.request('POST',base_url+'/bind',phone(consent=False)),400,'GPS consent mandatory')
    t.expect(t.request('POST',base_url+'/bind',dict(deviceId=other_device,deviceName='GPS phone',requiresLocation='yes')),400,'location flag is boolean')
    located=t.expect(t.request('POST',base_url+'/bind',phone()),200,'bind with explicit GPS consent')
    assert located['locationSharing']['live'] and located['location']['accuracy']==12
    assert 'deviceId' not in located['locationSharing'] and len(located['locationTrail'])==1
    payload=dict(deviceId=other_device,locationConsent=True,location=gps())
    located=t.expect(t.request('POST',base_url+'/location',payload),200,'GPS shared with observers')
    assert get(rid)['location']==located['location']
    for field,value in [('latitude',91),('longitude',181),('accuracy',-1),('latitude','-19.47'),('capturedAt','invalid'),('capturedAt',(datetime.datetime.now(datetime.timezone.utc)-datetime.timedelta(minutes=3)).isoformat()),('capturedAt',(datetime.datetime.now(datetime.timezone.utc)+datetime.timedelta(minutes=3)).isoformat())]:
        t.expect(t.request('POST',base_url+'/location',dict(payload,location=dict(gps(),**{field:value}))),400,'invalid GPS '+field)
    t.expect(t.request('POST',base_url+'/location',dict(payload,locationConsent=False)),400,'GPS cannot submit without consent')
    t.expect(t.request('POST',base_url+'/location',dict(payload,deviceId=device)),409,'another device cannot submit GPS')
    t.expect(t.request('POST',base_url+'/records',dict(records=[old,b,issue,unknown,old],deviceId=other_device)),200,'phone records accepted with fresh GPS')
    stopped=t.expect(t.request('POST',base_url+'/location/stop',dict(deviceId=other_device)),200,'revoke location sharing')
    assert not stopped['locationSharing']['live'] and not stopped['locationSharing']['active'] and stopped['location']
    t.expect(t.request('POST',base_url+'/records',dict(records=[old,b,issue,unknown,old],deviceId=other_device)),409,'phone records paused after GPS revocation')
    t.expect(t.request('POST',base_url+'/location',dict(payload,location=gps())),409,'in-flight GPS cannot restart revoked consent')
    t.expect(t.request('POST',base_url+'/bind',phone()),200,'explicit reauthorization resumes GPS')
    t.expect(t.request('POST',base_url+'/location',dict(payload,location=dict(gps(),capturedAt=(datetime.datetime.now(datetime.timezone.utc)-datetime.timedelta(seconds=10)).isoformat()))),409,'older location cannot replace newer fix')
    stored=json.loads(saved.read_text(encoding='utf-8'))
    stored['location']['capturedAt']=(datetime.datetime.now(datetime.timezone.utc)-datetime.timedelta(seconds=91)).isoformat()
    saved.write_text(json.dumps(stored),encoding='utf-8')
    assert not get(rid)['locationSharing']['live']
    t.expect(t.request('POST',base_url+'/records',dict(records=[old,b,issue,unknown,old],deviceId=other_device)),409,'stale GPS pauses phone collection')
    t.expect(t.request('POST',base_url+'/location',dict(payload,location=gps())),200,'fresh GPS resumes sharing')
    before=get(rid);t.stop();t.start();t.login();assert get(rid)['location']==before['location'],'GPS persists on restart'
    assert get(rid)['systemId']==system_id,'System identity persists on restart'
    t.client=desktop
    area_b=create('MACHINERY',dict(MachineName='Area B',MachineNumber=2))
    equipment_b=create('COMPONENTS',dict(ComponentName='Equipment B',MachineryID=area_b['MachineID']))
    point_b=create('TRANSPONDERS',dict(base,ComponentID=equipment_b['ComponentID'],TransponderName='Area B point',RFID='201'))
    group_b=create('GROUP_TRANSPONDERS',dict(Nom='Group B',ListeNumMachine=str(area_b['MachineID']),NumLubrifiant=l['LubricantID'],EtatMachine='Stopped',Status='ACTIVATED'))
    plan_b=create('SCHEDULES',dict(SchedulesName='Area B route',PlannedDate='2026-12-04',GroupTransponderID=str(group_b['NumGroupTransponder']),Status='ACTIVATED'))
    second_module=create('MODULE',dict(ModuleName='Second module',NumSerie='888',Statut='ACTIVATED'))
    second_route=t.expect(t.request('POST','/api/tracking/start',dict(planningId=plan_b['PlanningID'],moduleId=second_module['IdModule'],areaId=area_b['MachineID'])),200,'area B has its own module route')
    assert second_route['areaId']==area_b['MachineID'] and second_route['areaName']=='Area B'
    second_url=f'/api/tracking/run/{second_route["id"]}'
    t.expect(t.request('POST',second_url+'/bind',dict(deviceId=other_device,deviceName='Same phone',systemId=system_id)),409,'one phone cannot collect for two modules at once')
    t.client=enroll(second_route['id'],device)
    t.expect(t.request('POST',second_url+'/bind',dict(deviceId=device,deviceName='Phone for module 888',systemId=system_id,requiresLocation=True,locationConsent=True,location=gps())),200,'second phone pairs independently')
    t.expect(t.request('POST',second_url+'/bind',dict(deviceId=device,deviceName='Phone for module 888',systemId=system_id,areaId=m['MachineID'])),409,'phone cannot bind route from another area')
    t.expect(t.request('POST','/api/tracking/start',dict(body,areaId='bad')),400,'typed area id')
    t.expect(t.request('POST','/api/tracking/start',dict(body,areaId=99999)),409,'unknown area denied')
    t.expect(t.request('POST','/api/tracking/start',dict(body,areaId=area_b['MachineID'])),409,'unrelated area has no route points')
    mixed=create('SCHEDULES',dict(SchedulesName='Two areas',PlannedDate='2026-12-04',GroupTransponderID=str(g['NumGroupTransponder'])+';'+str(group_b['NumGroupTransponder']),Status='ACTIVATED'))
    t.expect(t.request('POST','/api/tracking/start',dict(body,planningId=mixed['PlanningID'])),409,'multi-area plan requires explicit area')
    scoped=t.expect(t.request('POST','/api/tracking/start',dict(body,planningId=mixed['PlanningID'],areaId=area_b['MachineID'])),200,'multi-area plan snapshot is restricted to selected area')
    assert len(scoped['points'])==1 and scoped['points'][0]['pointId']==point_b['TransponderID']
    t.expect(t.request('POST',second_url+'/records',dict(deviceId=device,records=[])),200,'baseline for second area')
    t.expect(t.request('POST',second_url+'/records',dict(deviceId=device,records=[old])),200,'foreign area record does not complete local point')
    assert get(second_route['id'])['events'][0]['status']=='unmatched'
    t.expect(t.request('POST',second_url+'/records',dict(deviceId=device,records=[old,dict(Tag='201',Quantidade=10)])),200,'correct area point completes independently')
    fleet=t.expect(t.request('GET','/api/tracking/fleet'),200,'desktop fleet of module phone bindings')
    by_id={r['id']:r for r in fleet['runs']}
    assert fleet['system']['id']==system_id
    assert by_id[rid]['serial']=='777' and by_id[second_route['id']]['serial']=='888'
    assert by_id[rid]['done']==1 and by_id[rid]['total']==2 and by_id[rid]['nextPoint']=='Point B'
    assert by_id[second_route['id']]['collector']['name']=='Phone for module 888'
    assert by_id[second_route['id']]['locationSharing']['live'] and 'deviceId' not in by_id[rid]['collector']
    assert by_id[second_route['id']]['done']==1 and by_id[second_route['id']]['total']==1 and by_id[second_route['id']]['areaName']=='Area B'
    only_a=t.expect(t.request('GET','/api/tracking/fleet?areaId='+str(m['MachineID'])),200,'desktop area A filter')
    assert only_a['runs'] and all(r['areaId']==m['MachineID'] for r in only_a['runs'])
    only_b=t.expect(t.request('GET','/api/tracking/fleet?areaId='+str(area_b['MachineID'])),200,'desktop area B filter')
    assert only_b['runs'] and all(r['areaId']==area_b['MachineID'] for r in only_b['runs'])
    t.expect(t.request('GET','/api/tracking/fleet?areaId=bad'),400,'invalid area filter denied')
    # Enrollment survives logout/restart and does not grant another module.
    phone_client=t.client
    t.stop();t.start()
    t.expect(t.request('POST','/api/session/logout',{}),200,'phone logout retains enrollment')
    t.expect(t.request('POST','/api/session/login',dict(password=t.password,phone=True)),200,'phone login without code after restart')
    session=t.expect(t.request('GET','/api/session'),200,'persistent enrollment session')
    assert session['phoneLinked'] and session['phoneBinding']['moduleId']==second_module['IdModule']
    t.expect(t.request('POST',base_url+'/bind',dict(deviceId=other_device,deviceName='Wrong module',requiresLocation=True,locationConsent=True,location=gps())),403,'registered phone cannot collect another module')
    # Same enrollment follows a new planning route in the same area/module.
    previous=t.directory/'store'/'RouteTracking'/'local'/f"{second_route['id']}.json"
    row=json.loads(previous.read_text());row['collector']['lastSeenAt']=(datetime.datetime.now(datetime.timezone.utc)-datetime.timedelta(seconds=61)).isoformat();previous.write_text(json.dumps(row))
    new_run=t.expect(t.request('POST','/api/tracking/start',dict(planningId=plan_b['PlanningID'],moduleId=second_module['IdModule'],areaId=area_b['MachineID']),client=desktop),200,'new route keeps module area scope')
    t.expect(t.request('POST',f"/api/tracking/run/{new_run['id']}/bind",dict(deviceId=device,deviceName='Same enrolled phone',requiresLocation=True,locationConsent=True,location=gps())),200,'same phone starts new route without another code')
    t.client=desktop
    t.expect(t.request('POST',second_url+'/phone-code',{}),409,'one enrolled phone per module')
    t.expect(t.request('POST',second_url+'/phone-revoke',{}),200,'desktop revokes phone')
    t.expect(t.request('POST',second_url+'/location',dict(deviceId=device,locationConsent=True,location=gps()),client=phone_client),403,'revocation immediately blocks location')
    assert not t.expect(t.request('GET','/api/session',client=phone_client),200,'revoked registration status')['phoneLinked']
    code=t.expect(t.request('POST',second_url+'/phone-code',{}),200,'replacement code')['code']
    assert len(code)==8 and code.isdigit()
    registry=(t.directory/'store'/'PhonePairings'/'local'/f"{second_module['IdModule']}.json").read_text()
    assert code not in registry and 'salt' in registry and 'hash' in registry
    fresh=t.new_client()
    t.expect(t.request('POST','/api/session/login',dict(password=t.password,phone=True,deviceId=device,deviceName='Replacement',pairingCode=code),client=fresh),200,'replacement enrolls')
    cookies=';'.join(t.last_headers.get_all('Set-Cookie',[])).lower()
    assert 'sli.phone.v1' in cookies and 'httponly' in cookies and 'samesite=strict' in cookies
    t.expect(t.request('POST','/api/session/login',dict(password=t.password,phone=True,deviceId=other_device,deviceName='Replay',pairingCode=code),client=t.new_client()),409,'single use enrollment code cannot replay')
    independent=Smoke()
    try:
        independent.start();independent.login();separate=independent.expect(independent.request('GET','/api/tracking/fleet'),200,'separate system')
        assert separate['system']['id']!=system_id and not separate['runs']
        independent.expect(independent.request('GET','/api/tracking/run/'+rid),404,'different server cannot see this route')
    finally:
        independent.stop()
    print(f'PASS: {t.checks} tracking checks; no hardware access')
finally:
    t.stop()
