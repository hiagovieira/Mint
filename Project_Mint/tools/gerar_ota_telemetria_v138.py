"""V1.38: actual point UUID, not the lubricant UUID exposed by V1.37.

Offline only. No upload, reboot, cleanup or device access.
"""
import argparse
import json
from pathlib import Path
from gerar_ota_telemetria_v136 import build

def verify_point_source(source):
    data=source.read_bytes()
    # Native register: a2=point(app+304), a3=lubricant(app+308).
    # Native tag comparison uses app+304 against read point UUID, all 4 words.
    sites={0xA00113DE:'13060430',0xA00113E2:'1446',0xA00113F6:'5042',
           0xA001BB14:'83254430',0xA001BB22:'9c41',
           0xA0014786:'83264430',0xA0014792:'9042',
           0xA001479C:'d042',0xA00147A4:'9046',0xA00147A6:'d446'}
    for pc,raw in sites.items():
        offset=pc-0xA0000000+0x1200
        if data[offset:offset+len(bytes.fromhex(raw))].hex()!=raw:
            raise ValueError('Native point source differs at '+hex(pc))

if __name__=='__main__':
    p=argparse.ArgumentParser(description=__doc__)
    p.add_argument('source',type=Path);p.add_argument('output',type=Path)
    a=p.parse_args();verify_point_source(a.source)
    print(json.dumps(build(a.source,a.output,point_telemetry='selected-point'),indent=2))
