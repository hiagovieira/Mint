"""Extrai menus/resources do desktop sem alterar o legado ou ler credenciais."""
import json
import pathlib
import re
import xml.etree.ElementTree as ET

ROOT = pathlib.Path(__file__).resolve().parents[2]


def read(name):
    raw = (ROOT / name).read_bytes()
    try:
        return raw.decode('utf-8-sig')
    except UnicodeDecodeError:
        return raw.decode('cp1252')


def resources(base):
    return {d.attrib['name']: d.findtext('value') for d in ET.parse(ROOT / (base + '.pt.resx')).getroot().findall('data')}


def main():
    designer, code = read('FenPrincipal.Designer.cs'), read('FenPrincipal.cs')
    labels = resources('FenPrincipal')
    literal = dict(re.findall(r'this\.([^\s.]+)\.Text\s*=\s*"([^"]*)"', designer))
    overrides = dict(re.findall(r'(?:this\.)?([^\s.]+)\.Text\s*=\s*RM.GetString\("([^"]+)"\)', code))
    groups = {parent:re.findall(r'this\.([^\s,}]+)', body) for parent, body in re.findall(
        r'this\.([^\s.]+)\.(?:DropDownItems|Items)\.AddRange\(new System.Windows.Forms.ToolStripItem\[\]\s*\{(.*?)\}\)', designer, re.S)}
    handlers = dict(re.findall(r'this\.([^\s.]+)\.Click\s*\+=.*?this\.([^\s)]+)\)', designer))

    def item(identifier):
        if 'Separator' in identifier:
            return {'separator': True, 'id': identifier}
        return {'id':identifier, 'label':labels.get(overrides.get(identifier, '')) or labels.get(identifier + '.Text') or literal.get(identifier) or identifier,
            'source':'FenPrincipal.Designer.cs', 'handler':handlers.get(identifier),
            'route':'legacy/' + identifier, 'children':[item(child) for child in groups.get(identifier, [])]}

    menus = [item(n) for n in groups['menuStrip2']]
    by_id = {x['id']:x for x in menus}
    config = resources('Configurations')
    tabs = ['tabPage1','tabPage2','tabPage3','Groupes','tabGreaseUser','tabPage4','tabPage5','tabPage6','tabPage7']
    by_id['configToolStripMenuItem']['children'] = [
        {'id':'config-' + tab, 'label':config[tab + '.Text'], 'source':'Configurations.Designer.cs',
         'route':'legacy/config-' + tab, 'children':[]} for tab in tabs]
    group_tab = next(x for x in by_id['configToolStripMenuItem']['children'] if x['id'] == 'config-Groupes')
    group_tab['children'] = [{'id':'rights-' + t,'label':config[t+'.Text'], 'source':'Configurations.Designer.cs',
        'route':'legacy/rights-' + t,'children':[]} for t in ['GroupeInfo','Configuration','Administration','Planification','Rapports','module']]
    for menu_id, base, keys in [
        ('rapportToolStripMenuItem','ReportIndex',['LRapportMens','LRapportCons','LRapportAnom','LRapportData','LRapportCalib','LAnalyse']),
        ('moduleToolStripMenuItem','ChoixActionModule',['LTransfertdata','LLoadData','LSynchro','LDelTag','lMiseAJour','labelModeManu'])]:
        values = resources(base)
        by_id[menu_id]['children'] = [{'id':base+'-'+key, 'label':values[key].replace('\\n',' ').replace('\n',' '),
            'source':base+'.pt.resx','route':'legacy/'+base+'-'+key,'children':[]} for key in keys]
    by_id['moduleToolStripMenuItem']['children'].append({'id':'module-clean','label':'Limpeza do módulo',
        'source':'ChoixActionModule.cs','route':'legacy/module-clean','children':[]})
    contexts = [{'id':n,'label':label,'source':'FenPrincipal.Designer.cs','children':[item(child) for child in groups[n]], 'route':'legacy/'+n}
        for n,label in [('MenuMachine','Planta'),('MenuComposant','Linha / seção'),('MenuGraisseur','Máquina / equipamento'),
        ('MenuDelGraisseur','Componente / ponto de lubrificação'),('contextMenuBloc','Bloco'),('MenuAddGroupe','Grupos'),
        ('MenuGroupe','Grupo selecionado'),('MenuDelMach','Máquina no grupo')]]
    result = {'source':'Menus e recursos pt-BR do desktop; opções pendentes não executam ações reais.', 'menus':menus,'contexts':contexts}
    (ROOT/'web/wwwroot/legacy-menus.json').write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n',encoding='utf8')
    print('Menu principal:',len(menus),'entradas; menus de contexto:',len(contexts))


if __name__ == '__main__':
    main()
