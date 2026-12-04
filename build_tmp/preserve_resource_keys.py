from pathlib import Path
import re
p = Path(__file__).resolve().parents[1] / 'Project_Mint/Configurations.cs'
s = p.read_text(encoding='utf-8-sig')
s = re.sub(r'RM.GetString\(Project_Mint.Data.UiTranslation.Text\(("[^"\n]*"), "[^"\n]*"\)\)', r'RM.GetString(\1)', s)
p.write_bytes(b'\xef\xbb\xbf' + s.replace('\r\n', '\n').replace('\n', '\r\n').encode('utf-8'))
print('Resource keys preserved')
