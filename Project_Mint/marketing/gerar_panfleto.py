from pathlib import Path
from math import sin, cos, pi
from reportlab.pdfgen import canvas
from reportlab.lib.colors import HexColor, Color, white
from reportlab.lib.pagesizes import A4
from reportlab.pdfbase import pdfmetrics
from reportlab.pdfbase.ttfonts import TTFont
from reportlab.lib.utils import ImageReader
from reportlab.platypus import Paragraph
from reportlab.lib.styles import ParagraphStyle

ROOT = Path(__file__).resolve().parents[1]
OUT = ROOT / 'output' / 'pdf'
OUT.mkdir(parents=True, exist_ok=True)
ASSETS = ROOT / 'web' / 'wwwroot' / 'assets'
pdfmetrics.registerFont(TTFont('Segoe', r'C:\Windows\Fonts\segoeui.ttf'))
pdfmetrics.registerFont(TTFont('SegoeBold', r'C:\Windows\Fonts\segoeuib.ttf'))
pdfmetrics.registerFont(TTFont('SegoeLight', r'C:\Windows\Fonts\segoeuil.ttf'))
NAVY = HexColor('#103451')
BLUE = HexColor('#007DB7')
MUTED = HexColor('#506777')
PALE = HexColor('#EEF5F9')
LINE = HexColor('#D9E5EC')
W, H = A4
c = canvas.Canvas(str(OUT / 'panfleto_sli_a4.pdf'), pagesize=A4, pageCompression=1)
c.setTitle('SLI | Lubrificação sob controle')
c.setAuthor('VIJA')
c.setSubject('Panfleto de divulgação do Sistema de Lubrificação Inteligente')

def text(x, y, value, size=10, font='Segoe', color=NAVY):
    c.setFillColor(color)
    c.setFont(font, size)
    c.drawString(x, y, value)

def tracked(x, y, value, size=7.3, tracking=1.15, color=BLUE):
    c.saveState()
    t = c.beginText(x, y)
    t.setFont('SegoeBold', size)
    t.setCharSpace(tracking)
    t.setFillColor(color)
    t.textLine(value)
    c.drawText(t)
    c.restoreState()

def paragraph(x, top, width, value, size=10, color=MUTED, leading=14):
    p = Paragraph(value, ParagraphStyle('body', fontName='Segoe', fontSize=size,
                                      leading=leading, textColor=color))
    _, height = p.wrap(width, 100)
    p.drawOn(c, x, top-height)
    return height

def crop_image(file, source_box, target):
    # PDF clipping for layout; original raster asset is unchanged.
    image = ImageReader(str(file))
    iw, ih = image.getSize()
    left, top, sw, sh = source_box
    x, y, tw, th = target
    scale = min(tw/sw, th/sh)
    c.saveState()
    clip = c.beginPath()
    clip.rect(x, y, tw, th)
    c.clipPath(clip, stroke=0)
    c.drawImage(image, x-left*scale, y-(ih-top-sh)*scale,
                width=iw*scale, height=ih*scale, mask='auto')
    c.restoreState()

def icon(kind, x, y):
    c.saveState()
    c.setStrokeColor(BLUE)
    c.setFillColor(PALE)
    c.roundRect(x-7, y-7, 34, 34, 9, fill=1, stroke=0)
    c.setLineWidth(1.35)
    c.setLineCap(1)
    c.setLineJoin(1)
    if kind == 'route':
        for px, py in [(x, y+3), (x+17, y+18), (x+17, y)]:
            c.circle(px, py, 2, stroke=1, fill=0)
        p=c.beginPath();p.moveTo(x+2,y+3);p.lineTo(x+7,y+3);p.lineTo(x+7,y+18);p.lineTo(x+15,y+18);c.drawPath(p)
        c.line(x+17,y+15,x+17,y+3)
    elif kind == 'check':
        c.roundRect(x, y, 18, 22, 2, stroke=1, fill=0)
        c.line(x+4,y+22,x+4,y+25);c.line(x+14,y+22,x+14,y+25)
        c.line(x+4,y+9,x+8,y+5);c.line(x+8,y+5,x+15,y+14)
    elif kind == 'chart':
        c.line(x,y+23,x,y);c.line(x,y,x+22,y)
        for offset, height in [(5,8),(11,14),(17,21)]:
            c.line(x+offset,y+3,x+offset,y+height)
    else:
        c.rect(x+7,y+17,8,7,stroke=1,fill=0)
        c.line(x+11,y+17,x+11,y+12);c.line(x,y+12,x+22,y+12)
        for offset in [0,11,22]:
            c.line(x+offset,y+12,x+offset,y+6)
            c.rect(x+offset-3,y,6,6,stroke=1,fill=0)
    c.restoreState()

