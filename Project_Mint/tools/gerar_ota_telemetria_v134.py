"""Historical V1.34/V1.35 generator: WRONG TRANSPORT HOOK, do not install.

Hardware validation showed that this patches the serial command handler,
not the registered HTTP callback. Use gerar_ota_telemetria_v136.py instead.
The code is retained for audit/reproduction and shared assembler utilities.

Does not upload, reboot, alter eFuses or access a physical device. The original
serial path is intentionally unchanged because its output capacity is unproven.
"""
import argparse
import hashlib
import json
import struct
import zlib
from pathlib import Path
from preparar_correcao_rota_v134 import EXPECTED, FIXES
from finalizar_ota_rota_v134 import validate

BASE = 0xA0000000
HOOK = 0xA0012A08
CONTINUE = 0xA0012A12
SPRINTF = 0xA00458E6
SOURCE = 'direct-snapshot-v134'
FORMAT = ('{"jsonrpc":"2.0.0","result":{"ModuleStatus":{"version":2,'
          '"source":"direct-snapshot-v134","userName":%s,"userIdentified":%s,'
          '"applicationActive":%s,"flowDetected":%s,"lubricating":%s,"mode":"unknown"},'
          '"RegisterQtd":%u,"Registers":[')
REG = {n:i for i,n in enumerate(['zero','ra','sp','gp','tp','t0','t1','t2','s0','s1','a0','a1','a2','a3','a4','a5','a6','a7','s2','s3','s4','s5','s6','s7','s8','s9','s10','s11','t3','t4','t5','t6'])}


class Assembler:
    def __init__(self, base):
        self.base=base;self.code=bytearray();self.labels={};self.fixups=[]
    @property
    def pc(self):return self.base+len(self.code)
    def word(self,x):self.code+=struct.pack('<I',x & 0xFFFFFFFF)
    def label(self,name):
        if name in self.labels:raise ValueError('Duplicate assembler label: '+name)
        self.labels[name]=self.pc
    def i(self,op,funct,rd,rs,imm):
        assert -2048<=imm<2048
        self.word(((imm&4095)<<20)|(REG[rs]<<15)|(funct<<12)|(REG[rd]<<7)|op)
    def addi(self,d,s,n):self.i(0x13,0,d,s,n)
    def andi(self,d,s,n):self.i(0x13,7,d,s,n)
    def srli(self,d,s,n):self.i(0x13,5,d,s,n)
    def lw(self,d,s,n):self.i(3,2,d,s,n)
    def lbu(self,d,s,n):self.i(3,4,d,s,n)
    def store(self,funct,s,b,n):
        assert -2048<=n<2048
        self.word((((n&4095)>>5)<<25)|(REG[s]<<20)|(REG[b]<<15)|(funct<<12)|((n&31)<<7)|0x23)
    def sw(self,s,b,n):self.store(2,s,b,n)
    def sb(self,s,b,n):self.store(0,s,b,n)
    def mv(self,d,s):self.addi(d,s,0)
    def li(self,d,n):
        n &= 0xFFFFFFFF;upper=((n+0x800)>>12)&0xFFFFF;lower=n&4095
        if lower>=2048:lower-=4096
        self.word((upper<<12)|(REG[d]<<7)|0x37);self.addi(d,d,lower)
    def address(self,d,label):
        self.fixups.append(('address',len(self.code),d,label));self.li(d,0)
    def branch(self,funct,a,b,label):
        self.fixups.append(('branch',len(self.code),funct,a,b,label));self.word(0)
    def beq(self,a,b,label):self.branch(0,a,b,label)
    def bne(self,a,b,label):self.branch(1,a,b,label)
    def bltu(self,a,b,label):self.branch(6,a,b,label)
    def bgeu(self,a,b,label):self.branch(7,a,b,label)
    def jump(self,label):self.beq('zero','zero',label)
    def absolute_call(self,target):self.li('t0',target);self.i(0x67,0,'ra','t0',0)
    def emit_literal(self,register,byte):self.addi('t6','zero',byte);self.sb('t6',register,0);self.addi(register,register,1)
    def finish(self):
        for f in self.fixups:
            if f[0]=='address':
                _,off,reg,label=f;v=self.labels[label];hi=((v+0x800)>>12)&0xFFFFF;lo=v&4095
                if lo>=2048:lo-=4096
                struct.pack_into('<II',self.code,off,(hi<<12)|(REG[reg]<<7)|0x37,((lo&4095)<<20)|(REG[reg]<<15)|(REG[reg]<<7)|0x13)
            else:
                _,off,funct,a,b,label=f;n=self.labels[label]-(self.base+off)
                assert n%2==0 and -4096<=n<4096
                imm=n&8191;word=(((imm>>12)&1)<<31)|(((imm>>5)&63)<<25)|(REG[b]<<20)|(REG[a]<<15)|(funct<<12)|(((imm>>1)&15)<<8)|(((imm>>11)&1)<<7)|0x63
                struct.pack_into('<I',self.code,off,word)
        return bytes(self.code)


