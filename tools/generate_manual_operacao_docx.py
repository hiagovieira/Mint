from __future__ import annotations

from pathlib import Path
from typing import Iterable

from docx import Document
from docx.enum.section import WD_SECTION_START
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.oxml import OxmlElement
from docx.oxml.ns import qn
from docx.shared import Inches, Pt, RGBColor
from PIL import Image, ImageDraw, ImageFont


ROOT = Path(__file__).resolve().parents[1]
DOC_DIR = ROOT / "Project_Mint" / "Documentation"
ASSET_DIR = DOC_DIR / "manual_assets"
OUTPUT_DOCX = DOC_DIR / "MANUAL_OPERACAO_MINT_MODULO_NOVO.docx"

PAGE_WIDTH = 1240
PAGE_HEIGHT = 760
BG = "#F4F7FB"
PANEL = "#FFFFFF"
INK = "#1F2937"
MUTED = "#6B7280"
BLUE = "#2F6FED"
BORDER = "#D6DEEB"
GREEN = "#27AE60"
ORANGE = "#F39C12"
RED = "#D64545"


def arial_font(size: int, bold: bool = False) -> ImageFont.FreeTypeFont | ImageFont.ImageFont:
    candidates = [
        "arialbd.ttf" if bold else "arial.ttf",
        "Arial Bold.ttf" if bold else "Arial.ttf",
        "DejaVuSans-Bold.ttf" if bold else "DejaVuSans.ttf",
    ]
    for name in candidates:
        try:
            return ImageFont.truetype(name, size)
        except OSError:
            continue
    return ImageFont.load_default()


FONT_TITLE = arial_font(34, bold=True)
FONT_SUB = arial_font(18)
FONT_LABEL = arial_font(20, bold=True)
FONT_TEXT = arial_font(17)
FONT_SMALL = arial_font(15)


def ensure_dirs() -> None:
    ASSET_DIR.mkdir(parents=True, exist_ok=True)


def box(draw: ImageDraw.ImageDraw, xy, fill=PANEL, outline=BORDER, width=2, radius=18):
    draw.rounded_rectangle(xy, radius=radius, fill=fill, outline=outline, width=width)


def text(draw: ImageDraw.ImageDraw, pos, value, font=FONT_TEXT, fill=INK, anchor=None):
    draw.text(pos, value, font=font, fill=fill, anchor=anchor)


def fit_text(draw: ImageDraw.ImageDraw, rect, value, font=FONT_TEXT, fill=INK, pad=18):
    x1, y1, x2, y2 = rect
    max_width = x2 - x1 - pad * 2
    words = value.split()
    lines = []
    current = ""
    for word in words:
        test = word if not current else f"{current} {word}"
        if draw.textlength(test, font=font) <= max_width:
            current = test
        else:
            lines.append(current)
            current = word
    if current:
        lines.append(current)
    y = y1 + pad
    for line in lines:
        draw.text((x1 + pad, y), line, font=font, fill=fill)
        y += int(font.size * 1.45)


def header(draw: ImageDraw.ImageDraw, title: str, subtitle: str) -> None:
    text(draw, (54, 38), title, font=FONT_TITLE)
    text(draw, (54, 92), subtitle, font=FONT_SUB, fill=MUTED)
    draw.line((54, 126, PAGE_WIDTH - 54, 126), fill=BORDER, width=3)


def save_image(name: str, painter) -> Path:
    path = ASSET_DIR / name
    image = Image.new("RGB", (PAGE_WIDTH, PAGE_HEIGHT), BG)
    draw = ImageDraw.Draw(image)
    painter(draw)
    image.save(path, quality=95)
    return path


