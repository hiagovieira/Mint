import os, runpy, sys
from pathlib import Path
runtime=Path(r'C:\Users\Theo\.cache\codex-runtimes\codex-primary-runtime')
# The packaged renderer resolves the native Windows executable on this platform.
os.environ['PATH']=str(Path(r'C:\Program Files\LibreOffice\program'))+os.pathsep+str(runtime/'dependencies/native/poppler/Library/bin')+os.pathsep+os.environ.get('PATH','')
sys.argv=[r'C:\Users\Theo\.codex\plugins\cache\openai-primary-runtime\documents\26.1013.11914\skills\documents\render_docx.py',r'C:\Users\Theo\Desktop\Mint\Project_Mint\Documentation\COMUNICACAO_USB_WIFI_MODULO_F8.docx','--output_dir',r'C:\Users\Theo\Desktop\Mint\build_tmp\communication_doc\render','--verbose']
runpy.run_path(sys.argv[0],run_name='__main__')
