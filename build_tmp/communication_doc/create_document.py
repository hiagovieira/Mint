from pathlib import Path
from docx import Document
from docx.shared import Cm, Pt, RGBColor
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.enum.table import WD_TABLE_ALIGNMENT, WD_CELL_VERTICAL_ALIGNMENT
from docx.oxml import OxmlElement
from docx.oxml.ns import qn
ROOT=Path(r'C:\Users\Theo\Desktop\Mint')
OUT=ROOT/'Project_Mint/Documentation/COMUNICACAO_USB_WIFI_MODULO_F8.docx'
doc=Document(); sec=doc.sections[0]
sec.page_width=Cm(21);sec.page_height=Cm(29.7)
sec.top_margin=Cm(1.7);sec.bottom_margin=Cm(1.7);sec.left_margin=Cm(1.9);sec.right_margin=Cm(1.9)
for name in ['Normal','Title','Subtitle','Heading 1','Heading 2']:
 s=doc.styles[name];s.font.name='Calibri';s.font.color.rgb=RGBColor(0,0,0)
s=doc.styles['Normal'];s.font.size=Pt(10.5);s.paragraph_format.space_after=Pt(6);s.paragraph_format.line_spacing=1.08
for name,size in [('Title',25),('Heading 1',18),('Heading 2',12)]:
 s=doc.styles[name];s.font.size=Pt(size);s.paragraph_format.space_before=Pt(10);s.paragraph_format.space_after=Pt(7)
doc.styles['Subtitle'].font.size=Pt(11)
code=doc.styles.add_style('Comando',1);code.font.name='Consolas';code.font.size=Pt(8.5);code.paragraph_format.space_after=Pt(6);code.paragraph_format.line_spacing=1.0
footer=sec.footer.paragraphs[0];footer.alignment=WD_ALIGN_PARAGRAPH.RIGHT
r=footer.add_run('MINT  |  Comunicação do módulo  |  ');r.font.size=Pt(8);r.font.color.rgb=RGBColor.from_string('666666')
f=OxmlElement('w:fldSimple');f.set(qn('w:instr'),'PAGE');footer._p.append(f)
def p(t): return doc.add_paragraph(t)
def h(t): return doc.add_heading(t,2)
def c(t): return doc.add_paragraph(t,'Comando')
def page(t): doc.add_page_break();doc.add_heading(t,1)
def table(headers,rows,widths):
 t=doc.add_table(rows=1, cols=len(headers));t.alignment=WD_TABLE_ALIGNMENT.CENTER;t.autofit=False
 for col,w in zip(t.columns,widths): col.width=Cm(w)
 for cell,text in zip(t.rows[0].cells,headers):cell.text=text
 for row in rows:
  for cell,text in zip(t.add_row().cells,row):cell.text=text
 for i,row in enumerate(t.rows):
  for j,cell in enumerate(row.cells):
   cell.width=Cm(widths[j]);cell.vertical_alignment=WD_CELL_VERTICAL_ALIGNMENT.CENTER
   pr=cell._tc.get_or_add_tcPr();shade=OxmlElement('w:shd');shade.set(qn('w:fill'),'DCE6F1' if i==0 else ('F5F7FA' if i%2==0 else 'FFFFFF'));pr.append(shade)
   borders=OxmlElement('w:tcBorders')
   for side in ['top','left','bottom','right']:
    e=OxmlElement('w:'+side);e.set(qn('w:val'),'single');e.set(qn('w:sz'),'4');e.set(qn('w:color'),'D9D9D9');borders.append(e)
   pr.append(borders);m=OxmlElement('w:tcMar')
   for side in ['top','left','bottom','right']:
    e=OxmlElement('w:'+side);e.set(qn('w:w'),'85');e.set(qn('w:type'),'dxa');m.append(e)
   pr.append(m)
   for par in cell.paragraphs:
    par.paragraph_format.space_after=Pt(2);par.paragraph_format.space_before=Pt(2);par.paragraph_format.line_spacing=1.0
    for r in par.runs:r.font.size=Pt(9);r.bold=(i==0)
   cant=OxmlElement('w:cantSplit');row._tr.get_or_add_trPr().append(cant)
 repeat=OxmlElement('w:tblHeader');t.rows[0]._tr.get_or_add_trPr().append(repeat)
 doc.add_paragraph().paragraph_format.space_after=Pt(0)
 return t