def paint_login(draw: ImageDraw.ImageDraw) -> None:
    header(draw, "Tela 1 - Acesso ao sistema", "Login do operador e selecao de idioma")
    box(draw, (230, 170, 1010, 640), fill="#EAF0FA")
    box(draw, (430, 220, 810, 590), fill=PANEL)
    text(draw, (475, 255), "MINT - Login", font=FONT_LABEL)
    text(draw, (475, 305), "Usuario", font=FONT_SMALL, fill=MUTED)
    box(draw, (475, 328, 765, 372))
    text(draw, (492, 343), "operador.manutencao", font=FONT_TEXT, fill="#374151")
    text(draw, (475, 395), "Senha", font=FONT_SMALL, fill=MUTED)
    box(draw, (475, 418, 765, 462))
    text(draw, (492, 434), "********", font=FONT_TEXT, fill="#374151")
    text(draw, (475, 485), "Idioma", font=FONT_SMALL, fill=MUTED)
    box(draw, (475, 508, 615, 552))
    text(draw, (492, 524), "Portugues", font=FONT_TEXT)
    box(draw, (640, 508, 765, 552), fill=BLUE, outline=BLUE)
    text(draw, (702, 523), "Entrar", font=FONT_TEXT, fill="#FFFFFF", anchor="mm")
    fit_text(draw, (80, 210, 360, 540), "Use esta tela para autenticar o operador antes de acessar configuracoes, transferencia, leitura e suporte.", font=FONT_TEXT)


def paint_ip(draw: ImageDraw.ImageDraw) -> None:
    header(draw, "Tela 2 - Configuracao do IP", "Aba de configuracao do modulo novo")
    box(draw, (80, 170, 1160, 650))
    box(draw, (110, 210, 460, 610), fill="#F9FBFF")
    text(draw, (140, 240), "Configuracoes", font=FONT_LABEL)
    for idx, label in enumerate(["Geral", "Usuarios", "Lubrificantes", "Modulos", "Mensagens"]):
        y = 290 + idx * 58
        fill = "#DCE8FF" if label == "Modulos" else "#FFFFFF"
        box(draw, (130, y, 410, y + 42), fill=fill)
        text(draw, (150, y + 12), label, font=FONT_TEXT)
    box(draw, (500, 210, 1120, 610), fill="#FDFEFE")
    text(draw, (530, 248), "Modulo novo", font=FONT_LABEL)
    text(draw, (530, 305), "IP do modulo", font=FONT_SMALL, fill=MUTED)
    box(draw, (530, 328, 760, 374))
    text(draw, (548, 344), "192.168.25.33", font=FONT_TEXT)
    box(draw, (780, 328, 975, 374), fill=BLUE, outline=BLUE)
    text(draw, (878, 350), "Detectar modulo", font=FONT_SMALL, fill="#FFFFFF", anchor="mm")
    box(draw, (530, 410, 1040, 500), fill="#ECFDF3", outline="#A7E0BD")
    fit_text(draw, (548, 425, 1018, 485), "Status esperado: conexao validada com sucesso em GET /getdatas.api", font=FONT_TEXT, fill=GREEN)
    fit_text(draw, (530, 525, 1080, 590), "Sempre confirme o IP antes de transferir a rota. O valor salvo fica em %APPDATA%\\Project_Mint\\new-module-ip.txt.", font=FONT_TEXT)


def paint_transfer(draw: ImageDraw.ImageDraw) -> None:
    header(draw, "Tela 3 - Transferencia da rota", "Selecao de planejamento e envio dos dados ao modulo")
    box(draw, (70, 170, 1170, 660))
    text(draw, (100, 205), "Planejamento selecionado", font=FONT_LABEL)
    box(draw, (100, 230, 500, 280), fill="#F9FBFF")
    text(draw, (120, 247), "Rota semanal - Linha A - 21/08/2026", font=FONT_TEXT)
    text(draw, (100, 315), "Pontos marcados para envio", font=FONT_LABEL)
    box(draw, (100, 340, 840, 615), fill="#FFFFFF")
    cols = [120, 235, 430, 620, 760]
    headers = ["Sel.", "Maquina", "Componente", "Ponto", "Lubrificante"]
    for x, h in zip(cols, headers):
        text(draw, (x, 360), h, font=FONT_SMALL, fill=MUTED)
    draw.line((115, 385, 815, 385), fill=BORDER, width=2)
    rows = [
        ("X", "Prensa 01", "Motor", "Ponto A1", "Graxa EP2"),
        ("X", "Prensa 01", "Mancal", "Ponto A2", "Graxa EP2"),
        ("X", "Linha B", "Ventilador", "Ponto B4", "Oleo 220"),
        ("X", "Linha C", "Redutor", "Ponto C3", "Graxa Alta Temp."),
    ]
    y = 410
    for row in rows:
        for x, item in zip(cols, row):
            text(draw, (x, y), item, font=FONT_TEXT)
        y += 48
        draw.line((115, y - 10, 815, y - 10), fill="#EEF2F7", width=1)
    box(draw, (880, 340, 1135, 430), fill="#EEF6FF")
    text(draw, (905, 365), "Resumo", font=FONT_LABEL)
    text(draw, (905, 400), "4 pontos", font=FONT_TEXT)
    text(draw, (995, 400), "1 lubrificador", font=FONT_TEXT)
    box(draw, (880, 465, 1135, 525), fill=BLUE, outline=BLUE)
    text(draw, (1008, 495), "Transferir a rota", font=FONT_TEXT, fill="#FFFFFF", anchor="mm")
    box(draw, (880, 545, 1135, 615), fill="#FFF8E8", outline="#F2D28B")
    fit_text(draw, (895, 557, 1120, 603), "O sistema envia usuarios, dados base e rota nessa ordem.", font=FONT_SMALL, fill=ORANGE)


