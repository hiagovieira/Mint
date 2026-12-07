from pathlib import Path
from reportlab.pdfgen import canvas
from reportlab.lib.colors import HexColor, Color, white
from reportlab.lib.pagesizes import A4
from reportlab.pdfbase import pdfmetrics
from reportlab.pdfbase.ttfonts import TTFont
from reportlab.lib.utils import ImageReader
from reportlab.platypus import Paragraph
from reportlab.lib.styles import ParagraphStyle

ROOT=Path(__file__).resolve().parents[1]
OUT=ROOT/'output'/'pdf';OUT.mkdir(parents=True,exist_ok=True)
ASSETS=ROOT/'web'/'wwwroot'/'assets'
HERO=ROOT/'marketing'/'assets'/'manutencao_industrial_v2.png'
for name,file in [('Body','segoeui.ttf'),('Bold','segoeuib.ttf'),('Light','segoeuil.ttf')]:
    pdfmetrics.registerFont(TTFont(name,str(Path('C:/Windows/Fonts')/file)))
W,H=A4
INK=HexColor('#0C2B43');BLUE=HexColor('#007FB8');CYAN=HexColor('#28BED8')
GREY=HexColor('#526A7C');LIGHT=HexColor('#EDF5FA');LINE=HexColor('#D9E5EC')
c=canvas.Canvas(str(OUT/'panfleto_sli_premium_frente_verso.pdf'),pagesize=A4,pageCompression=1)
c.setTitle('SLI | Cada ponto importa');c.setAuthor('VIJA');c.setSubject('Divulgação do Sistema de Lubrificação Inteligente - frente e verso')

def text(x,y,s,size=10,font='Body',color=INK):
    c.setFillColor(color);c.setFont(font,size);c.drawString(x,y,s)
def label(x,y,s,size=7.2,color=BLUE,spacing=.85):
    c.saveState();t=c.beginText(x,y);t.setFont('Bold',size);t.setCharSpace(spacing);t.setFillColor(color);t.textLine(s);c.drawText(t);c.restoreState()
def para(x,top,w,s,size=10,color=GREY,leading=14,font='Body'):
    p=Paragraph(s,ParagraphStyle('body',fontName=font,fontSize=size,leading=leading,textColor=color))
    _,h=p.wrap(w,1000);p.drawOn(c,x,top-h);return h
def rect(x,y,w,h,color,r=0,stroke=None):
    c.setFillColor(color);c.setStrokeColor(stroke or color)
    if r:c.roundRect(x,y,w,h,r,fill=1,stroke=bool(stroke))
    else:c.rect(x,y,w,h,fill=1,stroke=bool(stroke))
def line(x,y,x2,y2,color=LINE,width=.7):
    c.setStrokeColor(color);c.setLineWidth(width);c.line(x,y,x2,y2)
def image_crop(file,box,target):
    image=ImageReader(str(file));iw,ih=image.getSize();left,top,sw,sh=box;x,y,w,h=target
    scale=min(w/sw,h/sh)
    c.saveState();p=c.beginPath();p.rect(x,y,w,h);c.clipPath(p,stroke=0)
    c.drawImage(image,x-left*scale,y-(ih-top-sh)*scale,width=iw*scale,height=ih*scale,mask='auto');c.restoreState()
def image_cover(file,x,y,w,h):
    im=ImageReader(str(file));iw,ih=im.getSize();s=max(w/iw,h/ih)
    c.saveState();p=c.beginPath();p.rect(x,y,w,h);c.clipPath(p,stroke=0)
    c.drawImage(im,x+(w-iw*s)/2,y+(h-ih*s)/2,width=iw*s,height=ih*s);c.restoreState()
def brand_header(section):
    image_crop(ASSETS/'sli-logo.png',(310,340,405,205),(31,773,107,54))
    label(164,801,section,6.8,GREY,.7)
    c.drawImage(str(ASSETS/'vija.jpeg'),W-105,791,width=74,height=30,preserveAspectRatio=True)
    line(31,760,W-31,760)
def footer(side,extra=''):
    line(32,48,W-32,48)
    text(32,31,'SLI',8.4,'Bold',BLUE);text(53,31,'Sistema de Lubrificação Inteligente',7.4,'Body',GREY)
    c.setFillColor(GREY);c.setFont('Body',7);c.drawRightString(W-32,31,'VIJA  |  '+side)
    if extra:text(32,58,extra,5.9,'Body',GREY)
def tick(x,y,color=BLUE):
    line(x,y,x+3,y-3,color,1.3);line(x+3,y-3,x+9,y+5,color,1.3)