doc.add_heading('Comunicação USB e Wi Fi do módulo F8',0)
doc.add_paragraph('Referência técnica de integração com o sistema MINT\nVersão 1  •  15 de outubro de 2026','Subtitle')
p('O sistema MINT comunica com o módulo por Wi-Fi, usando HTTP, ou por USB, usando uma porta serial virtual. Nos comandos com extensão .api, o caminho e os parâmetros são reutilizados nos dois meios. Pela USB, a mensagem termina com os bytes CR e LF para indicar que o comando está completo.')
p('Este documento descreve a configuração, o formato das mensagens, as respostas e o tratamento adotado no F8. Os exemplos de inclusão e exclusão alteram cadastros; devem ser executados apenas quando essa alteração for desejada.')
h('Comparação dos transportes')
table(['Característica','Wi-Fi','USB'],[
('Acesso ao módulo','IP na rede local','Porta serial virtual no Windows'),
('Referência dos testes','192.168.25.71','COM4 a 115200 baud'),
('Transporte','HTTP pela rede TCP/IP','Serial sobre cabo USB'),
('Comandos .api','URL com caminho e parâmetros','Texto com caminho e parâmetros'),
('Delimitação do pedido','Estrutura da requisição HTTP','CRLF no final do comando'),
('Resposta','JSON no corpo HTTP','Objeto JSON recebido pela serial'),
('POST rpc.api','Previsto no código HTTP','Formato serial não especificado')],[3.6,6.8,6.8])
h('Seleção da conexão no F8')
for text in ['1. Abra F8 e selecione Wi-Fi ou USB no campo Conexão.','2. Em Wi-Fi, confira o IP configurado para o módulo e a comunicação na rede.','3. Em USB, conecte o cabo, atualize as portas e selecione a porta que aparece como Dispositivo Serial USB. Neste computador foi identificada a COM4.','4. Configure 115200 baud e use Testar conexão antes de iniciar a transferência.']:
 p(text)
p('A porta COM e o IP podem mudar entre computadores ou redes. A seleção do transporte e da velocidade fica em memória durante a sessão; o IP é salvo pelo sistema. O modo inicial do transporte é Wi-Fi.')

page('Formato das mensagens e configuração')
h('Wi Fi por HTTP')
p('O endereço base é http:// seguido do IP e de uma barra. O comando e os parâmetros completam a URL. Nas chamadas GET compartilhadas com USB, o código utiliza HTTP/1.0, sem manter a conexão aberta, e lê a resposta em UTF-8.')
c('GET http://192.168.25.71/getdatas.api?route')
p('Na rede, a biblioteca HTTP monta a requisição com método, caminho e cabeçalhos. O terminador serial não é acrescentado à URL.')
h('USB por porta serial virtual')
table(['Parâmetro','Configuração utilizada'],[
('Porta de referência','COM4'),('Velocidade','115200 baud'),('Formato','8 bits de dados, sem paridade, 1 stop bit — 8N1'),('Controle de fluxo','Nenhum'),('Codificação','UTF-8 sem BOM'),('DTR e RTS','Desativados'),('Fim do comando','CRLF: \\r\\n, bytes 0D 0A')],[4.5,12.7])
p('Envie somente o caminho .api e seus parâmetros, sem http://, endereço IP, cabeçalhos HTTP ou barra inicial. O exemplo abaixo mostra a representação textual dos dois caracteres de controle; na transmissão devem seguir os bytes 0D 0A, e não as quatro letras e barras impressas.')
c('getdatas.api?route\\r\\n')
p('A especificação recebida chamou o terminador de LFCR, mas informou explicitamente \\r\\n. A implementação segue essa sequência: CR primeiro e LF depois.')
h('Parâmetros e codificação')
p('Os valores dos parâmetros usam escape de URL nos dois transportes. Um espaço no nome, por exemplo, é enviado como %20. O caractere & separa parâmetros e o caractere = separa cada chave do valor. A terminação .api faz parte do comando.')
c('user.api?name=Hiago%20Henrique&uuid=6000000001&password=')
p('O exemplo mantém password= com valor vazio. Para a USB, acrescente CRLF ao final dessa mesma string. Preserve os nomes dos comandos e parâmetros definidos pelo firmware, inclusive lubrificant e LubrificationPoint.')

