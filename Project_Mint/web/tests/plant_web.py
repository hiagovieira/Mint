"""Árvore: API autenticada, hierarquia local e isolamento de fontes."""
from smoke_web import Smoke

t=Smoke()
try:
    t.start()
    t.expect(t.request('GET','/api/plant-tree'),401,'arvore exige sessao')
    t.login()
    tree=t.expect(t.request('GET','/api/plant-tree'),200,'planta local vazia')
    assert tree['source']=='local' and tree['blocks']==[] and all(not rows for rows in tree['tables'].values())
    m=t.expect(t.request('POST','/api/MACHINERY',{'MachineNumber':1,'MachineName':'Linha A'}),201,'linha')
    c=t.expect(t.request('POST','/api/COMPONENTS',{'ComponentName':'Motor','MachineryID':m['MachineID']}),201,'equipamento')
    l=t.expect(t.request('POST','/api/LUBRICANTS',{'LubricantName':'Graxa'}),201,'lubrificante')
    p=t.expect(t.request('POST','/api/TRANSPONDERS',{'TransponderName':'Mancal','PointType':1,'ComponentID':c['ComponentID'],'LubricantsID':l['LubricantID']}),201,'ponto')
    tree=t.expect(t.request('GET','/api/plant-tree'),200,'hierarquia da planta')
    assert set(tree['tables'])=={'MACHINERY','COMPONENTS','TRANSPONDERS'}
    assert tree['tables']['COMPONENTS'][0]['MachineryID']==m['MachineID']
    assert tree['tables']['TRANSPONDERS'][0]['ComponentID']==c['ComponentID']
    assert tree['tables']['TRANSPONDERS'][0]['TransponderID']==p['TransponderID']
    assert tree['restricted']==[]
    t.expect(t.request('GET','/api/plant-tree',extra_headers={'X-Mint-Source':'sqlserver'}),503,'sem fallback silencioso do SQL para local')
    t.expect(t.request('POST','/api/session/logout',{}),200,'logout')
    t.expect(t.request('GET','/api/plant-tree'),401,'arvore protegida apos logout')
    print(f'PASSOU: {t.checks} verificacoes da arvore; dados temporarios em {t.directory}')
finally:
    t.stop()
