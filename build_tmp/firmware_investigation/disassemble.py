import sys,struct,json
from pathlib import Path
sys.path.insert(0,'build_tmp/firmware_investigation/packages')
from capstone import *
data=Path(r'C:/Users/Theo/Downloads/08388001_FW_V_1_32 (1).ota').read_bytes()
base=0xa0000000; offset=0x1200
cs=Cs(CS_ARCH_RISCV,CS_MODE_RISCV32|CS_MODE_RISCVC)
cs.skipdata=True
cs.skipdata_callback=lambda code,size,offset,user_data: 4 if offset+1<size and (ord(code[offset])&3)==3 else 2
inst=list(cs.disasm(data[offset:offset+0x125000],base))
Path('build_tmp/firmware_investigation/disassembly.txt').write_text('\n'.join(f'{i.address:08x} {i.mnemonic:12} {i.op_str}' for i in inst),encoding='utf-8')
print('instructions',len(inst));print('\n'.join(f'{i.address:08x} {i.mnemonic} {i.op_str}' for i in inst[:15]))
strings=[b'fuserFunction\0',b'fInsertUser\0',b'fDeleteUser\0',b'uuid\0',b'{"jsonrpc":"2.0.0","result":{"User":"Done"}}\0',b'Users.data\0']
targets={}
for s in strings:
 off=data.find(s); addr=base+off-offset;targets[addr]=s.decode('ascii').rstrip('\0'); print(hex(addr),targets[addr])
hits=[]
regs={}
for idx,i in enumerate(inst):
 op=i.op_str.split(', ')
 try:
  if i.mnemonic=='lui':regs[op[0]]=int(op[1],0)<<12
  elif i.mnemonic=='auipc':regs[op[0]]=i.address+(int(op[1],0)<<12)
  elif i.mnemonic=='addi':
   if op[1] in regs:
    value=(regs[op[1]]+int(op[2],0))&0xffffffff;regs[op[0]]=value
    if value in targets:hits.append({'address':hex(i.address),'target':targets[value],'context':[f'{j.address:08x} {j.mnemonic} {j.op_str}' for j in inst[max(0,idx-8):idx+12]]})
   else:regs.pop(op[0],None)
  elif i.mnemonic=='c.addi':
   if op[0] in regs:
    value=(regs[op[0]]+int(op[1],0))&0xffffffff;regs[op[0]]=value
    if value in targets:hits.append({'address':hex(i.address),'target':targets[value],'context':[f'{j.address:08x} {j.mnemonic} {j.op_str}' for j in inst[max(0,idx-8):idx+12]]})
  elif i.mnemonic in ['mv','c.mv']:
   if op[1] in regs:regs[op[0]]=regs[op[1]]
   else:regs.pop(op[0],None)
  elif i.mnemonic in ['jal','jalr','c.jalr']:regs.clear()
  elif op:regs.pop(op[0],None)
 except (ValueError,IndexError):pass
Path('build_tmp/firmware_investigation/xrefs.json').write_text(json.dumps(hits,indent=2),encoding='utf-8')
print(json.dumps([{'address':h['address'],'target':h['target']} for h in hits],indent=2))
