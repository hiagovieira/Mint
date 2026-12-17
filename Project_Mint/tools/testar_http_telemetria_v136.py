"""Execute the registered native HTTP callback, not an isolated invented entry.

Models libc, allocation, HTTP I/O and one bounded THead zero-extension. Does
not emulate boot, actual TCP, physical RFID/flow or nonempty record streaming.
"""
import argparse
import hashlib
import json
import struct
import sys
from pathlib import Path
from gerar_ota_telemetria_v134 import BASE, SOURCE
from gerar_ota_telemetria_v136 import HTTP_ENTRY, audited_http_registration


def run(image, original, packages, output):
    sys.path.insert(0,str(Path(packages).resolve()))
    from unicorn import Uc, UC_ARCH_RISCV, UC_MODE_RISCV32, UC_HOOK_CODE, UC_HOOK_MEM_WRITE
    from unicorn import riscv_const as r
    reg=lambda n:getattr(r,'UC_RISCV_REG_X'+str(n))
    blob=Path(image).read_bytes();baseline=Path(original).read_bytes()
    corrected_point=blob[0x340:0x347] in (b'V.1.38\0',b'V.1.39\0')
    point_telemetry=corrected_point or blob[0x340:0x347]==b'V.1.37\0'
    # Registration instruction is unchanged; ABI assertion separately checks
    # the original formatter call that is intentionally patched in candidate.
    audited_http_registration(baseline)
    registration_start=0xA00202D2-BASE+0x1200
    registration_end=0xA00202F4-BASE+0x1200
    assert blob[registration_start:registration_end]==baseline[registration_start:registration_end]

    def one(data,name,identified,armed,flow,count,query='registers',point_uuid='50000000-0000-4000-8000-000000000005',point_pointer=True):
        uc=Uc(UC_ARCH_RISCV,UC_MODE_RISCV32)
        uc.mem_map(BASE,0x200000);uc.mem_write(BASE,data[0x1200:])
        app,db,heap,query_addr,connection=0x20000000,0x20010000,0x20100000,0x20200000,0x20300000
        for addr,size in [(app,0x1000),(db,0x40000),(heap,0x2000),(query_addr,0x1000),(connection,0x1000),(0x21000000,0x10000)]:uc.mem_map(addr,size)
        uc.mem_write(heap,bytes([0xA5])*0x2000)
        uc.mem_write(app+0x204,struct.pack('<I',(int(identified)<<26)|int(armed)))
        uc.mem_write(app+0x358,struct.pack('<f',flow))
        # Native UUID representation: four uint32 words, not Guid.ToByteArray.
        identity=point_uuid.replace('-','')
        point_bytes=struct.pack('<IIII',*[int(identity[i:i+8],16) for i in range(0,32,8)])
        lubricant=struct.pack('<IIII',0x40000000,0x00004000,0x80000000,3)
        uc.mem_write(app+0x600,point_bytes)
        uc.mem_write(app+0x304,struct.pack('<I',app+0x601 if point_pointer=='misaligned' else (app+0x600) if point_pointer else 0))
        # V1.38 fixtures distinguish point, cached lubricant and selected lubricant.
        # V1.37 historical test retains its original synthetic (wrong) hypothesis.
        uc.mem_write(app+0x30C,lubricant if corrected_point else point_bytes)
        uc.mem_write(app+0x640,lubricant)
        uc.mem_write(app+0x308,struct.pack('<I',app+0x640 if corrected_point else 0xDEAD0000 if point_pointer else 0))
        raw=name.encode('utf-8');assert len(raw)<=31
        uc.mem_write(app+0x264,raw+bytes(32-len(raw)))
        uc.mem_write(app+0x284,b'NEVER_EXPORT_PRIVATE_BUFFER\0')
        uc.mem_write(app+0x4A0,struct.pack('<I',db))
        uc.mem_write(db+0x3C754,struct.pack('<I',count))
        if query is not None:uc.mem_write(query_addr,query.encode()+b'\0')
        stack,stop=0x21008000,BASE+0x1FF000
        for n in range(1,32):uc.reg_write(reg(n),0x12340000+n*16)
        uc.reg_write(reg(1),stop);uc.reg_write(reg(2),stack)
        uc.reg_write(reg(10),connection);uc.reg_write(reg(11),app);uc.reg_write(reg(12),query_addr if query is not None else 0)
        uc.reg_write(r.UC_RISCV_REG_MSTATUS,0x1888 if identified else 0x1880)
        saved={n:uc.reg_read(reg(n)) for n in [2,3,4,8,9,*range(18,28)]}
        app_before=bytes(uc.mem_read(app,0x1000));sent=[];formats=[];callback=[];writes=[]

        def string(addr,limit=1024):
            out=bytearray()
            for i in range(limit):
                c=uc.mem_read(addr+i,1)[0]
                if c==0:return out.decode('utf-8')
                out.append(c)
            raise AssertionError('Unbounded string')

        def returned(value=0):
            ret=uc.reg_read(reg(1))
            for n in [5,6,7,*range(11,18),28,29,30,31]:uc.reg_write(reg(n),0xBAD00000+n)
            uc.reg_write(reg(10),value&0xFFFFFFFF);uc.reg_write(r.UC_RISCV_REG_PC,ret)

        noop={0xA000D93C,0xA0004D74,0xA0004E38,0xA0004DE8,0xA0005318}
        def hook(emulator,pc,size,_):
            if pc in noop:returned();return
            if pc==0xA000542E:
                callback.append((uc.reg_read(reg(11)),uc.reg_read(reg(12))))
                returned();return
            if pc==0xA0100AB6:
                assert uc.reg_read(reg(10))==1024
                returned(heap);return
            if pc==0xA0100AC0:
                assert uc.reg_read(reg(10))==heap
                returned();return
            if pc==0xA004723E:
                returned(0 if string(uc.reg_read(reg(10)))==string(uc.reg_read(reg(11))) else 1);return
            if pc==0xA00458E6:
                dest=uc.reg_read(reg(10));fmt=string(uc.reg_read(reg(11)))
                if 'ModuleStatus' in fmt:
                    args=([string(uc.reg_read(reg(n))) for n in range(12,18)]+[struct.unpack('<I',uc.mem_read(uc.reg_read(reg(2)),4))[0]]) if 'activePointUuid' in fmt else [string(uc.reg_read(reg(n))) for n in range(12,17)]+[uc.reg_read(reg(17))]
                elif '%u' in fmt:args=[uc.reg_read(reg(12))]
                else:args=[]
                text=fmt%tuple(args);encoded=text.encode('utf-8')
                assert heap<=dest and dest+len(encoded)+1<=heap+1024
                uc.mem_write(dest,encoded+b'\0');formats.append(fmt);returned(len(encoded));return
            if pc==0xA00126BE:
                # THead bounded unsigned extraction used to pass HTTP length.
                assert bytes(uc.mem_read(pc,4)).hex()=='0bb6093c'
                length=uc.reg_read(reg(19));assert 0<=length<1024
                uc.reg_write(reg(12),length);uc.reg_write(r.UC_RISCV_REG_PC,pc+4);return
            if pc==0xA000526E:
                assert uc.reg_read(reg(10))==connection and uc.reg_read(reg(11))==heap
                length=uc.reg_read(reg(12));assert 0<length<1024
                sent.append(bytes(uc.mem_read(heap,length)).decode('utf-8'));returned();return

        def write_hook(emulator,access,address,size,value,_):
            assert (stack-(464 if point_telemetry else 384)<=address and address+size<=stack) or (heap<=address and address+size<=heap+1024) or (app+0x4A4<=address and address+size<=app+0x4AC) or (db<=address and address+size<=db+0x40000),hex(address)
            writes.append(address)
        uc.hook_add(UC_HOOK_CODE,hook);uc.hook_add(UC_HOOK_MEM_WRITE,write_hook)
        uc.emu_start(HTTP_ENTRY,stop,timeout=2_000_000,count=100000)
        assert uc.reg_read(r.UC_RISCV_REG_PC)==stop
        assert callback==[(0xA0011A90,app)]
        assert len(sent)==1 and writes
        assert all(uc.reg_read(reg(n))==value for n,value in saved.items())
        assert uc.reg_read(r.UC_RISCV_REG_MSTATUS)==(0x1888 if identified else 0x1880)
        after=bytearray(uc.mem_read(app,0x1000));after[0x4A4:0x4AC]=app_before[0x4A4:0x4AC]
        assert bytes(after)==app_before
        assert bytes(uc.mem_read(heap+1024,32))==bytes([0xA5])*32
        text=sent[0]
        packet=json.loads(text if count==0 or query!='registers' else text+']}}')
        return packet,len(text.encode('utf-8'))

    old,_=one(baseline,'Carlos',True,True,1.5,0)
    assert 'ModuleStatus' not in old['result']
    cases=[]
    for name in ['Carlos','João Silva','A "B" \\ C\nD','\x01'*31,'x'*31,'']:
        for identified in (False,True):
            for armed in (False,True):
                for flow in [0.0,0.5,1.0,1.5,-1.0,float('nan'),float('inf')]:
                    for count in [0,1,37]:
                        packet,length=one(blob,name,identified,armed,flow,count)
                        status=packet['result']['ModuleStatus'];detected=1.0<=flow<float('inf')
                        expected={'version':4 if corrected_point else 3 if point_telemetry else 2,'source':'direct-point-v134' if corrected_point else SOURCE,'userName':name if identified else None,'userIdentified':identified,'applicationActive':armed,'flowDetected':detected,'lubricating':armed and detected,'mode':'unknown'}
                        if point_telemetry:expected['activePointUuid']='50000000-0000-4000-8000-000000000005' if armed else None
                        assert status==expected,(status,expected)
                        assert packet['result']['RegisterQtd']==count
                        cases.append({'registerCount':count,'responseBytes':length})
                        if name=='Carlos' and identified and armed and flow==1.5 and count==0:
                            Path(output).parent.mkdir(parents=True,exist_ok=True)
                            Path(output).with_name('full-http-zero-register-response.json').write_text(json.dumps(packet,indent=2),encoding='utf-8')
    point_cases=0
    if point_telemetry:
        for identity in ['12345678-9abc-def0-1357-2468abcdef01','50000000-0000-4000-8000-000000000008']:
            for armed in (False,True):
                for pointer in (False,True):
                    for flow in (0.0,1.5):
                        packet,_=one(blob,'Lucas',True,armed,flow,0,point_uuid=identity,point_pointer=pointer)
                        assert packet['result']['ModuleStatus']['activePointUuid']==(identity if armed and pointer else None)
                        point_cases+=1
    known_bad_rejected=False
    if corrected_point:
        packet,_=one(blob,'Lucas',True,True,0.0,0,point_pointer='misaligned')
        assert packet['result']['ModuleStatus']['activePointUuid'] is None
        point_cases+=1
        bad=Path(image).parent.parent/'telemetry-v137'/'08388001_FW_V1_37_PONTO_ATUAL_EXPERIMENTAL.ota'
        if bad.exists():
            packet,_=one(bad.read_bytes(),'Lucas',True,True,0.0,0)
            assert packet['result']['ModuleStatus']['activePointUuid']=='40000000-0000-4000-8000-000000000003'
            known_bad_rejected=True
    for query in ['route','lubrificant',None]:
        packet,_=one(blob,'Carlos',True,True,1.5,0,query)
        assert 'ModuleStatus' not in packet['result']
    report={'status':'REGISTERED_HTTP_CALLBACK_TESTS_PASSED','candidateSha256':hashlib.sha256(blob).hexdigest(),
            'casesPassed':len(cases),'pointIdentityCases':point_cases,'knownBadV137ReproducedWithDistinctPointAndLubricant':known_bad_rejected,'zeroRegisterCompleteResponseCases':sum(c['registerCount']==0 for c in cases),
            'nonemptyHeaderCases':sum(c['registerCount']>0 for c in cases),'otherQueryRegressionCases':3,
            'maximumResponseHeaderBytes':max(c['responseBytes'] for c in cases),'httpEntry':hex(HTTP_ENTRY),
            'hardwareAccessed':False,'fullFirmwareEmulation':False,
            'limitations':['Libc, allocation, HTTP socket I/O and bounded THead length extraction modeled.','Nonempty register streaming, physical RFID/sensor, boot and storage not emulated.']}
    Path(output).write_text(json.dumps(report,indent=2),encoding='utf-8');print(json.dumps(report))


if __name__=='__main__':
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('image',type=Path);p.add_argument('original',type=Path);p.add_argument('--packages',type=Path,required=True);p.add_argument('--output',type=Path,required=True);a=p.parse_args()
    run(a.image,a.original,a.packages,a.output)
