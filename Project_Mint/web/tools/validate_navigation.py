"""Valida o catálogo de navegação independente da aplicação SLI."""
from pathlib import Path
import json
ROOT=Path(__file__).resolve().parents[1]
data=json.loads((ROOT/'wwwroot/navigation.json').read_text(encoding='utf-8'))
def flatten(items):
    for item in items:
        yield item
        yield from flatten(item.get('children',[]))
items=list(flatten(data['menus']+data['contexts']))
ids=[item['id'] for item in items]
assert len(ids)==len(set(ids)), 'Identificadores de navegação duplicados'
for item in items:
    if item.get('separator'):continue
    assert item.get('label') and item.get('route'), item['id']
    assert 'source' not in item and 'handler' not in item, 'Dependência de implementação externa'
print(f'Navegação SLI válida: {len(data["menus"])} menus, {len(data["contexts"])} contextos, {len(items)} itens.')
