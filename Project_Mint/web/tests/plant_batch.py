"""Atomic block batches, shared RFID and grouped snapshots in an isolated store."""
from smoke_web import Smoke

t = Smoke()
def tree():
    return t.expect(t.request('GET', '/api/plant-tree'), 200, 'tree snapshot')
def action(body, status=200, version=None):
    return t.expect(t.request('POST', '/api/plant-tree/action', body, version=version or tree()['version']), status, body['action'])
def create(entity, values, parent='', parent_id=0):
    return action(dict(action='create', entity=entity, values=values, parentEntity=parent, parentId=parent_id))['id']

try:
    t.start(); t.login()
    m = create('MACHINERY', dict(MachineNumber=1, MachineName='Line'))
    c = create('COMPONENTS', dict(ComponentName='Equipment'), 'MACHINERY', m)
    l = t.expect(t.request('POST', '/api/LUBRICANTS', dict(LubricantName='Grease')), 201, 'lubricant')['LubricantID']
    b = create('TRANSPONDERS', dict(TransponderName='Block', RFID='100', LubricantsID=l, PointType=2, MachineStatus='Stopped', Status='ACTIVATED'), 'COMPONENTS', c)
    group = create('GROUP_TRANSPONDERS', dict(Nom='Route', ListeNumMachine=str(m), NumLubrifiant=l, EtatMachine='Stopped', Status='ACTIVATED'))
    assert any(g['NumGroupTransponder'] == group for g in tree()['groups'])
    body = dict(action='create-batch', entity='TRANSPONDERS', parentEntity='TRANSPONDERS', parentId=b, items=[dict(TransponderName='Output A', GreaseQuantity=10), dict(TransponderName='Output B', GreaseQuantity=20)])
    before = tree()
    invalid = dict(body, items=[dict(TransponderName='Valid first'), dict(TransponderName='', GreaseQuantity=-1)])
    action(invalid, 400)
    assert tree() == before, 'Invalid last row rolls back entire batch'
    result = action(body)
    assert result['changed'] == 2
    action(body, 412, before['version'])
    snap = tree()
    children = [p for p in snap['tables']['TRANSPONDERS'] if p['TransponderID'] != b]
    assert len(children) == 2 and all(p['RFID'] == '100' and p['ComponentID'] == c and p['LubricantsID'] == l for p in children)
    assert all(any(link['child'] == str(p['TransponderID']) and link['parent'] == str(b) for link in snap['blocks']) for p in children)
    action(dict(action='create', entity='TRANSPONDERS', parentEntity='COMPONENTS', parentId=c, values=dict(TransponderName='Wrong shared tag', LubricantsID=l, PointType=1, RFID='100')), 409)
    action(dict(body, items=[]), 400)
    action(dict(body, items=[dict(TransponderName=str(i)) for i in range(257)]), 400)
    action(dict(body, entity='COMPONENTS'), 400)
    child = children[0]['TransponderID']
    action(dict(action='detach', entity='TRANSPONDERS', id=child))
    assert next(p for p in tree()['tables']['TRANSPONDERS'] if p['TransponderID'] == child)['RFID'] is None
    action(dict(action='deactivate', entity='GROUP_TRANSPONDERS', id=group, cascade=True))
    assert not any(p['RoadsID'] == group for p in tree()['tables']['TRANSPONDERS'])
    action(dict(action='reactivate', entity='GROUP_TRANSPONDERS', id=group, cascade=True))
    assert any(p['RoadsID'] == group for p in tree()['tables']['TRANSPONDERS'])
    before = tree(); t.stop(); t.start(); t.login(); assert tree() == before
    print(f'PASS: {t.checks} isolated batch/RFID/group checks; no SQL or hardware writes')
finally:
    t.stop()
