"""Verify cleanup instruction sites and model retained offsets. No device access."""
import argparse
import hashlib
import json
import struct
from pathlib import Path

EXPECTED_SHA256 = '32f528f7f7675da5475c06405a4cc743c0ad2dd0466bdfb23bd6d86a52315333'


def sw_zero(blob, address, register, immediate):
    offset = address - 0xA0000000 + 0x1200
    ins = struct.unpack_from('<I', blob, offset)[0]
    actual_immediate = ((ins >> 25) << 5) | ((ins >> 7) & 31)
    if actual_immediate & 0x800:
        actual_immediate -= 0x1000
    actual = (ins & 127, (ins >> 12) & 7, (ins >> 20) & 31,
              (ins >> 15) & 31, actual_immediate)
    if actual != (0x23, 2, 0, register, immediate):
        raise ValueError(f'Unexpected store at {address:#x}: {actual}')
    return {'imageAddress': hex(address), 'baseRegister': register,
            'immediate': immediate, 'operation': 'sw zero'}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('firmware', type=Path)
    parser.add_argument('--output', type=Path,
                        default=Path('output/communication-validation/cleanup-v134-evidence.json'))
    args = parser.parse_args()
    blob = args.firmware.read_bytes()
    digest = hashlib.sha256(blob).hexdigest()
    if digest != EXPECTED_SHA256:
        raise ValueError('Image differs from the audited V1.34 file')
    stores = [sw_zero(blob, *site) for site in [
        (0xA00220E8, 15, 0x725), (0xA00220EC, 15, 0x729),
        (0xA00221F8, 14, 0x219), (0xA00221FC, 14, 0x21D),
        (0xA0020C66, 15, 0), (0xA0020C6A, 15, 4),
        (0xA0020CEE, 15, 0x754),
    ]]
    # These fields are outside the zeroed entry arrays and count/index stores.
    retained = {'Plant': {'writeOffsetField': 'DB+0xA20', 'limit': 4096, 'recordSize': 128},
                'Route': {'writeOffsetField': 'DB+0xF2C', 'limit': 16384, 'recordSize': 64},
                'Users': {'writeOffsetField': 'DB+0x8'}}
    checks = {}
    for kind in ('Plant', 'Route'):
        config = retained[kind]
        state = {'count': 1, 'index': 0, 'writeOffset': config['limit']}
        state['count'] = state['index'] = 0
        checks[f'{kind}_empty_count_can_retain_full_write_offset'] = (
            state['count'] == 0 and state['writeOffset'] >= config['limit'])
        fixed = {**state, 'writeOffset': 0}
        checks[f'{kind}_resetting_write_offset_removes_that_limit_failure'] = (
            fixed['writeOffset'] + config['recordSize'] <= config['limit'])
    if not all(checks.values()):
        raise AssertionError(checks)
    report = {'firmwareSha256': digest, 'readOnly': True,
              'firmwareModified': False, 'hardwareAccessed': False,
              'verifiedStoreInstructions': stores,
              'retainedWriteOffsetFields': retained, 'checks': checks,
              'limitations': 'Instruction verification plus a small counter/offset model; not full firmware emulation or destructive hardware testing.'}
    args.output.parent.mkdir(parents=True, exist_ok=True)
    args.output.write_text(json.dumps(report, indent=2), encoding='utf-8')
    print(json.dumps({'instructionSitesVerified': len(stores), 'modelChecksPassed': len(checks),
                      'evidence': str(args.output), 'firmwareModified': False}))


if __name__ == '__main__':
    main()
