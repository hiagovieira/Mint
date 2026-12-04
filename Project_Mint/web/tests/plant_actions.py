"""Operações atômicas da árvore em dados temporários; não grava SQL."""
from smoke_web import Smoke

t=Smoke()
def tree():
    return t.expect(t.request('GET','/api/plant-tree'),200,'snapshot da planta')
def action(payload,status=200,version=None):
    version=version or tree()['version']
    return t.expect(t.request('POST','/api/plant-tree/action',payload,version=version),status,payload['action']+' '+payload['entity'])
def create(entity,values,parent=None):
    return action(dict(action='create',entity=entity,values=values,parentEntity=parent[0] if parent else '',parentId=parent[1] if parent else 0))['id']
try:
    t.start();t.login()
    t.expect(t.request('POST','/api/plant-tree/action',dict(action='create',entity='MACHINERY',values={'MachineNumber':1,'MachineName':'Sem versao'})),428,'versao obrigatoria')
    m=create('MACHINERY',{'MachineNumber':1,'MachineName':'Linha A'})
    other=create('MACHINERY',{'MachineNumber':2,'MachineName':'Linha B'})
    c=create('COMPONENTS',{'ComponentName':'Motor'},('MACHINERY',m))
    l=t.expect(t.request('POST','/api/LUBRICANTS',{'LubricantName':'Graxa'}),201,'lubrificante')['LubricantID']
    block=create('TRANSPONDERS',{'TransponderName':'Bloco','LubricantsID':l,'MachineStatus':'Stopped','PointType':2},('COMPONENTS',c))
    child=create('TRANSPONDERS',{'TransponderName':'Saida','GreaseQuantity':2},('TRANSPONDERS',block))
    point=create('TRANSPONDERS',{'TransponderName':'Mancal','LubricantsID':l,'MachineStatus':'Stopped','PointType':1,'RFID':'tag-unica'},('COMPONENTS',c))
    snap=tree();assert len(snap['blocks'])==2
    assert {(str(block),'-1'),(str(child),str(block))}=={(link['child'],link['parent']) for link in snap['blocks']}
    old=snap['version']
    copied=action(dict(action='copy',entity='TRANSPONDERS',id=point,parentEntity='COMPONENTS',parentId=c),version=old)
    action(dict(action='copy',entity='TRANSPONDERS',id=point,parentEntity='COMPONENTS',parentId=c),412,version=old)
    snap=tree();copied_row=next(p for p in snap['tables']['TRANSPONDERS'] if p['TransponderID']==copied['id'])
    assert copied_row['RFID'] is None and copied_row['LastLubricationDate'] is None
    block_copy=action(dict(action='copy',entity='TRANSPONDERS',id=block,parentEntity='COMPONENTS',parentId=c))
    assert block_copy['changed']==2
    snap=tree();assert any(link['parent']==str(block_copy['id']) for link in snap['blocks'])
    comp_copy=action(dict(action='copy',entity='COMPONENTS',id=c,parentEntity='MACHINERY',parentId=other))
    snap=tree();new_points=[p for p in snap['tables']['TRANSPONDERS'] if p['ComponentID']==comp_copy['id']]
    assert len(new_points)==6 and len({p['TransponderID'] for p in new_points})==6
    assert all(p['RFID'] is None for p in new_points)
    assert len([link for link in snap['blocks'] if int(link['child']) in {p['TransponderID'] for p in new_points}])==4
    # Destino incompatível não cria registros ou vínculos parciais.
    other_c=create('COMPONENTS',{'ComponentName':'Outro motor'},('MACHINERY',other))
    before=tree()
    action(dict(action='copy',entity='TRANSPONDERS',id=point,parentEntity='TRANSPONDERS',parentId=next(p['TransponderID'] for p in new_points if any(link['child']==str(p['TransponderID']) and link['parent']=='-1' for link in before['blocks']))),409)
    assert tree()==before
    action(dict(action='create',entity='COMPONENTS',parentEntity='MACHINERY',parentId=999999,values={'ComponentName':'Invalido'}),404)
    assert tree()==before
    action(dict(action='deactivate',entity='MACHINERY',id=m),409)
    result=action(dict(action='deactivate',entity='MACHINERY',id=m,cascade=True))
    assert result['changed']==8  # linha + equipamento + seis pontos
    snap=tree();assert next(r for r in snap['tables']['MACHINERY'] if r['MachineID']==m)['MachineStatut']=='DISABLED'
    assert all(p['Status']=='DISABLED' for p in snap['tables']['TRANSPONDERS'] if p['ComponentID']==c)
    action(dict(action='reactivate',entity='MACHINERY',id=m,cascade=True))
    action(dict(action='detach',entity='TRANSPONDERS',id=child))
    snap=tree();assert not any(link['child']==str(child) for link in snap['blocks'])
    assert next(p for p in snap['tables']['TRANSPONDERS'] if p['TransponderID']==child)['PointType']==1
    # Editar diretamente por outra tela não pode quebrar um bloco.
    page=t.items('TRANSPONDERS')
    row=next(p for p in page if p['TransponderID']==block_copy['id']);row=dict(row,ComponentID=other_c)
    version=t.request('GET','/api/TRANSPONDERS')[1]['versions'][str(row['TransponderID'])]
    t.expect(t.request('PUT',f'/api/TRANSPONDERS/{row["TransponderID"]}',row,version=version),409,'edicao generica preserva vinculos')
    action(dict(action='detach',entity='TRANSPONDERS',id=block),400)
    action(dict(action='copy',entity='MACHINERY',id=m,parentId=0),400)
    t.expect(t.request('POST','/api/plant-tree/action',{'action':'edit','entity':'TRANSPONDERS','id':'invalido'}),400,'tipos invalidos')
    group=t.expect(t.request('POST','/api/GROUP_TRANSPONDERS',{'Nom':'Rota','ListeNumMachine':str(m),'NumLubrifiant':l,'EtatMachine':'Stopped'}),201,'grupo da linha')['NumGroupTransponder']
    action(dict(action='group-add',entity='MACHINERY',id=m,parentEntity='GROUP_TRANSPONDERS',parentId=group),409)
    action(dict(action='group-remove',entity='MACHINERY',id=m,parentEntity='GROUP_TRANSPONDERS',parentId=group))
    assert not any(p['RoadsID']==group for p in tree()['tables']['TRANSPONDERS'])
    action(dict(action='group-add',entity='MACHINERY',id=m,parentEntity='GROUP_TRANSPONDERS',parentId=group))
    assert any(p['RoadsID']==group for p in tree()['tables']['TRANSPONDERS'])
    # Retirada da última linha deixa grupo vazio válido, como no legado.
    action(dict(action='group-remove',entity='MACHINERY',id=m,parentEntity='GROUP_TRANSPONDERS',parentId=group))
    before=tree();t.stop();t.start();t.login();assert tree()==before
    print(f'PASSOU: {t.checks} verificacoes de acoes e invariantes. Dados/logs: {t.directory}')
finally:
    t.stop()
