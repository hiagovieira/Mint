"""Opt-in: verifica conexão REAL somente leitura, sem DML/DDL ou credenciais na saída."""
import argparse
import os
from smoke_web import Smoke

parser=argparse.ArgumentParser()
parser.add_argument('--live',action='store_true',help='Autoriza consultas no SQL configurado no desktop local')
args=parser.parse_args()
if not args.live:parser.error('Use --live para a verificação real somente leitura.')
username=os.environ.get('MINT_TEST_LEGACY_USERNAME')
password=os.environ.get('MINT_TEST_LEGACY_PASSWORD')
if username is None or password is None:
    parser.error('Configure MINT_TEST_LEGACY_USERNAME e MINT_TEST_LEGACY_PASSWORD em memória com uma conta de consulta completa. Não use senha local. Alternativa: tests/legacy_login.ps1 -UsarCredencialExistente.')
os.environ['MINT_SQL_USE_LEGACY_CONFIG']='true'
test=Smoke()
source={'X-Mint-Source':'sqlserver'}
try:
    test.start()
    test.expect(test.request('POST','/api/session/login',{'username':username,'password':password}),200,'login legado')
    anon=test.new_client()
    test.expect(test.request('GET','/api/database/status',client=anon),401,'status SQL exige autenticação')
    status=test.expect(test.request('GET','/api/database/status'),200,'status SQL')
    assert status.get('connected') is True,status
    assert status['readOnly'] is True
    print('SQL conectado:',status['database'],'|',status['version'],'|',status['transport'],flush=True)
    catalog=test.expect(test.request('GET','/api/catalog',extra_headers=source),200,'catálogo SQL')
    assert catalog['mode']=='sqlserver' and catalog['readOnly']
    before=test.expect(test.request('GET','/api/summary',extra_headers=source),200,'contagens SQL')
    planning_id=None
    for entity in catalog['entities']:
        name=entity['name']
        page=test.expect(test.request('GET','/api/'+name+'?take=2',extra_headers=source),200,'consulta SQL '+name)
        assert page['readOnly'] and page['source']=='sqlserver' and len(page['items'])<=2
        assert page['total']==before['counts'][name]
        print(name,':',page['total'],'registro(s)',flush=True)
        if name=='SCHEDULES' and page['items']:planning_id=page['items'][0][entity['idField']]
    for path in ['/api/MACHINERY','/api/workflows/recurrence','/api/workflows/status/MACHINERY/1','/api/files/MACHINERY/csv']:
        result=test.expect(test.request('POST',path,{},extra_headers=source),403,'bloqueio de gravação '+path)
        assert 'somente leitura' in result['error']
    test.expect(test.request('PUT','/api/MACHINERY/1',{},extra_headers=source),403,'bloqueio PUT SQL')
    test.expect(test.request('GET','/api/files/backup',extra_headers=source),409,'backup local não pode se passar por backup SQL')
    test.expect(test.request('GET','/api/USERS',extra_headers=source),403,'tabela fora da lista permitida')
    test.expect(test.request('GET','/api/MACHINERY?take=1001',extra_headers=source),400,'paginação SQL limitada')
    test.expect(test.request('GET','/api/workflows/statistics',extra_headers=source),200,'estatísticas SQL')
    test.expect(test.request('GET','/api/workflows/calendar?month=2026-12',extra_headers=source),200,'agenda SQL')
    if planning_id:test.expect(test.request('GET','/api/workflows/route/'+str(planning_id),extra_headers=source),200,'relatório planejado SQL')
    after=test.expect(test.request('GET','/api/summary',extra_headers=source),200,'contagens SQL após testes')
    assert before==after,'As contagens mudaram durante o teste; pode haver outro usuário gravando no desktop.'
    local=test.expect(test.request('GET','/api/summary'),200,'dados locais permanecem separados')
    assert all(n==0 for n in local['counts'].values())
    print(f'PASSOU: {test.checks} verificações SQL somente leitura. Sem DML ou DDL.',flush=True)
finally:
    test.stop()
    print('Logs do processo preservados:',test.directory,flush=True)
