"""Execute the patched HTTP hook in RV32 emulation with isolated RAM fixtures.

Only the existing sprintf call is modeled. Not boot/storage/network/display or
physical sensor validation. Never accesses a device or changes original firmware.
"""
import argparse
import hashlib
import json
import struct
import sys
from pathlib import Path
from gerar_ota_telemetria_v134 import BASE, HOOK, CONTINUE, SPRINTF, SOURCE


def test(image, packages, output):
    sys.path.insert(0,str(packages.resolve()))
    from unicorn import Uc,UC_ARCH_RISCV,UC_MODE_RISCV32,UC_HOOK_CODE,UC_HOOK_MEM_WRITE,UC_HOOK_MEM_READ
    from unicorn import riscv_const as r
    from unicorn.riscv_const import UC_RISCV_REG_PC,UC_RISCV_REG_MSTATUS
    reg=lambda n:getattr(r,'UC_RISCV_REG_X'+str(n))
    blob=image.read_bytes();cases=[]
    names=['Carlos','João Silva','A "B" \\ C\nD','\x01'*31,'x'*31,'']
    flows=[0.0,0.5,1.0,1.5,-1.0,float('nan'),float('inf')]
    for index,name in enumerate(names):
        for identified in (False,True):
            for armed in (False,True):
                for flow in flows:
                    uc=Uc(UC_ARCH_RISCV,UC_MODE_RISCV32)
                    uc.mem_map(BASE,0x200000);uc.mem_write(BASE,blob[0x1200:])
                    app=0x20000000;stack=0x21008000;buffer=stack+0x140
                    uc.mem_map(app,0x1000);uc.mem_map(0x21000000,0x10000)
                    uc.mem_write(0x21000000,bytes([0xA5])*0x10000)
                    flags=(int(identified)<<26)|int(armed)|0x10000
                    uc.mem_write(app+0x204,struct.pack('<I',flags));uc.mem_write(app+0x358,struct.pack('<f',flow))
                    raw=name.encode('utf-8');assert len(raw)<=31
                    uc.mem_write(app+0x264,raw+bytes(32-len(raw)))
                    uc.mem_write(app+0x284,b'NEVER_EXPORT_PRIVATE_BUFFER\x00')
                    uc.mem_write(app+0x3C8,struct.pack('<I',0xCAFEBABE))
                    for n in range(1,32):uc.reg_write(reg(n),0x12340000+n*16)
                    uc.reg_write(reg(2),stack);uc.reg_write(reg(8),app)
                    uc.reg_write(reg(10),buffer);uc.reg_write(reg(12),index)
                    uc.reg_write(UC_RISCV_REG_MSTATUS,0x1888 if index%2==0 else 0x1880)
                    original_status=uc.reg_read(UC_RISCV_REG_MSTATUS)
                    preserved={n:uc.reg_read(reg(n)) for n in [3,4,8,9,*range(18,28)]}
                    original_app=bytes(uc.mem_read(app,0x1000));sprintf_calls=[];stores=[];private_reads=[]
                    def read_string(address):
                        data=bytearray()
                        for k in range(512):
                            byte=uc.mem_read(address+k,1)[0]
                            if not byte:return data.decode('utf-8')
                            data.append(byte)
                        raise AssertionError('Unbounded C string')
                    def code_hook(emulator,address,size,_):
                        if address!=SPRINTF:return
                        dest=uc.reg_read(reg(10));fmt=read_string(uc.reg_read(reg(11)))
                        values=[read_string(uc.reg_read(reg(n))) for n in range(12,17)]+[uc.reg_read(reg(17))]
                        text=fmt%tuple(values);encoded=text.encode('utf-8')
                        assert dest==buffer and len(encoded)+1<=512
                        uc.mem_write(dest,encoded+b'\0');sprintf_calls.append(text)
                        ret=uc.reg_read(reg(1))
                        # Callee-save preservation must not depend on a gentle fake libc.
                        for n in [5,6,7,*range(11,18),28,29,30,31]:uc.reg_write(reg(n),0xBAD00000+n)
                        uc.reg_write(reg(10),len(encoded));uc.reg_write(UC_RISCV_REG_PC,ret)
                    def write_hook(emulator,access,address,size,value,_):
                        assert stack-320<=address and address+size<=stack or buffer<=address and address+size<=buffer+512,hex(address)
                        stores.append(address)
                    def read_hook(emulator,access,address,size,value,_):
                        if app+0x284<=address<app+0x304:private_reads.append(address)
                    uc.hook_add(UC_HOOK_CODE,code_hook);uc.hook_add(UC_HOOK_MEM_WRITE,write_hook);uc.hook_add(UC_HOOK_MEM_READ,read_hook)
                    uc.emu_start(HOOK,CONTINUE,timeout=1_000_000,count=20000)
                    assert uc.reg_read(UC_RISCV_REG_PC)==CONTINUE
                    assert len(sprintf_calls)==1 and stores and not private_reads
                    text=sprintf_calls[0];packet=json.loads(text+']}}');status=packet['result']['ModuleStatus']
                    detected=flow>=1.0 and flow<float('inf')
                    assert status=={'version':2,'source':SOURCE,'userName':name if identified else None,'userIdentified':identified,'applicationActive':armed,'flowDetected':detected,'lubricating':armed and detected,'mode':'unknown'},status
                    assert packet['result']['RegisterQtd']==index
                    if index==0 and identified and armed and flow==1.5:
                        output.parent.mkdir(parents=True,exist_ok=True)
                        output.with_name('emulated-register-response.json').write_text(json.dumps(packet,indent=2),encoding='utf-8')
                    assert uc.reg_read(reg(10))==0xCAFEBABE and uc.reg_read(reg(14))==len(text.encode('utf-8'))
                    assert uc.reg_read(reg(2))==stack
                    assert all(uc.reg_read(reg(n))==v for n,v in preserved.items())
                    assert uc.reg_read(UC_RISCV_REG_MSTATUS)==original_status
                    assert bytes(uc.mem_read(app,0x1000))==original_app
                    assert bytes(uc.mem_read(buffer+512,32))==bytes([0xA5])*32
                    cases.append({'nameCase':index,'identified':identified,'armed':armed,'flow':str(flow),'headerBytes':len(text.encode('utf-8'))})
    report={'status':'OFFLINE_HOOK_TESTS_PASSED','candidateSha256':hashlib.sha256(blob).hexdigest(),'casesPassed':len(cases),'maximumObservedHeaderBytes':max(c['headerBytes'] for c in cases),'checks':['HTTP trampoline and continuation','Callee-save registers and stack','MSTATUS preserved','No writes to application state','No private-buffer reads','JSON escaping and UTF8','Logged out name suppression','Armed without flow is NOT lubricating','Negative/NaN/infinite flow rejected','512-byte destination bound'],'modeledExternalFunctions':['sprintf'],'fullFirmwareEmulation':False,'hardwareAccessed':False,'cases':cases}
    output.parent.mkdir(parents=True,exist_ok=True);output.write_text(json.dumps(report,indent=2),encoding='utf-8')
    print(json.dumps({k:report[k] for k in ['status','candidateSha256','casesPassed','maximumObservedHeaderBytes','hardwareAccessed']}))


if __name__=='__main__':
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('image',type=Path);p.add_argument('--packages',type=Path,required=True);p.add_argument('--output',type=Path,required=True);a=p.parse_args();test(a.image,a.packages,a.output)
