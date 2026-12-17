"""Prepare V1.39 diagnostic record candidate OFFLINE. Never uploads/writes hardware."""
import argparse
import json
from pathlib import Path
from gerar_ota_telemetria_v138 import verify_point_source
from gerar_ota_telemetria_v136 import build

if __name__=='__main__':
    raise SystemExit('BLOCKED: V1.39 caused a white display after physical OTA reboot. Do not install. Recover last-known-working V1.38 using the confirmed board recovery procedure. Retained code is for offline investigation only.')
    p=argparse.ArgumentParser(description=__doc__)
    p.add_argument('source',type=Path);p.add_argument('output',type=Path)
    args=p.parse_args();verify_point_source(args.source)
    print(json.dumps(build(args.source,args.output,point_telemetry='selected-point',test_records=True),indent=2))
