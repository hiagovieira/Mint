from pathlib import Path
import json
import re

root = Path(__file__).resolve().parents[1]
source = root / 'Project_Mint/Configurations.cs'
before = (root / 'build_tmp/translation_audit/before/Configurations.cs').read_text(encoding='utf-8-sig')
mapping = json.loads((root / 'build_tmp/translation_audit/literal_mapping.json').read_text(encoding='utf-8-sig'))

# Recover the audited source with the existing literal translations.
lines = before.splitlines(keepends=True)
for i, line in enumerate(lines):
    if line.lstrip().startswith('//'):
        continue
    if 'MessageBox.Show(' in line or 'txtNomModule.Text = "Modulo novo"' in line:
        def translate(match):
            value = match.group(1)
            if value not in mapping or value == mapping[value]:
                return match.group(0)
            return 'Project_Mint.Data.UiTranslation.Text(' + match.group(0) + ', ' + json.dumps(mapping[value], ensure_ascii=False) + ')'
        lines[i] = re.sub(r'"([^"\n]*)"', translate, line)
s = ''.join(lines)
for old, new in {'IP do m\ufffddulo novo:': 'IP do módulo novo:', 'Detectar m\ufffddulo': 'Detectar módulo', 'Informa\ufffd\ufffdo': 'Informação', 'M\ufffddulo novo conectado em ': 'Módulo novo conectado em '}.items():
    s = s.replace(old, new)
(root / 'build_tmp/Configurations.recovered.cs').write_text(s, encoding='utf-8-sig')
s = s.replace('CreateNewModuleIpControls();', 'CreateNewModuleIpControls();\n\t\t\tAlignModuleInformationControls();', 1)
s = s.replace('this.Lval4.Text = RM.GetString("Lval4");', 'this.Lval4.Text = RM.GetString("Lval4");\n\t\t\tAlignModuleInformationControls();', 1)
method = '''
		private void AlignModuleInformationControls()
		{
			if (txtNewModuleIp == null)
				return;

			Label[] labels = { LIdModule, LNomModule, LLubModule, LNumSerie,
				LNewModuleIp, Lval1, Lval2, Lval3, Lval4 };
			Control[] fields = { txtIdModule, txtNomModule, cbbLub, txtNumSerie,
				txtNewModuleIp, txtVolum, txtADCPressNull, txtADCPressRef, txtPressRef };

			// Measure translated captions and reserve a gap before each input.
			float scale = txtIdModule.Height / 20f;
			int gap = (int)Math.Ceiling(12 * scale);
			int rowSpacing = (int)Math.Ceiling(40 * scale);
			int labelX = LIdModule.Left;
			int labelWidth = 0;
			foreach (Label label in labels)
				labelWidth = Math.Max(labelWidth, TextRenderer.MeasureText(label.Text, label.Font).Width);

			int fieldX = labelX + labelWidth + gap;
			int rowY = txtIdModule.Top;
			int buttonX = fieldX + txtNumSerie.Width + gap;
			grbInfoModule.SuspendLayout();
			try
			{
				for (int i = 0; i < fields.Length; i++)
				{
					Control field = fields[i];
					Button button = field == txtNumSerie ? bNumSerie :
						(field == txtNewModuleIp ? bDetectNewModuleIp : null);
					int rowHeight = button == null ? field.Height : Math.Max(field.Height, button.Height);
					field.Location = new Point(fieldX, rowY + (rowHeight - field.Height) / 2);
					labels[i].AutoSize = false;
					labels[i].TextAlign = ContentAlignment.MiddleLeft;
					labels[i].Bounds = new Rectangle(labelX, field.Top, labelWidth, field.Height);
					if (button != null)
					{
						button.Width = bNumSerie.Width;
						button.Location = new Point(buttonX, rowY + (rowHeight - button.Height) / 2);
					}
					rowY += Math.Max(rowSpacing, rowHeight + gap);
				}
			}
			finally
			{
				grbInfoModule.ResumeLayout();
			}
		}

'''
s = s.replace('\t\tprivate bool TryApplyNewModuleIpFromText()', method + '\t\tprivate bool TryApplyNewModuleIpFromText()', 1)
assert s.count('private void AlignModuleInformationControls()') == 1
source.write_bytes(b'\xef\xbb\xbf' + s.replace('\r\n', '\n').replace('\n', '\r\n').encode('utf-8'))
print('Recovered source and applied module layout:', source.stat().st_size, 'bytes')
