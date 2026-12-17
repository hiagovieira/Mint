"""Offline RV32 execution of V1.39 callback and native Register.data appender.

Models filesystem/libc/UUID service; does NOT validate flash, boot, RTOS,
physical device or full network/USB RPC transport.
"""
import argparse,json,struct,sys
from pathlib import Path
from firmware_test_records import BASE,HOOK,CONTINUE,TOKEN,USER,EPOCH,uuid_bytes

def run(image,packages,output):
    sys.path.insert(0,str(Path(packages).resolve()))
    from unicorn import Uc,UC_ARCH_RISCV,UC_MODE_RISCV32,UC_HOOK_CODE
    from unicorn import riscv_const as r
    blob=Path(image).read_bytes();manifest=json.loads(Path(image).with_suffix('.manifest.json').read_text())
    labels={k:int(v,16) for k,v in manifest['diagnosticRecords']['labels'].items()}
    reg=lambda n:getattr(r,'UC_RISCV_REG_X'+str(n))
    app,db,heap,stack,stop=0x20000000,0x20010000,0x20100000,0x21008000,0xA01EFFF0
    def one(name,**options):
        uc=Uc(UC_ARCH_RISCV,UC_MODE_RISCV32)
        for addr,size in [(BASE,0x200000),(app,0x1000),(db,0x40000),(heap,0x10000),(0x21000000,0x10000),(0x62FC8000,0x1000),(0x62FD2000,0x1000),(0x20200000,0x1000)]:uc.mem_map(addr,size)
        uc.mem_write(BASE,blob[0x1200:])
        for address in [stop,0xA01F0000,0xA01F0010,0xA01F0020,0xA01F0030]:uc.mem_write(address,b'\x13\x00\x00\x00')
        w=lambda addr,value:uc.mem_write(addr,struct.pack('<I',value&0xFFFFFFFF))
        read=lambda addr:struct.unpack('<I',uc.mem_read(addr,4))[0]
        def cstr(addr):
            out=bytearray()
            while len(out)<1024:
                c=bytes(uc.mem_read(addr+len(out),1))
                if c==b'\0':return out.decode()
                out+=c
            raise AssertionError('unterminated string')
        w(app+0x4A0,db if not options.get('no_db') else 0)
        w(app+0x3A4,0x20200100);w(app+0x3A8,0x11223344)
        w(0x62FD2388,db if not options.get('mismatch_db') else db+16)
        w(app+0x204,options.get('armed',0));w(app+0x358,options.get('flow_bits',0))
        w(db+0x3C754,options.get('count',0));w(db+0x3C758,options.get('offset',0))
        w(db+0x14748,0 if options.get('missing_points') else 2)
        for i,key in enumerate(['point1','point2']):uc.mem_write(db+0x14754+i*40,uuid_bytes('50000000-0000-4000-8000-00000000000'+str(5+i)))
        w(db+0x50C,0 if options.get('missing_lubricant') else 1)
        uc.mem_write(db+0x518,uuid_bytes('40000000-0000-4000-8000-000000000003'))
        factory,fs,handle=0x20200200,0x20200300,0x20200400
        w(0x62FC8480,factory);w(factory+0x44,0xA01F0000)
        w(fs+0x3C,0xA01F0010);w(fs+0x40,0xA01F0020);w(handle+0x8C,0xA01F0030)
        node,text=app+0x700,app+0x800
        w(node+12,options.get('type',16));w(node+16,text)
        uc.mem_write(text,options.get('token',TOKEN).encode()+b'\0')
        uc.reg_write(reg(2),stack);uc.reg_write(reg(1),stop)
        uc.reg_write(r.UC_RISCV_REG_MSTATUS,0x7888) # FS dirty, MIE set
        uc.reg_write(reg(10),options.get('operation',1))
        uc.reg_write(reg(11),0 if options.get('no_node') else node)
        uc.reg_write(reg(12),0 if options.get('no_app') else app)
        saved={n:0x12340000+n for n in [8,9,18,19,20,21,22,23,24,25,26,27]}
        for n,value in saved.items():uc.reg_write(reg(n),value)
        if options.get('dispatch'):
            descriptor=app+0x900;w(descriptor+4,labels['callback']);w(descriptor+8,app)
            saved[8]=node;saved[9]=descriptor
            uc.reg_write(reg(8),node);uc.reg_write(reg(9),descriptor)
        allocations=[];records=[];opened=[];registrations=[];native_calls=[]
        def returned(value=0):uc.reg_write(reg(10),value&0xFFFFFFFF);uc.reg_write(r.UC_RISCV_REG_PC,uc.reg_read(reg(1)))
        def hook(_,pc,size,ctx):
            if pc==0xA0100AB6:
                n=uc.reg_read(reg(10));ptr=heap+sum((size+15)&~15 for _,size in allocations)
                assert n<=192 and ptr+n<heap+0x10000
                allocations.append((ptr,n));returned(ptr);return
            if pc==0xA004722E:
                dest,value,n=[uc.reg_read(reg(i)) for i in [10,11,12]];uc.mem_write(dest,bytes([value&255])*n);returned(dest);return
            if pc==0xA0047438:
                dest,src,n=[uc.reg_read(reg(i)) for i in [10,11,12]];uc.mem_write(dest,bytes(uc.mem_read(src,n)));returned(dest);return
            if pc==0xA00EA1E6:
                uc.mem_write(uc.reg_read(reg(10)),uuid_bytes('90000000-0000-4000-8000-'+str(len(records)+1).zfill(12)));returned();return
            if pc==0xA000D93C:returned();return # native logger, no emulated I/O
            if pc==0xA0021CC8:native_calls.append(pc)
            if pc==0xA0020E1E:
                # th.mula: a5 += a4*a3, native vector lookup address.
                uc.reg_write(reg(15),(uc.reg_read(reg(15))+uc.reg_read(reg(14))*uc.reg_read(reg(13)))&0xFFFFFFFF)
                uc.reg_write(r.UC_RISCV_REG_PC,pc+4);return
            if pc==0xA00211AC:
                uc.reg_write(reg(10),(uc.reg_read(reg(10))+uc.reg_read(reg(14))*uc.reg_read(reg(15)))&0xFFFFFFFF)
                uc.reg_write(r.UC_RISCV_REG_PC,pc+4);return
            if pc==0xA0021D80:
                # th.lrw a3,(s0,s1<<2), native record checksum.
                uc.reg_write(reg(13),read(uc.reg_read(reg(8))+uc.reg_read(reg(9))*4));uc.reg_write(r.UC_RISCV_REG_PC,pc+4);return
            if pc==0xA01F0000:returned(fs);return
            if pc==0xA01F0010:
                path=cstr(uc.reg_read(reg(11)));assert path=='Register.data',path
                opened.append(path);returned(handle);return
            if pc==0xA01F0030:
                h,p,offset,n=[uc.reg_read(reg(i)) for i in [10,11,12,13]]
                assert h==handle and n==128 and offset==len(records)*128
                if options.get('fail_write')==len(records)+1:returned(-1);return
                records.append(bytes(uc.mem_read(p,n)));returned(0);return
            if pc==0xA01F0020:returned();return
            if pc==0xA000681C:
                registrations.append([uc.reg_read(reg(i)) for i in range(10,18)]);returned(1);return
        uc.hook_add(UC_HOOK_CODE,hook)
        entry,end=(0xA0006378,0xA0006384) if options.get('dispatch') else (labels['callback'],stop)
        try:uc.emu_start(entry,end,timeout=2_000_000,count=200000)
        except Exception as e:raise RuntimeError(name+' PC='+hex(uc.reg_read(r.UC_RISCV_REG_PC))) from e
        assert uc.reg_read(r.UC_RISCV_REG_PC)==end,name
        result=json.loads(cstr(uc.reg_read(reg(10))))
        if options.get('dispatch'):assert read(stack+0x1C)==uc.reg_read(reg(10))
        assert all(uc.reg_read(reg(n))==value for n,value in saved.items()),name+' ABI'
        assert uc.reg_read(reg(2))==stack
        for record in records:
            assert len(record)==128 and sum(struct.unpack('<32I',record))&0xFFFFFFFF==0
            assert record[:4]==struct.pack('<I',0x52454749)
            assert record[24:40]==uuid_bytes(USER)
            assert struct.unpack_from('<I',record,88)[0]==0x80000001
        if options.get('repeat'):
            uc.reg_write(reg(10),1);uc.reg_write(reg(11),node);uc.reg_write(reg(12),app);uc.reg_write(reg(1),stop)
            uc.emu_start(labels['callback'],stop,timeout=2_000_000,count=200000)
            assert json.loads(cstr(uc.reg_read(reg(10))))['status']=='register_buffer_not_empty'
            assert len(records)==2
        if name=='success':
            uc.reg_write(reg(8),app);uc.reg_write(reg(10),0x20200100)
            for i in range(11,18):uc.reg_write(reg(i),i)
            uc.emu_start(HOOK,CONTINUE,timeout=2_000_000,count=10000)
            assert len(registrations)==2
            assert registrations[0]==[0x20200100]+list(range(11,18))
            assert registrations[1]==[0x20200100,labels['command'],labels['callback'],app,13,0,0,0]
            assert uc.reg_read(reg(15))==0x11223344 and uc.reg_read(reg(2))==stack
        return result,records,len(native_calls),read(db+0x3C754),opened
    cases=[('success',{},'created',2),('native_rpc_callback_dispatch',{'dispatch':True},'created',2),('repeat',{'repeat':True},'created',2),
      ('wrong_token',{'token':'NO'},'invalid_request',0),('extra_token',{'token':TOKEN+'X'},'invalid_request',0),
      ('array',{'type':32},'invalid_request',0),('read',{'operation':0},'invalid_request',0),
      ('no_node',{'no_node':True},'invalid_request',0),('no_app',{'no_app':True},'invalid_request',0),
      ('no_db',{'no_db':True},'invalid_request',0),('wrong_db',{'mismatch_db':True},'invalid_request',0),
      ('existing',{'count':1},'register_buffer_not_empty',0),('ring_offset',{'offset':128},'register_buffer_not_empty',0),
      ('points_missing',{'missing_points':True},'catalogue_missing',0),('lubricant_missing',{'missing_lubricant':True},'catalogue_missing',0),
      ('armed',{'armed':1},'application_active_check_registers_no_retry',0),('flow',{'flow_bits':0x3F800000},'application_active_check_registers_no_retry',0),
      ('nan',{'flow_bits':0x7FC00000},'application_active_check_registers_no_retry',0),
      ('fail_first',{'fail_write':1},'write_failed_check_registers_no_retry',0),
      ('fail_second',{'fail_write':2},'write_failed_check_registers_no_retry',1)]
    results=[];fixture=[]
    for name,options,status,count in cases:
        result,records,calls,total,opened=one(name,**options)
        assert result['status']==status and len(records)==count,(name,result,len(records))
        assert total==options.get('count',0)+count,(name,total)
        results.append({'name':name,'status':status,'created':count,'nativeAppendCalls':calls})
        if name=='success':
            for i,record in enumerate(records):
                epoch=struct.unpack_from('<I',record,20)[0];qty,pmax,pavg=struct.unpack_from('<3f',record,72)
                assert epoch==EPOCH+i*60 and qty==[60,20][i] and pmax==30 and pavg==25
                assert record[40:56]==uuid_bytes('50000000-0000-4000-8000-00000000000'+str(i+5))
                fixture.append({'Registro':i+1,'Epoch':epoch,'Usuario':USER,'Tag':'50000000-0000-4000-8000-00000000000'+str(i+5),'Lubrificante':'40000000-0000-4000-8000-000000000003','Quantidade':qty,'Pressao Maxima':pmax,'Pressao Media':pavg,'Tempo':[20,10][i],'Flags':2147483649})
            output.mkdir(parents=True,exist_ok=True)
            (output/'Register.data.EMULATED-ONLY.bin').write_bytes(b''.join(records))
    report={'status':'OFFLINE_EMULATION_PASSED','cases':results,'hardwareAccessed':False,'installed':False,'limitations':['Native filesystem, RTOS and boot not emulated.','Full HTTP/USB insert dispatch and nonempty download need bench validation.']}
    (output/'emulation-validation.json').write_text(json.dumps(report,indent=2))
    (output/'registers-TESTE-emulated.json').write_text(json.dumps(fixture,indent=2))
    return report

if __name__=='__main__':
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('image',type=Path);p.add_argument('--packages',default='../build_tmp/firmware_investigation/emulation-packages');p.add_argument('--output',type=Path,required=True);args=p.parse_args()
    print(json.dumps(run(args.image,args.packages,args.output),indent=2))

