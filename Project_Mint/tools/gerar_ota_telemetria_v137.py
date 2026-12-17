"""Prepare V.1.37 point identity telemetry offline. Never installs firmware."""
import argparse
import json
from pathlib import Path
from gerar_ota_telemetria_v136 import build

def verify_point_gate(source):
    blob=source.read_bytes()
    sites={0xA001A098:'03258430',0xA001A09C:'0327c430',
           0xA001A0A6:'03270431',0xA001A0B0:'03274431',
           0xA001A0BA:'03278431',0xA001A0E2:'93e71700',
           0xA0011364:'83274420',0xA00113F6:'5042'}
    for pc,raw in sites.items():
        offset=pc-0xA0000000+0x1200
        if blob[offset:offset+len(bytes.fromhex(raw))].hex()!=raw:
            raise ValueError('Point gate/register source differs at '+hex(pc))

if __name__=='__main__':
    p=argparse.ArgumentParser(description=__doc__)
    p.add_argument('source',type=Path);p.add_argument('output',type=Path)
    a=p.parse_args()
    verify_point_gate(a.source)
    print(json.dumps(build(a.source,a.output,point_telemetry=True),indent=2))
