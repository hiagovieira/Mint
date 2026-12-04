from pathlib import Path
s=Path('build_tmp/lubricators/edited.cs').read_text(encoding='utf-8')
Path('Project_Mint/TransfertData.cs').write_bytes(s.replace('\r\n','\n').replace('\n','\r\n').encode('cp1252'))