def icon(kind,x,y,color=BLUE):
    c.saveState();c.setStrokeColor(color);c.setLineWidth(1.5);c.setLineCap(1);c.setLineJoin(1)
    if kind=='route':
        for a,b in [(0,2),(20,22),(20,2)]:c.circle(x+a,y+b,2.4,fill=0,stroke=1)
        p=c.beginPath();p.moveTo(x+3,y+2);p.lineTo(x+8,y+2);p.lineTo(x+8,y+22);p.lineTo(x+17,y+22);c.drawPath(p);c.line(x+20,y+19,x+20,y+5)
    elif kind=='record':
        c.roundRect(x,y,22,25,2,fill=0,stroke=1)
        c.line(x+5,y+18,x+17,y+18);c.line(x+5,y+13,x+17,y+13);tick(x+6,y+6,color)
    elif kind=='chart':
        c.line(x,y+25,x,y);c.line(x,y,x+25,y)
        for a,b in [(6,9),(13,17),(20,24)]:c.line(x+a,y+3,x+a,y+b)
    elif kind=='db':
        c.ellipse(x,y+17,x+27,y+26,fill=0,stroke=1);c.line(x,y+21,x,y+2);c.line(x+27,y+21,x+27,y+2)
        c.arc(x,y-2,x+27,y+7,180,180);c.arc(x,y+7,x+27,y+16,180,180)
    else:
        c.roundRect(x,y,25,20,2,fill=0,stroke=1);c.line(x+7,y-5,x+18,y-5);c.line(x+12,y,x+12,y-5)
    c.restoreState()

# FRONT - strong visual hierarchy and a photographic maintenance context.
brand_header('GESTÃO DA LUBRIFICAÇÃO INDUSTRIAL')
image_cover(HERO,31,350,W-62,398)
# The photo has intentional dark negative space. A subtle left overlay protects print contrast.
c.saveState();c.setFillColor(Color(.015,.08,.14,alpha=.34));c.rect(31,410,274,338,fill=1,stroke=0);c.restoreState()
label(49,725,'INTELIGÊNCIA PARA A MANUTENÇÃO',7.2,HexColor('#A7E2EF'),.8)
text(47,676,'Cada ponto',37,'Bold',white)
text(47,632,'importa.',44,'Bold',white)
rect(49,607,40,3,CYAN)
para(49,588,218,'Transforme a rotina de lubrificação em informação para a sua manutenção.',13.2,white,19)
rect(31,350,W-62,58,INK)
label(48,385,'SLI',12,CYAN,.7)
text(82,385,'Sistema de Lubrificação Inteligente',11,'Bold',white)
text(49,366,'Planejamento, execução e histórico em uma visão integrada.',9.3,'Body',HexColor('#C6DBE7'))

label(32,325,'CONTROLE DO PLANO AO REGISTRO',7.7,BLUE,1)
cols=[(33,'route','Planeje','Organize rotas, pontos e periodicidades de lubrificação.'),
      (215,'record','Acompanhe','Registre o realizado e acompanhe o andamento das rotas.'),
      (397,'chart','Analise','Consulte históricos e relatórios para apoiar a manutenção.')]
for x,kind,title,body in cols:
    rect(x,266,37,37,LIGHT,9);icon(kind,x+7,272)
    text(x,244,title,17,'Bold');para(x,231,158,body,10.1,GREY,14.6)

line(32,172,W-32,172)
text(32,139,'A informação certa.',23,'Bold')
text(32,111,'No ponto certo da sua operação.',20,'Light')
label(33,80,'ORGANIZAÇÃO  /  RASTREABILIDADE  /  VISIBILIDADE',7.5,BLUE,.7)
footer('FRENTE','Imagem de manutenção ilustrativa, gerada por IA. Equipamento genérico, sem associação a um modelo de módulo SLI.')
c.showPage()

# BACK - product capabilities and a diagrammatic, explicitly illustrative interface.
brand_header('DA ESTRUTURA DA PLANTA AO HISTÓRICO')
label(33,735,'UMA ROTINA MAIS CONECTADA',7.7,BLUE,1)
text(31,704,'Do plano ao registro.',28,'Bold')
text(31,671,'Uma visão de toda a rotina.',25,'Light')
para(33,650,520,'Centralize a estrutura da planta, organize as rotas e transforme os registros da execução em informação consultável.',10.4,GREY,15)

# Desktop product representation (no confidential customer screenshots or invented metrics).
dx,dy,dw,dh=33,391,470,225
rect(dx-3,dy-3,dw+6,dh+6,HexColor('#DDE8EF'),11)
rect(dx,dy,dw,dh,INK,9)
rect(dx+7,dy+9,dw-14,dh-28,HexColor('#F6F9FB'),4)
text(dx+13,dy+dh-14,'SLI',8,'Bold',white)
for i in range(3):
    c.setFillColor(HexColor('#7996AB'));c.circle(dx+dw-14-i*9,dy+dh-11,1.7,fill=1,stroke=0)