def paint_read(draw: ImageDraw.ImageDraw) -> None:
    header(draw, "Tela 4 - Leitura do modulo", "Descarregamento dos registros e validacao do relatorio")
    box(draw, (70, 170, 1170, 660))
    box(draw, (95, 210, 1145, 270), fill="#F8FAFC")
    text(draw, (120, 231), "Descarregamento dos dados para o computador", font=FONT_LABEL)
    box(draw, (880, 220, 1105, 258), fill=BLUE, outline=BLUE)
    text(draw, (992, 239), "Ler modulo novo", font=FONT_TEXT, fill="#FFFFFF", anchor="mm")
    tab_x = 110
    tabs = ["Realizados", "Anomalias", "Tags desconhecidas", "Usuarios", "Observacoes"]
    for idx, item in enumerate(tabs):
        width = 155 if idx < 2 else 190
        fill = "#DCE8FF" if idx == 0 else "#FFFFFF"
        box(draw, (tab_x, 300, tab_x + width, 340), fill=fill, radius=10)
        text(draw, (tab_x + 16, 314), item, font=FONT_SMALL)
        tab_x += width + 12
    box(draw, (110, 365, 1110, 620))
    columns = [130, 300, 520, 710, 860, 990]
    headers = ["Ponto", "Usuario", "Quantidade", "Pressao", "Tempo", "Status"]
    for x, h in zip(columns, headers):
        text(draw, (x, 385), h, font=FONT_SMALL, fill=MUTED)
    draw.line((125, 410, 1090, 410), fill=BORDER, width=2)
    entries = [
        ("Ponto A1", "Carlos", "42", "115", "12 s", "Realizado"),
        ("Ponto A2", "Carlos", "39", "109", "10 s", "Anomalia"),
        ("Ponto B4", "Ana", "0,2", "0", "8 s", "Tag revisar"),
    ]
    y = 438
    colors = [GREEN, RED, ORANGE]
    for idx, row in enumerate(entries):
        for x, item in zip(columns, row):
            fill = colors[idx] if x == 990 else INK
            text(draw, (x, y), item, font=FONT_TEXT, fill=fill)
        y += 56
        draw.line((125, y - 12, 1090, y - 12), fill="#EEF2F7", width=1)


def paint_actions(draw: ImageDraw.ImageDraw) -> None:
    header(draw, "Tela 5 - Acoes do modulo", "Limpeza, apagamento de tag e suporte operacional")
    box(draw, (150, 190, 1090, 630), fill="#F7FAFF")
    items = [
        ("Carregar dados", BLUE),
        ("Transferencia", BLUE),
        ("Sincronizacao", GREEN),
        ("Apagar tag", ORANGE),
        ("Atualizacao", RED),
        ("Modo manual", "#7C3AED"),
    ]
    positions = [
        (220, 255), (500, 255), (780, 255),
        (220, 445), (500, 445), (780, 445),
    ]
    for (label, color), (x, y) in zip(items, positions):
        box(draw, (x, y, x + 150, y + 110), fill="#FFFFFF")
        draw.rounded_rectangle((x + 48, y + 18, x + 102, y + 72), radius=14, fill=color)
        text(draw, (x + 75, y + 88), label, font=FONT_SMALL, anchor="mm")
    box(draw, (145, 650 - 85, 1095, 650 - 20), fill="#FFF8E8", outline="#F2D28B")
    fit_text(draw, (165, 650 - 77, 1075, 650 - 28), "Use o menu de limpeza apenas depois de confirmar que a leitura foi concluida ou quando houver necessidade real de recarga.", font=FONT_TEXT, fill=ORANGE)


