"""Emulate the real V1.34 parent lookup instruction slice, not the whole device.

External UUID comparison and memcpy are modeled hooks because they use custom
CPU opcodes. No filesystem routines, flash writes, networking or device access.
"""
import argparse
import hashlib
import json
import struct
import sys
import uuid
from pathlib import Path


def run(original, candidate, package_dir, output):
    sys.path.insert(0, str(package_dir.resolve()))
    from unicorn import Uc, UC_ARCH_RISCV, UC_MODE_RISCV32, UC_HOOK_CODE
    from unicorn.riscv_const import UC_RISCV_REG_X1, UC_RISCV_REG_X10, UC_RISCV_REG_X11, UC_RISCV_REG_X12, UC_RISCV_REG_X18, UC_RISCV_REG_PC
    base, db, ptr = 0xA0000000, 0x20000000, 0x21000000
    start, end = 0xA0023A50, 0xA0023B18
    compare, memcpy = 0xA002223C, 0xA0047438
    ident = lambda kind, index: uuid.UUID(f'{kind}0000000-0000-4000-8000-{index:012x}').bytes
    cases = []
    for route_index in (0, 1, 7):
        for selected in (0, 1, 11, 35):
            expected_machine = selected // 3
            expected_plant = expected_machine // 3
            outcomes = {}
            for name, blob in [('original', original), ('candidate', candidate)]:
                emulator = Uc(UC_ARCH_RISCV, UC_MODE_RISCV32)
                emulator.mem_map(base, 0x200000)
                emulator.mem_write(base, blob[0x1200:])
                emulator.mem_map(db, 0x20000)
                emulator.mem_map(ptr, 0x1000)
                emulator.mem_write(ptr, struct.pack('<I', db))
                def put(offset, value):
                    emulator.mem_write(db+offset, struct.pack('<I', value))
                put(0xF24, route_index)
                put(0xA73C, 36)
                put(0x5730, 12)
                for i in range(36):
                    emulator.mem_write(db+0xA748+40*i, ident('3', i+1)+ident('2', i//3+1)+bytes(8))
                for i in range(12):
                    emulator.mem_write(db+0x573C+40*i, ident('2', i+1)+ident('1', i//3+1)+bytes(8))
                route = db+0xF30+72*route_index
                emulator.mem_write(route, ident('5', selected+1)+ident('3', selected+1)+bytes([255])*32)
                emulator.reg_write(UC_RISCV_REG_X18, ptr)
                hook_calls = {'compare': 0, 'memcpy': 0}
                def hook(uc, address, size, _):
                    if address not in (compare, memcpy):
                        return
                    a0, a1 = uc.reg_read(UC_RISCV_REG_X10), uc.reg_read(UC_RISCV_REG_X11)
                    if address == compare:
                        hook_calls['compare'] += 1
                        uc.reg_write(UC_RISCV_REG_X10, int(uc.mem_read(a0, 16) == uc.mem_read(a1, 16)))
                    else:
                        hook_calls['memcpy'] += 1
                        length = uc.reg_read(UC_RISCV_REG_X12)
                        assert length == 16
                        uc.mem_write(a0, bytes(uc.mem_read(a1, length)))
                    uc.reg_write(UC_RISCV_REG_PC, uc.reg_read(UC_RISCV_REG_X1))
                emulator.hook_add(UC_HOOK_CODE, hook)
                emulator.emu_start(start, end, timeout=1_000_000, count=10000)
                assert emulator.reg_read(UC_RISCV_REG_PC) == end, 'Slice did not reach normal continuation'
                result = bytes(emulator.mem_read(route, 64))
                expected = ident('5', selected+1)+ident('3', selected+1)+ident('2', expected_machine+1)+ident('1', expected_plant+1)
                if name == 'candidate':
                    assert result == expected, (route_index, selected, result.hex(), expected.hex())
                    assert hook_calls['memcpy'] == 2
                else:
                    assert result[32:] == bytes([255])*32
                outcomes[name] = {'allParentsCorrect': result == expected, 'hooks': hook_calls}
            cases.append({'routeIndex': route_index, 'componentIndex': selected, 'outcomes': outcomes})
    report = {'emulator': 'Unicorn RV32', 'instructionRange': [hex(start), hex(end)],
              'casesPassed': len(cases), 'binaryExecutions': len(cases)*2,
              'candidateSha256': hashlib.sha256(candidate).hexdigest(),
              'hardwareAccessed': False, 'fullFirmwareEmulation': False,
              'limitations': ['UUID comparison and memcpy are modeled external hooks.',
                             'Does not emulate storage, bootloader, route counters or display.'],
              'cases': cases}
    output.parent.mkdir(parents=True, exist_ok=True)
    output.write_text(json.dumps(report, indent=2), encoding='utf-8')
    print(json.dumps({k: report[k] for k in ('casesPassed', 'binaryExecutions', 'candidateSha256', 'hardwareAccessed')}))


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('original', type=Path)
    parser.add_argument('candidate', type=Path)
    parser.add_argument('--packages', type=Path, required=True)
    parser.add_argument('--output', type=Path, required=True)
    args = parser.parse_args()
    run(args.original.read_bytes(), args.candidate.read_bytes(), args.packages, args.output)
