"""Offline assembler for an explicit, bounded diagnostic record command.

Never runs on boot. Uses the native plant-record appender, NOT the route
completion path. Exact V1.34 native ABI; not portable to other firmware.
"""
import struct
from gerar_ota_telemetria_v134 import Assembler, BASE, REG

HOOK = 0xA0019A50
CONTINUE = 0xA0019A58
TOKEN = 'CRIAR_2_REGISTROS_TESTE'
USER = '60000000-0000-4000-8000-FFFFFFFFFFFE'
EPOCH = 1796817600  # 2026-12-09 12:00 UTC; synthetic timestamp, not execution time.

def uuid_bytes(value):
    value=value.replace('-','')
    return struct.pack('<4I',*[int(value[i:i+8],16) for i in range(0,32,8)])

def verify_source(blob):
    sites={HOOK:'efc0dedc8327843a',0xA0006378:'dc40',
           0xA0021D38:'232a7401',0xA0021D5C:'24cc',
           0xA0021D6C:'27242405',0xA0021D80:'8b469444'}
    for pc,raw in sites.items():
        off=pc-BASE+0x1200
        if blob[off:off+len(bytes.fromhex(raw))].hex()!=raw:
            raise ValueError('Native diagnostic ABI differs at '+hex(pc))

def make_test_code(address):
    a=Assembler(address)
    # Registration wrapper retains RegisterQtd and adds one new type13 command.
    a.addi('sp','sp',-16);a.sw('ra','sp',12)
    a.absolute_call(0xA000681C)
    a.lw('a0','s0',0x3A4);a.address('a1','command');a.address('a2','callback')
    a.mv('a3','s0');a.addi('a4','zero',13)
    for reg in ['a5','a6','a7']:a.addi(reg,'zero',0)
    a.absolute_call(0xA000681C)
    a.lw('a5','s0',0x3A8);a.lw('ra','sp',12);a.addi('sp','sp',16)
    a.li('t0',CONTINUE);a.i(0x67,0,'zero','t0',0)
    a.label('callback')
    a.addi('sp','sp',-32)
    for reg,off in [('ra',28),('s0',24),('s1',20),('s2',16)]:a.sw(reg,'sp',off)
    a.mv('s0','a2');a.addi('s2','zero',0)
    a.addi('t0','zero',1);a.bne('a0','t0','invalid')
    a.beq('a1','zero','invalid');a.beq('s0','zero','invalid')
    a.lw('t0','a1',12);a.andi('t0','t0',255);a.addi('t1','zero',16)
    a.bne('t0','t1','invalid')  # cJSON string only, not arrays/numbers.
    a.lw('t0','a1',16);a.beq('t0','zero','invalid')
    a.address('t1','token');a.addi('t4','zero',len(TOKEN)+1)
    a.label('compare');a.lbu('t2','t0',0);a.lbu('t3','t1',0)
    a.bne('t2','t3','invalid');a.addi('t0','t0',1);a.addi('t1','t1',1)
    a.addi('t4','t4',-1);a.bne('t4','zero','compare')
    a.lw('s1','s0',0x4A0);a.beq('s1','zero','invalid')
    a.li('t0',0x62FD2388);a.lw('t0','t0',0);a.bne('t0','s1','invalid')
    a.li('t0',0x3C754);a.word((REG['s1']<<20)|(REG['t0']<<15)|(REG['s1']<<7)|0x33)
    a.lw('t0','s1',0);a.bne('t0','zero','not_empty')
    a.lw('t0','s1',4);a.bne('t0','zero','not_empty')
    # Existence only: native vector lookups don't write catalogue or route.
    for label,target in [('point1',0xA0020DB2),('point2',0xA0020DB2),('lubricant',0xA002114E)]:
        a.address('a0',label);a.absolute_call(target);a.beq('a0','zero','missing')
    for i,(quantity,duration) in enumerate([(60.0,20),(20.0,10)]):
        # Check again before EACH append, including possible partial success.
        a.lw('t0','s1',0);a.addi('t1','zero',i);a.bne('t0','t1','changed')
        a.lw('t0','s1',4);a.addi('t1','zero',i*128);a.bne('t0','t1','changed')
        a.lw('t0','s0',0x204);a.andi('t0','t0',1);a.bne('t0','zero','busy')
        a.lw('t0','s0',0x358);a.bne('t0','zero','busy')
        a.li('a0',EPOCH+i*60);a.address('a1','user');a.address('a2','point'+str(i+1));a.address('a3','lubricant')
        a.addi('a4','zero',duration);a.li('a5',0x80000000)
        for f,value in [(10,quantity),(11,30.0),(12,25.0)]:
            a.li('t0',struct.unpack('<I',struct.pack('<f',value))[0])
            a.word(0xF0000053|(REG['t0']<<15)|(f<<7))  # fmv.w.x faN,t0
        a.absolute_call(0xA0021CC8);a.bne('a0','zero','write_failed')
        a.addi('s2','s2',1)
        a.lw('t0','s1',0);a.addi('t1','zero',i+1);a.bne('t0','t1','changed')
        a.lw('t0','s1',4);a.addi('t1','zero',(i+1)*128);a.bne('t0','t1','changed')
    a.address('s1','ok');a.jump('respond')
    for label in ['invalid','not_empty','missing','changed','busy','write_failed']:
        a.label(label);a.address('s1',label+'_json');a.jump('respond')
    # Callback result is heap-owned JSON text. Generic RPC dispatcher frees it.
    a.label('respond');a.addi('a0','zero',192);a.absolute_call(0xA0100AB6)
    a.beq('a0','zero','return');a.mv('t0','a0');a.mv('t1','s1')
    a.label('copy_result');a.lbu('t2','t1',0);a.sb('t2','t0',0)
    a.addi('t0','t0',1);a.addi('t1','t1',1);a.bne('t2','zero','copy_result')
    # Each result reports actual native successful calls (0,1,2).
    # created count is also independently checked against RegisterQtd by host.
    a.label('return')
    for reg,off in [('ra',28),('s0',24),('s1',20),('s2',16)]:a.lw(reg,'sp',off)
    a.addi('sp','sp',32);a.i(0x67,0,'zero','ra',0)
    code_end=a.pc
    strings={'command':'TestReportRecords','token':TOKEN,'ok':'{"test":true,"status":"created","created":2}',
      'invalid_json':'{"test":true,"status":"invalid_request"}',
      'not_empty_json':'{"test":true,"status":"register_buffer_not_empty"}',
      'missing_json':'{"test":true,"status":"catalogue_missing"}',
      'changed_json':'{"test":true,"status":"state_changed_check_registers_no_retry"}',
      'busy_json':'{"test":true,"status":"application_active_check_registers_no_retry"}',
      'write_failed_json':'{"test":true,"status":"write_failed_check_registers_no_retry"}'}
    for label,value in strings.items():a.label(label);a.code+=value.encode()+b'\0'
    a.code+=bytes((-a.pc)%4)
    for label,value in [('user',USER),('point1','50000000-0000-4000-8000-000000000005'),('point2','50000000-0000-4000-8000-000000000006'),('lubricant','40000000-0000-4000-8000-000000000003')]:
        a.label(label);a.code+=uuid_bytes(value)
    return a.finish(),{'start':hex(address),'codeEnd':hex(code_end),'labels':{k:hex(v) for k,v in a.labels.items()},'command':'TestReportRecords','syntheticUser':USER,'syntheticFlag':2147483648,'epoch':EPOCH,'maxRecords':2,'requiresEmptyBuffer':True,'automaticExecution':False,'routeCompletion':False}