def paint_firmware(draw: ImageDraw.ImageDraw) -> None:
    header(draw, "Tela 6 - Atualizacao de firmware", "Envio do arquivo .bin.ota e reinicio controlado do modulo")
    box(draw, (110, 180, 1130, 640))
    box(draw, (145, 225, 1095, 315), fill="#F8FAFC")
    text(draw, (170, 248), "Arquivo de firmware", font=FONT_LABEL)
    box(draw, (170, 268, 825, 305))
    text(draw, (188, 282), "mint_modulo_novo_v2_ota.bin.ota", font=FONT_TEXT)
    box(draw, (850, 268, 1055, 305), fill=BLUE, outline=BLUE)
    text(draw, (952, 287), "Selecionar arquivo", font=FONT_SMALL, fill="#FFFFFF", anchor="mm")
    box(draw, (170, 355, 1055, 415), fill="#EEF6FF")
    text(draw, (195, 376), "Verificacao inicial: modulo responde por IP e pronto para OTA", font=FONT_TEXT)
    text(draw, (170, 462), "Progresso do upload", font=FONT_LABEL)
    box(draw, (170, 490, 1055, 540), fill="#FFFFFF")
    box(draw, (188, 505, 905, 524), fill="#DCE8FF", outline="#DCE8FF", radius=8)
    box(draw, (188, 505, 760, 524), fill=BLUE, outline=BLUE, radius=8)
    text(draw, (930, 502), "68%", font=FONT_TEXT)
    box(draw, (170, 565, 1055, 615), fill="#FFF2F2", outline="#F3B2B2")
    fit_text(draw, (190, 575, 1038, 607), "Nao desligar energia nem interromper a rede durante a atualizacao do firmware.", font=FONT_TEXT, fill=RED)


def build_images() -> list[Path]:
    return [
        save_image("01_login.jpg", paint_login),
        save_image("02_config_ip.jpg", paint_ip),
        save_image("03_transferencia.jpg", paint_transfer),
        save_image("04_leitura.jpg", paint_read),
        save_image("05_acoes_modulo.jpg", paint_actions),
        save_image("06_firmware.jpg", paint_firmware),
    ]


def set_cell_shading(cell, fill: str) -> None:
    tc_pr = cell._tc.get_or_add_tcPr()
    shd = OxmlElement("w:shd")
    shd.set(qn("w:fill"), fill)
    tc_pr.append(shd)


def set_run_font(run, size_pt: float, bold: bool = False, color: str = "000000") -> None:
    run.font.name = "Arial"
    run.bold = bold
    run.font.size = Pt(size_pt)
    run.font.color.rgb = RGBColor.from_string(color)
    r_pr = run._element.get_or_add_rPr()
    r_fonts = r_pr.rFonts
    if r_fonts is None:
        r_fonts = OxmlElement("w:rFonts")
        r_pr.append(r_fonts)
    for key in ("w:ascii", "w:hAnsi", "w:cs", "w:eastAsia"):
        r_fonts.set(qn(key), "Arial")


def set_paragraph_spacing(paragraph, before=0, after=8, line=1.15) -> None:
    fmt = paragraph.paragraph_format
    fmt.space_before = Pt(before)
    fmt.space_after = Pt(after)
    fmt.line_spacing = line


def add_paragraph(doc_or_cell, text_value: str, size=11, bold=False, color="000000", before=0, after=8):
    p = doc_or_cell.add_paragraph()
    set_paragraph_spacing(p, before=before, after=after)
    run = p.add_run(text_value)
    set_run_font(run, size, bold=bold, color=color)
    return p