# Generous printer-safe margins; no fake contacts, metrics, clients or QR codes.
c.setFillColor(white);c.rect(0,0,W,H,fill=1,stroke=0)
crop_image(ASSETS/'sli-logo.png', (310,340,405,205), (32,770,116,59))
c.drawImage(str(ASSETS/'vija.jpeg'), W-106, 791, width=74, height=30, preserveAspectRatio=True, mask='auto')
tracked(180,798,'TECNOLOGIA PARA A MANUTENÇÃO',6.3,.65,MUTED)
c.setStrokeColor(LINE);c.setLineWidth(.6);c.line(32,759,W-32,759)

# Industrial hero with a vector gradient for readable type.
x,y,hw,hh=32,526,W-64,223
image=ImageReader(str(ASSETS/'industrial-hero.jpg'));iw,ih=image.getSize()
scale=max(hw/iw,hh/ih)
c.saveState();p=c.beginPath();p.rect(x,y,hw,hh);c.clipPath(p,stroke=0)
c.drawImage(image,x+hw-iw*scale,y,width=iw*scale,height=ih*scale)
for i in range(180):
    f=i/179
    alpha=.98 if f<.38 else max(.17,.98-(f-.38)*1.26)
    c.setFillColor(Color(0.025,.13,.22,alpha=alpha))
    c.rect(x+i*hw/180,y,hw/180,hh,fill=1,stroke=0)
c.restoreState()
tracked(49,730,'GESTÃO DA LUBRIFICAÇÃO INDUSTRIAL',7,.65,HexColor('#B3DDEB'))
text(49,690,'Lubrificação',34,'SegoeBold',white)
text(49,649,'sob controle.',34,'SegoeBold',white)
paragraph(50,622,275,'Planeje rotas, acompanhe a execução<br/>e consulte o histórico da sua planta.',10.5,white,15)
c.setFillColor(HexColor('#28B8D9'));c.rect(50,559,31,3,fill=1,stroke=0)
tracked(91,558,'INFORMAÇÃO EM CADA PONTO',7,.8,white)

tracked(33,503,'DA ROTINA À INFORMAÇÃO',7.5,1.2)
text(32,477,'Sua operação, organizada em um só sistema.',18,'SegoeBold')

features=[
    ('route','Planejamento de rotas','Organize pontos, periodicidades<br/>e agendas de lubrificação.'),
    ('check','Execução acompanhada','Acompanhe o andamento das rotas<br/>e registre o que foi realizado.'),
    ('chart','Histórico e relatórios','Consulte execuções e anomalias<br/>para apoiar a manutenção.'),
    ('plant','Estrutura da planta','Organize linhas, máquinas,<br/>componentes e pontos de lubrificação.'),
]
for i,(kind,title,body) in enumerate(features):
    fx=40+(i%2)*270; top=442-(i//2)*94
    icon(kind,fx,top-28)
    text(fx+37,top-10,title,12,'SegoeBold')
    paragraph(fx+37,top-22,210,body,9.7,MUTED,14)
    c.setStrokeColor(LINE);c.setLineWidth(.55);c.line(fx,top-70,fx+246,top-70)

# Three-step flow: a simple visual sequence, not an unsupported performance claim.
c.setFillColor(PALE);c.roundRect(32,213,W-64,63,8,fill=1,stroke=0)
tracked(49,257,'CONECTE AS ETAPAS DA SUA ROTINA',6.8,.85)
for i,label in enumerate(['PLANEJAR','EXECUTAR','ANALISAR']):
    sx=51+i*175
    c.setFillColor(BLUE);c.circle(sx+7,233,7,fill=1,stroke=0)
    text(sx+4.4,230.1,str(i+1),7,'SegoeBold',white)
    text(sx+23,229,label,9.1,'SegoeBold')
    if i<2:
        c.setStrokeColor(HexColor('#9FB5C4'));c.setLineWidth(.9)
        c.line(sx+115,233,sx+148,233)
        c.line(sx+144,236,sx+148,233);c.line(sx+144,230,sx+148,233)

paragraph(33,193,W-66,'Banco local ou remoto  |  Acesso por navegador  |  Perfis de usuário',9.1,MUTED,13)
text(32,139,'Mais organização.',22,'SegoeBold')
text(32,109,'Mais visibilidade da sua lubrificação.',19,'SegoeLight')
c.setStrokeColor(LINE);c.line(32,79,W-32,79)
text(33,57,'SLI',9,'SegoeBold',BLUE)
text(54,57,'Sistema de Lubrificação Inteligente',8.2,'Segoe',MUTED)
c.setFont('Segoe',7.2);c.setFillColor(MUTED);c.drawRightString(W-32,57,'Uma solução VIJA')
c.showPage();c.save()
print(OUT / 'panfleto_sli_a4.pdf')
