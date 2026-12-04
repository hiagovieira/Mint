"""Conferência HTTP independente, stdlib, dados temporários preservados."""
import datetime
import http.cookiejar
import json
import os
from pathlib import Path
import secrets
import socket
import subprocess
import tempfile
import time
import urllib.error
import urllib.request


class Smoke:
    def __init__(self):
        self.web = Path(__file__).resolve().parents[1]
        self.directory = Path(tempfile.mkdtemp(prefix='mint-web-smoke-'))
        self.password = secrets.token_urlsafe(32)
        with socket.socket() as sock:
            sock.bind(('127.0.0.1', 0))
            self.port = sock.getsockname()[1]
        self.base = f'http://127.0.0.1:{self.port}'
        self.client = self.new_client()
        self.dll = Path(os.environ.get('MINT_TEST_DLL', str(self.web / 'bin/Debug/net10.0/Mint.Web.dll'))).resolve()
        self.process = None
        self.log = None
        self.run_number = self.checks = 0

    @staticmethod
    def new_client():
        return urllib.request.build_opener(urllib.request.ProxyHandler({}),
            urllib.request.HTTPCookieProcessor(http.cookiejar.CookieJar()))

    def request(self, method, path, payload=None, *, client=None, csrf=True, origin=None, raw=None, version=None, extra_headers=None):
        headers = {'Accept': 'application/json'}
        headers.update(extra_headers or {})
        if version is not None:
            headers['If-Match'] = version
        data = json.dumps(payload).encode() if payload is not None else raw
        if data is not None:
            headers['Content-Type'] = 'application/json'
        if method not in ('GET', 'HEAD') and csrf:
            headers.update({'Origin': origin or self.base, 'X-Mint-Request': '1'})
        request = urllib.request.Request(self.base + path, data=data, headers=headers, method=method)
        try:
            response = (client or self.client).open(request, timeout=15)
        except urllib.error.HTTPError as error:
            response = error
        with response:
            self.last_headers = response.headers
            status, body = response.code, response.read().decode('utf-8', errors='replace')
        try:
            return status, json.loads(body) if body else None
        except json.JSONDecodeError:
            return status, body

    def expect(self, result, status, label):
        statuses = (status,) if isinstance(status, int) else status
        assert result[0] in statuses, f'{label}: esperado {statuses}, recebido {result}'
        self.checks += 1
        print(f'OK {label} [{result[0]}]', flush=True)
        return result[1]

    def start(self):
        self.run_number += 1
        self.log = open(self.directory / f'server-{self.run_number}.log', 'ab', buffering=0)
        env = dict(os.environ, MINT_WEB_URL=self.base, MINT_WEB_PASSWORD=self.password,
            MINT_WEB_DATA_DIR=str(self.directory / 'store'), ASPNETCORE_ENVIRONMENT='Production', DOTNET_ENVIRONMENT='Production')
        dll = self.dll
        if not dll.exists():
            raise RuntimeError('Execute dotnet build web/Mint.Web.csproj antes do teste.')
        self.process = subprocess.Popen(['dotnet', str(dll)], cwd=self.web, env=env,
            stdout=self.log, stderr=subprocess.STDOUT)
        for _ in range(240):
            if self.process.poll() is not None:
                raise RuntimeError(f'Servidor encerrou: {self.log.name}')
            try:
                if self.request('GET', '/api/session')[0] == 200:
                    return
            except (OSError, urllib.error.URLError, TimeoutError):
                pass
            time.sleep(.25)
        raise RuntimeError(f'Servidor não iniciou: {self.log.name}')

    def stop(self):
        if self.process and self.process.poll() is None:
            self.process.terminate()
            try:
                self.process.wait(timeout=15)
            except subprocess.TimeoutExpired:
                self.process.kill()
                self.process.wait(timeout=10)
        self.process = None
        if self.log:
            self.log.close()
            self.log = None

    def login(self):
        self.expect(self.request('POST', '/api/session/login', {'password': self.password}), 200, 'login válido')
        cookie = self.last_headers.get('Set-Cookie', '').lower()
        assert 'httponly' in cookie and 'samesite=strict' in cookie
        self.checks += 1
        session = self.expect(self.request('GET', '/api/session'), 200, 'sessão autenticada')
        assert session['authenticated'] is True

    def items(self, name):
        page = self.expect(self.request('GET', '/api/' + name + '?take=1000'), 200, 'listar ' + name)
        assert isinstance(page['items'], list) and isinstance(page['total'], int)
        return page['items']

    def run(self):
        self.start()
        duplicate_log = open(self.directory / 'duplicate-instance.log', 'ab')
        with duplicate_log:
            duplicate = subprocess.Popen(['dotnet', str(self.dll)], cwd=self.web,
                env=dict(os.environ, MINT_WEB_DATA_DIR=str(self.directory / 'store')),
                stdout=duplicate_log, stderr=subprocess.STDOUT)
            try:
                assert duplicate.wait(timeout=15) != 0, 'Segunda instância aceitou o mesmo diretório'
            except subprocess.TimeoutExpired:
                duplicate.kill()
                duplicate.wait()
                raise AssertionError('Segunda instância não falhou com lock')
        self.checks += 1
        print('OK lock de instância única', flush=True)
        session = self.expect(self.request('GET', '/api/session'), 200, 'sessão pública')
        assert not session['authenticated'] and session['loginEnabled']
        anon = self.new_client()
        self.expect(self.request('GET', '/api/catalog', client=anon), 401, 'catálogo protegido')
        self.expect(self.request('POST', '/api/session/login', {'password': 'incorreta'}, client=anon), 401, 'senha incorreta')
        self.login()
        catalog = self.expect(self.request('GET', '/api/catalog'), 200, 'catálogo')
        schemas = {item['name']: item for item in catalog['entities']}
        expected = {'MACHINERY':'MachineID', 'COMPONENTS':'ComponentID', 'LUBRICANTS':'LubricantID',
            'TRANSPONDERS':'TransponderID', 'LUBRICATOR':'IdLubricator', 'MODULE':'IdModule', 'SCHEDULES':'PlanningID'}
        assert set(expected).issubset(schemas)
        for name, key in expected.items():
            assert schemas[name]['idField'] == key
            self.expect(self.request('GET', '/api/' + name, client=anon), 401, name + ' protegido')
        # Existing module middleware requires the legacy SQL source, including
        # the uppercase MODULE catalog route. Do not weaken this gate for UI QA.
        self.expect(self.request('GET', '/api/MODULE'), 403, 'modulo local exige SQL')
        self.expect(self.request('POST', '/api/MODULE', {'ModuleName':'bloqueado'}), 403, 'modulo local nao grava')
        self.expect(self.request('PUT', '/api/MODULE/1', {'ModuleName':'bloqueado'}), 403, 'modulo local nao edita')
        expected.pop('MODULE')
        tag = secrets.token_hex(6)
        payloads = {
            'MACHINERY': {'MachineNumber':731923, 'MachineName':'Máquina ' + tag},
            'COMPONENTS': {'ComponentName':'Componente ' + tag},
            'LUBRICANTS': {'LubricantName':'Lubrificante ' + tag},
            'TRANSPONDERS': {'TransponderName':'Ponto ' + tag, 'RFID':'T-' + tag},
            'LUBRICATOR': {'LubricatorName':'Lubrificador ' + tag, 'RFID':'L-' + tag},
            'MODULE': {'ModuleName':'Módulo ' + tag, 'NumSerie':'M-' + tag},
            'SCHEDULES': {'SchedulesName':'Agenda ' + tag, 'PlannedDate':datetime.date.today().isoformat()}}
        records = {}
        for name, key in expected.items():
            body = payloads[name]
            if name == 'COMPONENTS':
                body['MachineryID'] = records['MACHINERY']['MachineID']
            if name == 'TRANSPONDERS':
                body.update(ComponentID=records['COMPONENTS']['ComponentID'], LubricantsID=records['LUBRICANTS']['LubricantID'])
            row = self.expect(self.request('POST', '/api/' + name, body), 201, 'criar ' + name)
            assert isinstance(row[key], int)
            assert all(row.get(k) == v for k, v in body.items())
            name_field = next(f for f in body if f.endswith('Name'))
            body[name_field] += ' revisado'
            page = self.request('GET', '/api/' + name)[1]
            version = page['versions'][str(row[key])]
            self.expect(self.request('PUT', f'/api/{name}/{row[key]}', body), 428, 'editar sem versão ' + name)
            updated = self.expect(self.request('PUT', f'/api/{name}/{row[key]}', body, version=version), 200, 'editar ' + name)
            self.expect(self.request('PUT', f'/api/{name}/{row[key]}', body, version=version), 412, 'edição concorrente ' + name)
            assert updated[key] == row[key] and all(updated.get(k) == v for k, v in body.items())
            matches = [r for r in self.items(name) if all(r.get(k) == v for k, v in body.items())]
            assert len(matches) == 1
            records[name] = updated
        machine = payloads['MACHINERY']
        for name in ['MACHINERY', 'LUBRICANTS', 'TRANSPONDERS', 'LUBRICATOR']:
            self.expect(self.request('POST', '/api/' + name, payloads[name]), 409, 'duplicata ' + name)
        self.expect(self.request('POST', '/api/LUBRICANTS', {'LubricantName':payloads['LUBRICANTS']['LubricantName'].upper()}), 409, 'duplicata ignora caixa')
        # Nomes existentes com acentos: caixa e composição Unicode não podem contornar a unicidade.
        import unicodedata
        original = payloads['LUBRICANTS']['LubricantName']
        current = records['LUBRICANTS']
        page = self.request('GET', '/api/LUBRICANTS')[1]
        accented = dict(payloads['LUBRICANTS'], LubricantName='Óleo ' + tag)
        self.expect(self.request('PUT', f'/api/LUBRICANTS/{current["LubricantID"]}', accented,
            version=page['versions'][str(current['LubricantID'])]), 200, 'nome acentuado')
        self.expect(self.request('POST', '/api/LUBRICANTS', {'LubricantName':unicodedata.normalize('NFD', accented['LubricantName'].upper())}), 409, 'duplicata Unicode acentuada')
        self.expect(self.request('POST', '/api/MACHINERY', dict(machine, UnexpectedField='rejeitar')), 400, 'campo desconhecido')
        self.expect(self.request('POST', '/api/MACHINERY', dict(machine, MachineID=999999)), 400, 'ID fornecido')
        self.expect(self.request('POST', '/api/COMPONENTS', {'ComponentName':'Inválido', 'MachineryID':2147483647}), 400, 'FK inexistente')
        self.expect(self.request('POST', '/api/MACHINERY', raw=b'{"MachineNumber":1,"MachineNumber":2,"MachineName":"X"}'), 400, 'JSON repetido')
        self.expect(self.request('POST', '/api/MACHINERY', {'MachineName':'Sem número'}), 400, 'obrigatório ausente')
        self.expect(self.request('POST', '/api/MACHINERY', {'MachineNumber':-1,'MachineName':'Negativo'}), 400, 'número negativo')
        self.expect(self.request('POST', '/api/MACHINERY', {'MachineNumber':'12','MachineName':'Tipo errado'}), 400, 'tipo inválido')
        self.expect(self.request('POST', '/api/SCHEDULES', {'SchedulesName':'Data inválida','PlannedDate':'2026-02-30'}), 400, 'data inválida')
        self.expect(self.request('GET', '/api/MACHINERY?take=1001'), 400, 'paginação limitada')
        self.expect(self.request('PUT', '/api/MACHINERY/2147483647', machine), 404, 'editar inexistente')
        self.expect(self.request('POST', '/api/MACHINERY', machine, csrf=False), 403, 'CSRF sem cabeçalhos')
        for origin in ['https://invalido.example', f'http://127.0.0.1:{self.port + 1}']:
            self.expect(self.request('POST', '/api/MACHINERY', machine, origin=origin), 403, 'CSRF origem diferente')
        self.expect(self.request('GET', '/api/%2e%2e%2f%2e%2e%2foutside'), 404, 'travessia rejeitada')
        self.expect(self.request('GET', '/App_Data/demo-data.json'), 404, 'arquivo privado')
        before = {name:self.items(name) for name in expected}
        assert all(len(rows) == 1 for rows in before.values()), 'Operação inválida criou registro extra'
        self.stop()
        self.client = self.new_client()
        self.start()
        self.login()
        for name in expected:
            assert self.items(name) == before[name], 'Persistência divergiu: ' + name
            self.checks += 1
            print('OK persistência ' + name, flush=True)
        self.expect(self.request('POST', '/api/session/logout'), 200, 'logout')
        self.expect(self.request('GET', '/api/catalog'), 401, 'sessão encerrada')
        for _ in range(10):
            result = self.request('POST', '/api/session/login', {'password':'incorreta'}, client=anon)
            if result[0] == 429:
                self.expect(result, 429, 'limite de login')
                break
            assert result[0] == 401
        else:
            raise AssertionError('Limite de login não funcionou')


if __name__ == '__main__':
    smoke = Smoke()
    print('Evidências preservadas em:', smoke.directory, flush=True)
    try:
        smoke.run()
        print(f'PASSOU: {smoke.checks} verificações HTTP. Escopo: demonstração JSON, não paridade total.')
    finally:
        smoke.stop()
        print('Logs e dados preservados em:', smoke.directory, flush=True)
