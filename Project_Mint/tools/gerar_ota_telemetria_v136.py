"""Experimental HTTP telemetry correction based on the exact original V1.34.

Corrects the transport hook, restores the original serial handler and labels
the candidate V.1.36. Offline only: never uploads, reboots or writes hardware.
"""
import argparse
import hashlib
import json
import struct
import zlib
from pathlib import Path
from preparar_correcao_rota_v134 import EXPECTED, FIXES
from finalizar_ota_rota_v134 import validate
from gerar_ota_telemetria_v134 import BASE, make_code

HTTP_ENTRY = 0xA00124E6
HOOK = 0xA001264A
CONTINUE = 0xA0012652
SERIAL_HOOK = 0xA0012A08


def audited_http_registration(blob):
    # Native register-handler call: a0='/getdatas.api', a3=A00124E6.
    expected = {0xA00202D2:'b72601a0',0xA00202E2:'9386664e',
                0xA00202DA:'375511a0',0xA00202EC:'1305457a',
                0xA00125AE:'13050040',0xA001264A:'ef30c3298327044a'}
    for pc, raw in expected.items():
        off=pc-BASE+0x1200
        if blob[off:off+len(bytes.fromhex(raw))].hex()!=raw:
            raise ValueError('HTTP registration/ABI differs at '+hex(pc))
    if not blob.startswith(b'/getdatas.api\0',0x1169A4):
        raise ValueError('Unexpected API registration path')


def build(source,output,point_telemetry=False,test_records=False):
    source,output=Path(source),Path(output)
    if source.resolve()==output.resolve():raise ValueError('Original cannot be overwritten')
    original=source.read_bytes()
    if hashlib.sha256(original).hexdigest()!=EXPECTED:raise ValueError('Original differs from audited firmware')
    validate(original);audited_http_registration(original)
    targets=[output,output.with_suffix('.manifest.json'),output.with_suffix('.sha256')]
    if any(p.exists() for p in targets):raise FileExistsError('Output or sidecar already exists')
    candidate=bytearray(original)
    for offset,imm,_ in FIXES:
        word=struct.unpack_from('<I',candidate,offset)[0]
        struct.pack_into('<I',candidate,offset,(word&0xFFFFF)|((imm&4095)<<20))
    if candidate[0x340:0x347]!=b'V.1.34\0':raise ValueError('Unexpected source version')
    if test_records and point_telemetry!='selected-point':raise ValueError('Diagnostic records require V1.38 corrected point telemetry')
    version='V.1.39' if test_records else 'V.1.38' if point_telemetry=='selected-point' else 'V.1.37' if point_telemetry else 'V.1.36'
    candidate[0x340:0x347]=version.encode()+b'\0'
    candidate+=bytes((-len(candidate))%16)
    address=BASE+len(candidate)-0x1200
    code,layout=make_code(address,caller='http-registers',point_telemetry=point_telemetry);candidate+=code
    candidate+=bytes((-len(candidate))%16)
    delta=address-HOOK;upper=(delta+0x800)>>12;lower=delta-(upper<<12)
    off=HOOK-BASE+0x1200
    candidate[off:off+8]=struct.pack('<II',(upper<<12)|(5<<7)|0x17,((lower&4095)<<20)|(5<<15)|(1<<7)|0x67)
    diagnostic=None;diagnostic_offsets=set()
    if test_records:
        from firmware_test_records import HOOK as TEST_HOOK,verify_source,make_test_code
        verify_source(original)
        test_address=BASE+len(candidate)-0x1200
        test_code,diagnostic=make_test_code(test_address);candidate+=test_code
        candidate+=bytes((-len(candidate))%16)
        delta=test_address-TEST_HOOK;upper=(delta+0x800)>>12;lower=delta-(upper<<12)
        test_off=TEST_HOOK-BASE+0x1200
        candidate[test_off:test_off+8]=struct.pack('<II',(upper<<12)|(5<<7)|0x17,((lower&4095)<<20)|(5<<15)|(1<<7)|0x67)
        diagnostic_offsets=set(range(test_off,test_off+8))
    struct.pack_into('<I',candidate,0x284,len(candidate)-0x1200)
    struct.pack_into('<I',candidate,0x2FC,zlib.crc32(candidate[0x200:0x2FC]))
    struct.pack_into('<I',candidate,0x14,len(candidate)-0x200)
    candidate[0x40:0x60]=hashlib.sha256(candidate[0x200:]).digest()
    integrity=validate(candidate)
    allowed=set(range(0x14,0x18))|set(range(0x40,0x60))|set(range(0x284,0x288))|set(range(0x2FC,0x300))|{0x345}|set(range(off,off+8))|diagnostic_offsets|{o+i for o,_,_ in FIXES for i in range(4)}
    differences=[i for i in range(len(original)) if original[i]!=candidate[i]]
    if not set(differences)<=allowed:raise ValueError('Unexpected original-image change')
    serial_off=SERIAL_HOOK-BASE+0x1200
    if candidate[serial_off:serial_off+10]!=original[serial_off:serial_off+10]:raise ValueError('Serial handler must remain original')
    manifest={'status':'EXPERIMENTAL_PENDING_HARDWARE_VALIDATION','version':version,'application':'08388001_FW',
              'file':str(output),'sourceSha256':EXPECTED,'integrity':integrity,'httpEntry':hex(HTTP_ENTRY),
              'hook':hex(HOOK),'continuation':hex(CONTINUE),'httpBufferBytes':1024,'extraStackBytes':400 if point_telemetry else 320,
              'layout':layout,'changedOriginalOffsets':[hex(i) for i in differences],
              'serialHandlerRestored':True,'sourcePreserved':hashlib.sha256(source.read_bytes()).hexdigest()==EXPECTED,
              'scope':'HTTP registers header, including zero registers; public module user, login state and sensor-based application. Route fixes retained.',
              'previousFailure':'V1.35 patched serial command handler, not registered HTTP handler.',
              'hardwareAccessed':False,'installed':False,'activePointTelemetry':point_telemetry,
              'pending':['Physical boot, task stack margin and recovery method.','Live HTTP user login/logout, sensor, zero/nonzero register and route display validation.']}
    if diagnostic:
        manifest['diagnosticRecords']=diagnostic
        manifest['pending']+=['Native filesystem and complete RPC/USB validation on bench.','Explicit separate approval before installing or creating test records.']
    output.parent.mkdir(parents=True,exist_ok=True)
    with output.open('xb') as f:f.write(candidate)
    with targets[1].open('x',encoding='utf-8') as f:json.dump(manifest,f,indent=2)
    with targets[2].open('x',encoding='ascii') as f:f.write(integrity['sha256']+'  '+output.name+'\n')
    return manifest


if __name__=='__main__':
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('source',type=Path);p.add_argument('output',type=Path);a=p.parse_args()
    print(json.dumps(build(a.source,a.output),indent=2))