def style_document(doc: Document) -> None:
    section = doc.sections[0]
    section.top_margin = Inches(1)
    section.bottom_margin = Inches(1)
    section.left_margin = Inches(1)
    section.right_margin = Inches(1)
    section.page_width = Inches(8.5)
    section.page_height = Inches(11)
    for style_name in ["Normal", "Heading 1", "Heading 2", "Heading 3"]:
        style = doc.styles[style_name]
        style.font.name = "Arial"
        style._element.rPr.rFonts.set(qn("w:ascii"), "Arial")
        style._element.rPr.rFonts.set(qn("w:hAnsi"), "Arial")
    normal = doc.styles["Normal"]
    normal.font.size = Pt(11)


def add_title(doc: Document, title_value: str, subtitle: str) -> None:
    p = doc.add_paragraph()
    p.alignment = WD_ALIGN_PARAGRAPH.LEFT
    set_paragraph_spacing(p, before=0, after=3)
    run = p.add_run(title_value)
    set_run_font(run, 26, bold=False)
    p2 = doc.add_paragraph()
    set_paragraph_spacing(p2, before=0, after=14)
    run2 = p2.add_run(subtitle)
    set_run_font(run2, 11, color="555555")


def add_heading(doc: Document, text_value: str, level: int) -> None:
    p = doc.add_paragraph()
    size = {1: 20, 2: 16, 3: 14}[level]
    before = {1: 20, 2: 18, 3: 16}[level]
    after = {1: 6, 2: 6, 3: 4}[level]
    set_paragraph_spacing(p, before=before, after=after)
    run = p.add_run(text_value)
    set_run_font(run, size, bold=False, color="000000" if level < 3 else "434343")


def add_bullets(doc: Document, items: Iterable[str]) -> None:
    for item in items:
        p = doc.add_paragraph(style="List Bullet")
        set_paragraph_spacing(p, before=0, after=4)
        if p.runs:
            run = p.runs[0]
        else:
            run = p.add_run()
        run.text = item
        set_run_font(run, 11)


def add_numbered(doc: Document, items: Iterable[str]) -> None:
    for item in items:
        p = doc.add_paragraph(style="List Number")
        set_paragraph_spacing(p, before=0, after=4)
        if p.runs:
            run = p.runs[0]
        else:
            run = p.add_run()
        run.text = item
        set_run_font(run, 11)


def add_figure(doc: Document, image_path: Path, caption: str) -> None:
    p = doc.add_paragraph()
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    set_paragraph_spacing(p, before=6, after=4)
    run = p.add_run()
    run.add_picture(str(image_path), width=Inches(6.15))
    p2 = doc.add_paragraph()
    p2.alignment = WD_ALIGN_PARAGRAPH.CENTER
    set_paragraph_spacing(p2, before=0, after=10)
    run2 = p2.add_run(caption)
    set_run_font(run2, 10, color="555555")


def add_checklist_table(doc: Document) -> None:
    table = doc.add_table(rows=1, cols=2)
    table.autofit = False
    table.columns[0].width = Inches(3.1)
    table.columns[1].width = Inches(3.4)
    hdr = table.rows[0].cells
    hdr[0].text = "Momento"
    hdr[1].text = "Conferencias"
    for cell in hdr:
        set_cell_shading(cell, "E8F0FE")
    rows = [
        ("Antes da transferencia", "IP valido, modulo online, planejamento revisado"),
        ("Antes da leitura", "Rota executada, registros nao apagados, rede estavel"),
        ("Antes da atualizacao", "Arquivo .bin.ota correto, energia e rede estaveis"),
    ]
    for left, right in rows:
        row = table.add_row().cells
        row[0].text = left
        row[1].text = right
    for row in table.rows:
        for cell in row.cells:
            for p in cell.paragraphs:
                set_paragraph_spacing(p, before=0, after=4)
                if not p.runs:
                    p.add_run("")
                for run in p.runs:
                    set_run_font(run, 10.5)