sx=dx+7;sy=dy+9
rect(sx,sy,97,dh-28,HexColor('#E8F1F6'))
text(sx+9,sy+dh-46,'PLANTA INDUSTRIAL',6.2,'Bold',GREY)
for i,(s,indent) in enumerate([('Visão geral',0),('Linha 01',0),('Máquina 01',9),('Componentes',18),('Pontos de lub.',27)]):
    if i==0:rect(sx+4,sy+dh-75,89,18,HexColor('#D1E8F4'),3)
    text(sx+9+indent,sy+dh-69-i*22,s,6.8,'Bold' if i==0 else 'Body',BLUE if i==0 else GREY)
cx=sx+110; top=dy+dh-47
text(cx,top,'Visão geral da planta',12,'Bold')
text(cx,top-15,'Informações para acompanhar sua rotina',7,'Body',GREY)
for i,(small,big) in enumerate([('PLANEJAMENTO','Rotas e agendas'),('EXECUÇÃO','Registros por ponto'),('HISTÓRICO','Consulta organizada')]):
    bx=cx+i*110;rect(bx,top-63,104,34,white,4,LINE)
    text(bx+7,top-41,small,5.6,'Bold',BLUE);text(bx+7,top-54,big,7.1,'Bold')
text(cx,top-83,'Acompanhamento de rota',8.6,'Bold')
for i,(s,status,col) in enumerate([('Ponto A','Realizado',HexColor('#287C61')),('Ponto B','Pendente',HexColor('#9C7627')),('Ponto C','Em rota',BLUE)]):
    yy=top-104-i*22;line(cx,yy-9,cx+324,yy-9)
    c.setFillColor(col);c.circle(cx+3,yy+2,2.5,fill=1,stroke=0)
    text(cx+13,yy,s,7.7);text(cx+208,yy,status,7.3,'Bold',col)
# Companion mobile layout, clearly within the illustrative representation.
px,py,pw,ph=454,376,108,202
rect(px-3,py-3,pw+6,ph+6,HexColor('#C4D5E1'),14)
rect(px,py,pw,ph,INK,12);rect(px+5,py+6,pw-10,ph-12,white,9)
rect(px+34,py+ph-12,40,6,INK,3)
rect(px+5,py+ph-53,pw-10,28,BLUE)
text(px+13,py+ph-43,'Rota em campo',8,'Bold',white)
text(px+13,py+ph-74,'Linha 01',8.5,'Bold')
text(px+13,py+ph-90,'Pontos da rota',6.6,'Body',GREY)
for i,s in enumerate(['Ponto A','Ponto B','Ponto C']):
    yy=py+ph-116-i*25;rect(px+10,yy-5,pw-20,21,LIGHT,4)
    tick(px+15,yy+3);text(px+31,yy,s,7.1,'Bold')
text(35,368,'Representação ilustrativa da interface. Recursos e acesso conforme configuração da implantação.',6.3,'Body',GREY)

# Four concrete operating stages.
steps=[('01','Estruture a planta','Linhas, máquinas, componentes e pontos.'),
       ('02','Defina as rotas','Periodicidades e agendas para a rotina.'),
       ('03','Registre a execução','Andamento, registros e anomalias.'),
       ('04','Consulte o histórico','Execuções e relatórios para análise.')]
for i,(num,title,body) in enumerate(steps):
    xx=33+i*135;label(xx,338,num,16,BLUE,.1);line(xx+30,344,xx+117,344)
    text(xx,317,title,9.4,'Bold');para(xx,307,118,body,8.5,GREY,12)

rect(32,160,W-64,101,LIGHT,8)
icon('db',49,218);text(89,240,'Banco local ou remoto',12,'Bold')
para(89,230,192,'Conecte o SLI ao banco adequado à estrutura da sua operação.',9,GREY,13)
line(306,177,306,244,HexColor('#CADCE8'))
icon('screen',324,218);text(364,240,'Acesso por perfil',12,'Bold')
para(364,230,180,'Permissões por usuário para organizar quem consulta, cadastra e opera.',9,GREY,13)
text(49,178,'Acesso pelo navegador, com conexão de banco e permissões conforme a implantação.',8,'Body',GREY)

text(32,128,'Mais do que executar.',23,'Bold')
text(32,98,'É saber o que foi feito.',23,'Light')
footer('VERSO')
c.showPage();c.save()
print(OUT/'panfleto_sli_premium_frente_verso.pdf')