def make_code(address, caller='legacy-stream', point_telemetry=False):
    if caller not in ('legacy-stream','http-registers'):
        raise ValueError('Unknown caller ABI')
    if point_telemetry and caller!='http-registers':raise ValueError('Point telemetry requires audited HTTP ABI')
    frame=400 if point_telemetry else 320
    saved=320 if point_telemetry else 0
    a=Assembler(address)
    a.addi('sp','sp',-frame)
    for reg,off in [('ra',0),('s1',4),('s2',8),('s3',12),('s4',16)]:a.sw(reg,'sp',off+saved)
    a.mv('s1','a0');a.mv('s2','a2')
    # Single-core M-mode snapshot: only copy flags, sensor sample and public name
    # with MIE held off; formatting and networking run with original MIE restored.
    a.word((0x300<<20)|(8<<15)|(7<<12)|(REG['t0']<<7)|0x73) # csrrci t0,mstatus,8
    a.sw('t0','sp',40)
    a.lw('t1','s0',0x204);a.sw('t1','sp',32)
    a.lw('t1','s0',0x358);a.sw('t1','sp',36)
    a.addi('t1','s0',0x264);a.addi('t2','sp',64);a.addi('t3','zero',31)
    a.label('snapshot_name');a.lbu('t4','t1',0);a.sb('t4','t2',0);a.addi('t1','t1',1);a.addi('t2','t2',1);a.addi('t3','t3',-1);a.bne('t3','zero','snapshot_name');a.sb('zero','t2',0)
    if point_telemetry:
        if point_telemetry=='selected-point':
            # app+304 is the point UUID pointer used by native register saving
            # and point/tag comparison. app+308 and +30C are LUBRICANT, not point.
            # Copy only while armed, under the same interrupt-protected snapshot.
            a.sw('zero','sp',304)
            for off in range(0,16,4):a.sw('zero','sp',288+off)
            a.lw('t1','sp',32);a.andi('t1','t1',1);a.beq('t1','zero','snapshot_point_done')
            a.lw('t2','s0',0x304);a.beq('t2','zero','snapshot_point_done')
            a.andi('t1','t2',3);a.bne('t1','zero','snapshot_point_done')
            for off in range(0,16,4):a.lw('t1','t2',off);a.sw('t1','sp',288+off)
            a.sw('t2','sp',304)
            a.label('snapshot_point_done')
        else:
            # Historical V1.37 hypothesis disproved physically: these fields
            # contain lubricant identity. Retained only for reproduction.
            for off in range(0,16,4):a.lw('t1','s0',0x30C+off);a.sw('t1','sp',288+off)
            a.lw('t1','s0',0x308);a.sw('t1','sp',304)
    a.lw('t0','sp',40);a.andi('t0','t0',8)
    a.word((0x300<<20)|(REG['t0']<<15)|(2<<12)|0x73) # csrs mstatus,t0
    # The public name is at +0x264. Do NOT expose the unrelated +0x284 buffer.
    a.lw('t0','sp',32);a.srli('t0','t0',26);a.andi('t0','t0',1);a.sw('t0','sp',44)
    a.address('s3','null');a.beq('t0','zero','name_done')
    a.addi('s3','sp',96);a.mv('s4','s3');a.emit_literal('s4',34)
    a.addi('t1','sp',64);a.address('t5','hex')
    a.label('escape');a.lbu('t2','t1',0);a.beq('t2','zero','escape_done');a.addi('t1','t1',1)
    a.addi('t3','zero',32);a.bltu('t2','t3','escape_control')
    a.addi('t3','zero',34);a.beq('t2','t3','escape_slash');a.addi('t3','zero',92);a.beq('t2','t3','escape_slash')
    a.label('copy_byte');a.sb('t2','s4',0);a.addi('s4','s4',1);a.jump('escape')
    a.label('escape_slash');a.emit_literal('s4',92);a.jump('copy_byte')
    a.label('escape_control')
    for byte in b'\\u00':a.emit_literal('s4',byte)
    a.srli('t3','t2',4);a.word((REG['t5']<<20)|(REG['t3']<<15)|(REG['t3']<<7)|0x33);a.lbu('t3','t3',0);a.sb('t3','s4',0);a.addi('s4','s4',1)
    a.andi('t3','t2',15);a.word((REG['t5']<<20)|(REG['t3']<<15)|(REG['t3']<<7)|0x33);a.lbu('t3','t3',0);a.sb('t3','s4',0);a.addi('s4','s4',1);a.jump('escape')
    a.label('escape_done');a.emit_literal('s4',34);a.sb('zero','s4',0)
    a.label('name_done')
    # Reproduce the firmware's existing sensor comparison at A0019C98:
    # 1.0 <= flow. Reject negative, NaN and infinity using IEEE754 bit ordering.
    a.lw('t0','sp',36);a.li('t1',0x3F800000);a.addi('t2','zero',0);a.bltu('t0','t1','flow_done')
    a.li('t1',0x7F800000);a.bgeu('t0','t1','flow_done');a.addi('t2','zero',1)
    a.label('flow_done');a.sw('t2','sp',48)
    a.lw('t0','sp',32);a.andi('t0','t0',1);a.sw('t0','sp',52)
    a.word((REG['t2']<<20)|(REG['t0']<<15)|(7<<12)|(REG['t0']<<7)|0x33);a.sw('t0','sp',56)
    if point_telemetry:
        a.address('a7','null')
        a.lw('t0','sp',52);a.beq('t0','zero','point_done')
        a.lw('t0','sp',304);a.beq('t0','zero','point_done')
        a.addi('a7','sp',344);a.mv('t4','a7');a.emit_literal('t4',34);a.address('t5','hex')
        # Native UUID layout is four little-endian uint32 words, formatted
        # in word order. Halfword order matches the original %08X/%04X API.
        for index in range(32):
            if index in (8,12,16,20):a.emit_literal('t4',45)
            if index%8==0:a.lw('t0','sp',288+(index//8)*4)
            a.srli('t1','t0',28-(index%8)*4);a.andi('t1','t1',15)
            a.word((REG['t5']<<20)|(REG['t1']<<15)|(REG['t1']<<7)|0x33)
            a.lbu('t1','t1',0);a.sb('t1','t4',0);a.addi('t4','t4',1)
        a.emit_literal('t4',34);a.sb('zero','t4',0)
        a.label('point_done');a.sw('s2','sp',0)
    a.mv('a0','s1');a.address('a1','format');a.mv('a2','s3')
    for reg,off,key in [('a3',44,'identified'),('a4',52,'armed'),('a5',48,'flowarg'),('a6',56,'applying')]:
        a.address(reg,'false');a.lw('t0','sp',off);a.beq('t0','zero',key+'_done');a.address(reg,'true');a.label(key+'_done')
    if not point_telemetry:a.mv('a7','s2')
    a.absolute_call(SPRINTF)
    # The historical V1.34/V1.35 stream hook was misidentified as HTTP.
    # Preserve its bytes for reproduction; the corrected HTTP caller has a
    # different displaced instruction and must retain a0 as formatter length.
    if caller=='http-registers':
        a.lw('a5','s0',0x4A0)
        a.lw('t0','sp',saved)
    else:
        a.mv('a4','a0');a.lw('a0','s0',0x3C8)
        a.lw('t0','sp',0);a.addi('t0','t0',2)
    for reg,off in [('s1',4),('s2',8),('s3',12),('s4',16)]:a.lw(reg,'sp',off+saved)
    a.mv('ra','t0');a.addi('sp','sp',frame);a.i(0x67,0,'zero','ra',0)
    code_end=a.pc
    fmt=FORMAT.replace('"version":2','"version":3').replace('"mode":"unknown"','"mode":"unknown","activePointUuid":%s') if point_telemetry else FORMAT
    if point_telemetry=='selected-point':fmt=fmt.replace('"version":3','"version":4').replace('direct-snapshot-v134','direct-point-v134')
    for label,data in [('null',b'null\0'),('false',b'false\0'),('true',b'true\0'),('hex',b'0123456789abcdef\0'),('format',fmt.encode()+b'\0')]:a.label(label);a.code+=data
    return a.finish(),{'start':hex(address),'codeEnd':hex(code_end),'labels':{k:hex(v) for k,v in a.labels.items()}}


def build(source,output):
    original=source.read_bytes()
    if hashlib.sha256(original).hexdigest()!=EXPECTED:raise ValueError('Original differs from audited image')
    if output.resolve()==source.resolve():raise ValueError('Do not overwrite original')
    validate(original)
    hook_offset=HOOK-BASE+0x1200
    if original[hook_offset:hook_offset+10].hex()!='ef20f36d2a870325843c':raise ValueError('HTTP caller differs')
    if struct.unpack_from('<I',original,0x10A418)[0]!=0x3F800000:raise ValueError('Sensor threshold differs')
    candidate=bytearray(original)
    for offset,imm,_ in FIXES:
        word=struct.unpack_from('<I',candidate,offset)[0]
        struct.pack_into('<I',candidate,offset,(word&0xFFFFF)|((imm&4095)<<20))
    candidate+=bytes((-len(candidate))%16)
    address=BASE+len(candidate)-0x1200
    code,layout=make_code(address);candidate+=code;candidate+=bytes((-len(candidate))%16)
    displacement=address-HOOK;upper=(displacement+0x800)>>12;lower=displacement-(upper<<12)
    patch=struct.pack('<IIH',(upper<<12)|(5<<7)|0x17,((lower&4095)<<20)|(5<<15)|(1<<7)|0x67,0x0001)
    candidate[hook_offset:hook_offset+10]=patch
    struct.pack_into('<I',candidate,0x284,len(candidate)-0x1200)
    struct.pack_into('<I',candidate,0x2FC,zlib.crc32(candidate[0x200:0x2FC]))
    struct.pack_into('<I',candidate,0x14,len(candidate)-0x200)
    candidate[0x40:0x60]=hashlib.sha256(candidate[0x200:]).digest()
    integrity=validate(candidate)
    # Worst case: every public name byte needs a 6-byte JSON escape.
    maximum_header=len(FORMAT)-5*2-2+188+5*5+10
    assert maximum_header<512
    allowed=set(range(0x14,0x18))|set(range(0x40,0x60))|set(range(0x284,0x288))|set(range(0x2FC,0x300))|set(range(hook_offset,hook_offset+10))|{o+i for o,_,_ in FIXES for i in range(4)}
    changes=[i for i in range(len(original)) if original[i]!=candidate[i]]
    assert set(changes)<=allowed
    output.parent.mkdir(parents=True,exist_ok=True)
    with output.open('xb') as f:f.write(candidate)
    manifest={'status':'EXPERIMENTAL_NOT_HARDWARE_VALIDATED','file':str(output),'originalSha256':EXPECTED,'integrity':integrity,'layout':layout,'hook':hex(HOOK),'continuation':hex(CONTINUE),'patchedOriginalOffsets':[hex(i) for i in changes],'addedBytes':len(candidate)-len(original),'maxHeaderBytesBound':maximum_header,'originalHttpBufferBytes':512,'extraStackBytes':320,'transport':'HTTP getdatas.api?registers ONLY; original USB output unchanged','protocol':'ModuleStatus version 2: direct snapshot; no fabricated boot ID, counter, UUID or mode','hardwareAccessed':False,'physicalInstallationAuthorized':False,'pending':['Physical boot, task stack margin, sensor and operator/logout checks.','Partition capacity, recovery and original installed binary identity.'],'originalPreserved':hashlib.sha256(source.read_bytes()).hexdigest()==EXPECTED}
    output.with_suffix('.manifest.json').write_text(json.dumps(manifest,indent=2),encoding='utf-8')
    output.with_suffix('.sha256').write_text(integrity['sha256']+'  '+output.name+'\n',encoding='ascii')
    print(json.dumps(manifest,indent=2));return manifest


if __name__=='__main__':
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('firmware',type=Path);p.add_argument('output',type=Path);args=p.parse_args();build(args.firmware,args.output)