page('Comandos e respostas')
p('Os comandos abaixo aparecem na integração atual. Os parâmetros devem ser preenchidos com os dados correspondentes do cadastro. O uso pelo transporte compartilhado não significa que todas as operações tenham sido validadas em todas as condições no equipamento.')
table(['Finalidade','Caminho e parâmetros'],[
('Consultar rotas','getdatas.api?route'),('Consultar pontos','getdatas.api'),('Consultar registros','getdatas.api?registers'),('Listar usuários','users.api'),('Incluir usuário','user.api?name=...&uuid=...&password=...'),('Excluir um usuário','deleteuser.api?uuid=...'),('Cadastrar planta','plant.api?name=...&uuid=...'),('Cadastrar lubrificante','lubrificant.api?name=...&uuid=...&density=...&viscosity=...'),('Cadastrar máquina','machine.api?name=...&uuid=...&plant=...'),('Cadastrar componente','component.api?name=...&uuid=...&machine=...'),('Cadastrar ponto','point.api?name=...&uuid=...&lubrificant=...\n&component=...&amount=...&pressure=...'),('Adicionar ponto à rota','route.api?uuid=...')],[4.2,13.0])
p('A quebra de linha mostrada na célula de point.api serve apenas para leitura. O comando é enviado inteiro, em uma única mensagem; somente a USB recebe CRLF ao final.')
h('Exemplos de resposta')
p('Consulta de rotas, conforme o exemplo fornecido pelo fabricante:')
c('{"jsonrpc":"2.0.0","result":{"Route":["Predio/Maquina 3/Motor/test123"]}}')
p('Inclusão e exclusão aceitas pelo dispositivo:')
c('{"jsonrpc":"2.0.0","result":{"User":"Done"}}\n{"jsonrpc":"2.0.0","result":{"DeleteUser":"Done"}}')
p('Estrutura de listagem de usuários, com exemplo ilustrativo de dois cadastros:')
c('{"jsonrpc":"2.0.0","result":{"UserQtd":2,"Users":[\n  ["Hiago Henrique","6000000001"],\n  ["Lucas","6000000002"]\n]}}')
p('Em Users, cada entrada contém nome e identificador. UserQtd informa a quantidade. Done confirma que o comando foi aceito; o sistema precisa consultar a lista para confirmar o resultado final.')

page('Sequência de execução e confirmação')
h('Tratamento de uma requisição')
p('O sistema monta o comando, aplica o escape dos valores e usa o transporte selecionado. As chamadas do transporte compartilhado são executadas uma por vez, porque as respostas seriais não fornecem um identificador que permita correlacionar várias solicitações simultâneas.')
p('Na USB, cada chamada abre a porta, descarta dados antigos do buffer de entrada, envia o texto com CRLF, aguarda a resposta e fecha a porta. A leitura começa no primeiro caractere { e acompanha objetos, listas, strings e caracteres escapados até completar o JSON. Não depende de uma quebra de linha na resposta.')
p('O prazo de leitura é total por requisição e o tamanho máximo de resposta serial é 16 MB. Os prazos variam conforme a operação; não existe um timeout único para todos os comandos. No Wi-Fi, além do JSON, erros HTTP ou de rede também podem interromper a chamada.')
h('Envio de um usuário por vez')
for text in ['1. Consultar users.api e verificar quais identificadores já existem.','2. Para um usuário ausente, enviar uma única user.api e exigir User=Done.','3. Consultar users.api até confirmar o usuário enviado e a permanência dos usuários anteriores. A confirmação tem limite de 60 segundos e 30 consultas.','4. Somente após confirmar, avançar para o próximo usuário. Ao final, conferir novamente todos os identificadores esperados.']:
 p(text)
