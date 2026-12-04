"""Testes das funções migradas; só processos/dados temporários do teste."""
import concurrent.futures
import copy
import json
import secrets
from smoke_web import Smoke


class Workflows(Smoke):
    def create(self, name, body):
        return self.expect(self.request('POST','/api/'+name,body),201,'criar '+name)

    def rows(self, name):
        return self.request('GET','/api/'+name)[1]['items']

    def version(self, name, key):
        return self.request('GET','/api/'+name)[1]['versions'][str(key)]

    def run(self):
        self.start()
        anon=self.new_client()
        for path in ['/api/files/backup','/api/files/MACHINERY/csv','/api/workflows/calendar?month=2026-12','/api/workflows/statistics','/api/workflows/route/1']:
            self.expect(self.request('GET',path,client=anon),401,'função protegida '+path)
        self.login()
        machine=self.create('MACHINERY',{'MachineNumber':1,'MachineName':'L1 / Seção'})
        component=self.create('COMPONENTS',{'ComponentName':'M1 / Motor','MachineryID':machine['MachineID']})
        lubricant=self.create('LUBRICANTS',{'LubricantName':'Óleo A'})
        lubricant2=self.create('LUBRICANTS',{'LubricantName':'Graxa B'})
        base={'TransponderName':'Motor / Mancal','ComponentID':component['ComponentID'],'LubricantsID':lubricant['LubricantID'],
            'MachineStatus':'Stopped','RFID':'POINT-01','GreaseQuantity':10,'GreaseTolerance':10,'RefPressure':20,'PressureTolerance':20,
            'Interval':2,'IntervalUnit':'Semaine(s)','IntervalTolerance':14,'GreaseUnit':'g'}
        point=self.create('TRANSPONDERS',base)
        for field,value in [('GreaseTolerance',11),('PressureTolerance',21),('IntervalTolerance',15),('Interval',0),('PointType',3)]:
            invalid=dict(base,RFID='INVALID-'+field,TransponderName='Inválido '+field)
            invalid[field]=value
            self.expect(self.request('POST','/api/TRANSPONDERS',invalid),400,'limite '+field)
        for unit,multiplier in [('Jour(s)',1),('Semaine(s)',7),('Mois',31),('Année(s)',365)]:
            invalid=dict(base,RFID='U-'+unit,Interval=1,IntervalUnit=unit,IntervalTolerance=multiplier+1)
            self.expect(self.request('POST','/api/TRANSPONDERS',invalid),400,'tolerância unidade '+unit)
        groupBody={'Nom':'Rota A','ListeNumMachine':str(machine['MachineID']),'NumLubrifiant':lubricant['LubricantID'],'EtatMachine':'Stopped','Status':'ACTIVATED'}
        group=self.create('GROUP_TRANSPONDERS',groupBody)
        assert self.rows('TRANSPONDERS')[0]['RoadsID']==group['NumGroupTransponder']
        self.checks+=1
        second=self.create('GROUP_TRANSPONDERS',dict(groupBody,Nom='Rota B'))
        assert self.rows('TRANSPONDERS')[0]['RoadsID']==group['NumGroupTransponder'],'Grupo roubou vínculo'
        self.checks+=1
        for bad in [f'{machine["MachineID"]};{machine["MachineID"]}','999999']:
            self.expect(self.request('POST','/api/GROUP_TRANSPONDERS',dict(groupBody,Nom='Inválido',ListeNumMachine=bad)),400,'lista de máquinas inválida')
        incompatible=self.create('GROUP_TRANSPONDERS',dict(groupBody,Nom='Incompatível',NumLubrifiant=lubricant2['LubricantID']))
        request={'name':'Rota mensal','start':'2026-01-31','frequency':'monthly','every':1,'count':3,'groups':[group['NumGroupTransponder']],'weekdays':[]}
        key='series-'+secrets.token_hex(8)
        header={'Idempotency-Key':key}
        preview=self.expect(self.request('POST','/api/workflows/recurrence?preview=true',request,extra_headers=header),200,'prévia mensal')
        assert preview['dates']==['2026-01-31','2026-02-28','2026-03-28']
        assert self.rows('SCHEDULES')==[]
        generated=self.expect(self.request('POST','/api/workflows/recurrence',request,extra_headers=header),200,'gerar série')
        assert generated['created']==3
        replay=self.expect(self.request('POST','/api/workflows/recurrence',request,extra_headers=header),200,'repetir mesma operação')
        assert replay['replayed'] and replay['created']==0 and replay['ids']==generated['ids']
        self.expect(self.request('POST','/api/workflows/recurrence',dict(request,count=4),extra_headers=header),409,'mesma chave conteúdo diferente')
        self.expect(self.request('POST','/api/workflows/recurrence',request,extra_headers={'Idempotency-Key':'another-key-111'}),409,'série duplicada chave diferente')
        self.expect(self.request('POST','/api/workflows/recurrence',dict(request,groups=[group['NumGroupTransponder'],incompatible['NumGroupTransponder']]),extra_headers={'Idempotency-Key':'incompatible-11'}),400,'grupos incompatíveis')
        for changes in [{'every':0},{'count':367},{'frequency':'weekly','weekdays':[]},{'until':'2025-01-01'}]:
            self.expect(self.request('POST','/api/workflows/recurrence',dict(request,**changes),extra_headers={'Idempotency-Key':'invalid-1111'}),400,'recorrência inválida '+str(changes))
        daily=dict(request,name='Dias úteis',start='2026-12-04',frequency='daily',count=3,weekdays=[1,2,3,4,5])
        result=self.expect(self.request('POST','/api/workflows/recurrence?preview=true',daily,extra_headers={'Idempotency-Key':'daily-preview-11'}),200,'dias úteis')
        assert result['dates']==['2026-12-04','2026-12-07','2026-12-08']
        leap=dict(request,name='Bissexto',start='2024-02-29',frequency='yearly',count=3)
        result=self.expect(self.request('POST','/api/workflows/recurrence?preview=true',leap,extra_headers={'Idempotency-Key':'leap-preview-11'}),200,'ano bissexto')
        assert result['dates']==['2024-02-29','2025-02-28','2026-02-28']
        week=dict(request,name='Semanas',start='2026-12-01',frequency='weekly',every=2,count=3,weekdays=[2])
        result=self.expect(self.request('POST','/api/workflows/recurrence?preview=true',week,extra_headers={'Idempotency-Key':'week-preview-11'}),200,'intervalo semanal')
        assert result['dates']==['2026-12-01','2026-12-15','2026-12-29']
        until=dict(request,name='Até',start='2026-12-01',frequency='days',count=10,every=1,until='2026-12-02')
        result=self.expect(self.request('POST','/api/workflows/recurrence?preview=true',until,extra_headers={'Idempotency-Key':'until-preview-11'}),200,'término inclusivo')
        assert result['dates']==['2026-12-01','2026-12-02']
        extreme=dict(request,name='Limite',start='9999-12-31',frequency='days',count=2)
        self.expect(self.request('POST','/api/workflows/recurrence?preview=true',extreme,extra_headers={'Idempotency-Key':'max-date-preview'}),400,'data extrema controlada')
        concurrent_request=dict(request,name='Concorrente',start='2027-01-01',frequency='days',count=2)
        concurrentKey={'Idempotency-Key':'concurrent-'+secrets.token_hex(8)}
        with concurrent.futures.ThreadPoolExecutor(max_workers=2) as pool:
            # Um opener próprio por thread com sessão autenticada.
            a,b=pool.map(lambda _: self.request('POST','/api/workflows/recurrence',concurrent_request,extra_headers=concurrentKey),[0,1])
        assert a[0]==b[0]==200 and sorted([a[1]['created'],b[1]['created']])==[0,2]
        self.checks+=1
        calendar=self.expect(self.request('GET','/api/workflows/calendar?month=2026-02'),200,'agenda mensal')
        assert len(calendar['items'])==1 and calendar['items'][0]['PlannedDate']=='2026-02-28'
        self.expect(self.request('GET','/api/workflows/calendar?month=2026-13'),400,'mês inválido')
        report=self.expect(self.request('GET','/api/workflows/route/'+str(generated['ids'][0])),200,'relatório de rota')
        assert report['kind']=='rota-planejada' and len(report['points'])==1
        assert report['totals'][0]['quantity']==10 and report['totals'][0]['unit']=='g'
        self.expect(self.request('POST',f'/api/workflows/status/TRANSPONDERS/{point["TransponderID"]}',{'active':False},version=self.version('TRANSPONDERS',point['TransponderID'])),200,'desativação reversível')
        report=self.request('GET','/api/workflows/route/'+str(generated['ids'][0]))[1]
        assert report['points']==[]
        self.expect(self.request('POST',f'/api/workflows/status/TRANSPONDERS/{point["TransponderID"]}',{'active':True},version=self.version('TRANSPONDERS',point['TransponderID'])),200,'reativação')
        template=self.expect(self.request('GET','/api/files/MACHINERY/csv?template=true'),200,'modelo CSV')
        assert 'MachineName' in template and 'MachineID' not in template
        self.expect(self.request('POST','/api/files/MACHINERY/csv',{'csv':'MachineNumber;MachineName\r\n2;"Linha; com ""aspas""\nsegunda linha"\r\n'}),200,'importação CSV multiline')
        replayCsv='MachineNumber;MachineName\n3;Nova linha\n3;Nova linha\n'
        imported=self.expect(self.request('POST','/api/files/MACHINERY/csv',{'csv':replayCsv}),200,'duplicação no mesmo lote CSV')
        assert imported['created']==1 and imported['skipped']==1
        imported=self.expect(self.request('POST','/api/files/MACHINERY/csv',{'csv':replayCsv}),200,'reimportação idempotente CSV')
        assert imported['created']==0 and imported['skipped']==2
        before=len(self.rows('MACHINERY'))
        file_before=(self.directory/'store/demo-data.json').read_bytes()
        self.expect(self.request('POST','/api/files/MACHINERY/csv',{'csv':'MachineNumber;MachineName\n4;Não deve persistir\n1;Conflito\n'}),409,'lote CSV atômico')
        assert len(self.rows('MACHINERY'))==before
        assert (self.directory/'store/demo-data.json').read_bytes()==file_before,'Lote inválido modificou disco'
        self.expect(self.request('POST','/api/files/MACHINERY/csv',{'csv':'MachineNumber;MachineName\n4;"sem fim'}),400,'CSV malformado')
        self.create('MACHINERY',{'MachineNumber':5,'MachineName':'=1+1'})
        exported=self.expect(self.request('GET','/api/files/MACHINERY/csv'),200,'exportar CSV')
        assert "'=1+1" in exported,'Fórmula CSV não neutralizada'
        roundtrip=self.expect(self.request('POST','/api/files/MACHINERY/csv',{'csv':exported}),200,'reimportar exportação protegida')
        assert roundtrip['created']==0
        backup=self.expect(self.request('GET','/api/files/backup'),200,'backup consistente')
        assert backup['format']=='mint-web' and backup['version']==1
        assert all(e in backup['tables'] for e in ['MACHINERY','GROUP_TRANSPONDERS','SCHEDULES'])
        assert '__requests' in backup['tables'] and len(backup['tables']['__requests'])==2
        assert self.password not in json.dumps(backup)
        stats=self.expect(self.request('GET','/api/workflows/statistics'),200,'estatísticas locais')
        assert stats['source']=='cadastros-locais' and stats['pointsWithoutGroup']==0
        countsBefore=self.request('GET','/api/summary')[1]
        self.stop();self.client=self.new_client();self.start();self.login()
        assert self.request('GET','/api/summary')[1]==countsBefore
        replay=self.expect(self.request('POST','/api/workflows/recurrence',request,extra_headers=header),200,'idempotência após reinício')
        assert replay['created']==0 and replay['ids']==generated['ids']
        gid=group['NumGroupTransponder']
        self.expect(self.request('POST',f'/api/workflows/status/GROUP_TRANSPONDERS/{gid}',{'active':False},version=self.version('GROUP_TRANSPONDERS',gid)),200,'desativar grupo sem apagar vínculos')
        new_point=self.create('TRANSPONDERS',dict(base,RFID='POINT-02',TransponderName='Motor / Outro ponto'))
        assert new_point['RoadsID']==second['NumGroupTransponder'],'Grupo inativo recebeu novo ponto'
        assert self.rows('TRANSPONDERS')[0]['RoadsID']==gid,'Desativar grupo roubou vínculo existente'
        replay=self.expect(self.request('POST','/api/workflows/recurrence',request,extra_headers=header),200,'replay após grupo desativado')
        assert replay['created']==0
        self.expect(self.request('POST','/api/workflows/recurrence',dict(request,name='Grupo inativo'),extra_headers={'Idempotency-Key':'disabled-group-11'}),400,'novo planejamento recusa grupo desativado')
        self.expect(self.request('POST','/api/SCHEDULES',{'SchedulesName':'Manual inválido','PlannedDate':'2026-12-01','GroupTransponderID':str(gid)}),400,'cadastro manual também recusa grupo desativado')
        report=self.request('GET','/api/workflows/route/'+str(generated['ids'][0]))[1]
        assert report['points']==[],'Relatório inclui grupo desativado'
        self.stop();self.client=self.new_client();self.start();self.login()
        assert self.rows('TRANSPONDERS')[0]['RoadsID']==gid


if __name__=='__main__':
    test=Workflows()
    print('Evidências:',test.directory,flush=True)
    try:
        test.run()
        print(f'PASSOU: {test.checks} verificações funcionais e invariantes adicionais.')
    finally:
        test.stop()
        print('Dados/logs preservados:',test.directory,flush=True)