def build_doc(images: list[Path]) -> Path:
    doc = Document()
    style_document(doc)
    add_title(
        doc,
        "Manual de Operacao - MINT e modulo novo",
        "Versao com imagens operacionais e fonte Arial | Referencia: 21/08/2026",
    )
    add_paragraph(
        doc,
        "Este manual orienta a operacao diaria do sistema MINT com o modulo novo por IP/HTTP, cobrindo configuracao, transferencia, leitura, limpeza, apagamento de tags e atualizacao de firmware.",
        after=10,
    )
    add_heading(doc, "Fluxo operacional resumido", 1)
    add_numbered(
        doc,
        [
            "Entrar no sistema com usuario autorizado.",
            "Configurar e testar o IP do modulo novo.",
            "Transferir usuarios, dados base e rota.",
            "Executar a lubrificacao em campo.",
            "Ler o modulo e validar os registros.",
            "Gerar relatorios e limpar o modulo somente quando necessario.",
        ],
    )
    sections = [
        (
            "1. Acesso ao sistema",
            images[0],
            [
                "Inicie o MINT e realize o login com um usuario autorizado.",
                "Selecione o idioma adequado antes de confirmar o acesso.",
                "A autenticacao correta e o ponto de partida para liberar configuracoes, transferencia, leitura e suporte.",
            ],
        ),
        (
            "2. Configuracao do IP do modulo",
            images[1],
            [
                "Acesse F2 - Configuracoes e localize a area do modulo novo.",
                "Informe o IP do equipamento e use o botao de deteccao para validar a comunicacao.",
                "Considere a etapa concluida quando o modulo responder em GET /getdatas.api.",
            ],
        ),
        (
            "3. Transferencia de dados e rota",
            images[2],
            [
                "Escolha o planejamento correto e marque apenas os pontos que devem ser enviados.",
                "Use Transferir a rota para enviar usuarios, dados base e rota nessa ordem.",
                "Nao interrompa a rede nem execute limpeza durante a transferencia.",
            ],
        ),
        (
            "4. Leitura do modulo e descarga dos registros",
            images[3],
            [
                "Acesse F8 - Modulo > Descarregamento dos dados para o computador.",
                "Clique em Ler modulo novo e aguarde o processamento completo.",
                "Revise realizados, anomalias, tags desconhecidas e usuarios antes de validar o relatorio.",
            ],
        ),
        (
            "5. Limpeza, apagamento de tag e acoes de suporte",
            images[4],
            [
                "Use o menu Limpeza do modulo apenas quando for realmente necessario.",
                "As opcoes principais sao limpar modo planta, limpar modo rota e limpar usuarios.",
                "O apagamento de tag deve ser executado de forma controlada para nao comprometer a operacao em campo.",
            ],
        ),
        (
            "6. Atualizacao de firmware",
            images[5],
            [
                "Atualize o modulo somente com arquivo .bin.ota validado para o equipamento.",
                "Confirme conectividade antes do upload e nao interrompa energia ou rede durante o processo.",
                "Ao final, reinicie o modulo se solicitado e teste novamente a comunicacao.",
            ],
        ),
    ]
    for heading_text, image_path, bullets in sections:
        add_heading(doc, heading_text, 1)
        add_figure(doc, image_path, f"Figura operacional: {heading_text}")
        add_bullets(doc, bullets)
    add_heading(doc, "Checklist rapido de operacao", 1)
    add_checklist_table(doc)
    add_heading(doc, "Diagnostico rapido", 1)
    add_bullets(
        doc,
        [
            "Sem conexao: revisar IP salvo, rede, energia e resposta de /getdatas.api.",
            "Falha na transferencia: consultar new-module-last-request.log e identificar a ultima etapa SEND/RECV/ERR.",
            "Rota ausente: confirmar se ClearRoutes e route.api retornaram sucesso para todos os pontos.",
            "Leitura vazia: verificar se a rota foi executada e se o firmware suporta a descarga por registers.",
            "Tags desconhecidas: revisar RFID/UUID do cadastro local e a consistencia dos identificadores.",
        ],
    )
    add_heading(doc, "Arquivos uteis para suporte", 1)
    add_bullets(
        doc,
        [
            r"%APPDATA%\Project_Mint\new-module-ip.txt para confirmar o IP salvo no computador.",
            r"{pasta_do_executavel}\new-module-last-request.log para rastrear a ultima comunicacao de transferencia.",
        ],
    )
    doc.save(str(OUTPUT_DOCX))
    return OUTPUT_DOCX


def main() -> None:
    ensure_dirs()
    images = build_images()
    output = build_doc(images)
    print(output)


if __name__ == "__main__":
    main()