p('Se faltar um cadastro ou outro desaparecer, o sistema interrompe a carga e a transferência da rota. Não reenvia automaticamente o comando, evitando criar duplicatas ou ocultar uma substituição.')
h('Exclusão de um usuário por vez')
p('A limpeza começa com um inventário completo de users.api e preserva a quantidade de ocorrências de cada identificador, inclusive duplicatas. Para cada exclusão, envia deleteuser.api?uuid=..., exige DeleteUser=Done e aguarda UserQtd diminuir exatamente uma unidade antes de continuar.')
p('Os testes mostraram que a listagem pode apresentar linhas antigas ou lacunas após exclusões. Por isso, o processo mantém o inventário inicial e não troca o próximo identificador com base nessas linhas intermediárias. Uma lista inicial incompleta é recusada. O sucesso final exige UserQtd=0 e Users=[] em duas consultas.')
h('Identificadores dos usuários')
p('No OTA fornecido, o parser admite RFID curto de 10 caracteres ou UUID no formato de 36 caracteres. A tentativa com 8 caracteres foi rejeitada com código -4. IDs de teste com letras hexadecimais também não impediram a substituição do primeiro cadastro.')

page('Limitações diagnóstico e verificação')
h('Operações que exigem tratamento específico')
p('As chamadas POST para rpc.api enviam um corpo JSON em UTF-8 com Content-Type application/json. O código monta os campos jsonrpc, method, params e id. Esse formato HTTP não deve ser enviado diretamente pela serial: ainda não foi definido um equivalente serial para POST rpc.api.')
p('Com USB selecionado, o sistema bloqueia essas chamadas e orienta usar Wi-Fi. Não troca automaticamente o transporte. Sincronização de relógio e atualização de firmware não foram incluídas no suporte USB documentado. A consulta do número de série também não tem comando serial definido; o fallback existente no sistema não comprova a identidade física do módulo.')
h('Substituição de usuários no firmware fornecido')
p('A análise do arquivo 08388001_FW_V_1_32 (1).ota identificou que fInsertUser usa o contador de pontos de lubrificação para escolher o índice de um usuário novo. Com esse contador zerado, dois usuários distintos ocupam a posição zero da tabela, mantendo apenas o último visível e a quantidade em 1. A rotina ainda pode responder Done.')
p('A reconstrução local dessa lógica reproduziu o comportamento. A correção proposta é selecionar um índice válido da tabela de usuários com base no contador de usuários. O OTA não foi alterado. A correspondência entre esse arquivo e a versão instalada ainda precisa ser confirmada; o fluxo Wi-Fi relatado como funcional também precisa ser comparado quanto à chamada e à ordem das operações.')
h('Verificação antes de usar em operação')
for text in ['USB sem resposta: confira a porta, 115200 baud, o cabo, a disponibilidade da COM e os bytes finais 0D 0A. Feche outros programas que estejam usando a porta.','Wi-Fi sem resposta: confira o IP configurado, a conectividade da rede e a resposta de getdatas.api. O IP 192.168.25.71 é a referência dos testes, não um endereço fixo universal.','Done com cadastro ausente: consulte users.api e compare todos os identificadores; interrompa a carga se algum anterior desaparecer.','Timeout após uma escrita: consulte o estado antes de repetir. A ausência da resposta não comprova que o comando deixou de ser executado.']:
 p(text)
p('As consultas foram testadas em COM4 e pelo IP informado. A descarga foi consultada com zero registros; a transferência completa e a descarga de registros reais ainda exigem validação operacional. Os testes simulados do envio sequencial e da limpeza verificaram interrupção, confirmação atrasada, duplicatas e inconsistências de listagem.')
h('Referências da implementação')
p('Especificação serial fornecida pelo fabricante nesta conversa; NewModuleConnection.cs; NewModuleNetwork.cs; TransfertData.cs; NewModuleUserTransfer.cs; NewModuleClearUsers.cs. Detalhes do diagnóstico estão em CAUSA_SUBSTITUICAO_USUARIOS_FIRMWARE.md, na pasta Documentation do projeto.')
doc.core_properties.title='Comunicação USB e Wi Fi do módulo F8';doc.core_properties.subject='Protocolo e integração do módulo com o sistema MINT';doc.core_properties.author='';doc.core_properties.keywords='MINT, F8, USB, Wi-Fi, API, serial'
# Remove inherited title and subtitle rules from the template styles.
for style in doc.styles:
 for border in list(style.element.iter(qn('w:pBdr'))):
  border.getparent().remove(border)
for para in doc.paragraphs:
 for border in list(para._p.iter(qn('w:pBdr'))):
  border.getparent().remove(border)
doc.save(OUT)
print(OUT)
