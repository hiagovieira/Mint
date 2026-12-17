"""Verify candidate telemetry sites in the audited image, without patching it.

These checks establish instruction/data locations, not live semantic correctness.
No device access, code injection, firmware update or configuration change.
"""
import argparse
import hashlib
import json
import struct
from pathlib import Path

EXPECTED = '32f528f7f7675da5475c06405a4cc743c0ad2dd0466bdfb23bd6d86a52315333'


def inspect(source, output):
    blob = source.read_bytes()
    if hashlib.sha256(blob).hexdigest() != EXPECTED:
        raise ValueError('Only the exact audited original is supported')
    def verify(address, expected):
        offset = address-0xA0000000+0x1200
        actual = blob[offset:offset+len(bytes.fromhex(expected))]
        if actual.hex() != expected:
            raise ValueError(f'Instruction differs at {address:#x}')
        return {'address': hex(address), 'fileOffset': hex(offset), 'bytes': expected}
    sites = {
        'debugFlagsLoad': verify(0xA0010C42, '03a64420'),
        'debugFlagsMaskBit0': verify(0xA0010C4C, '058a'),
        'loginFlagWordLoad': verify(0xA00117FA, 'd843'),
        'loginBit26Constant': verify(0xA00117FC, 'b7060004'),
        'loginFlagWordStore': verify(0xA0011804, 'd8c3'),
        'loginUuidOutputAddress': verify(0xA001172E, '93054426'),
        'loginNameBufferAddress': verify(0xA0011838, '13054428'),
        'serialRegistersFormatterCall': verify(0xA001264A, 'ef30c329'),
        'httpRegistersFormatterCall': verify(0xA0012A08, 'ef20f36d'),
        'httpFrameAllocation': verify(0xA00126FE, '130101c8'),
        'httpBufferClearLength': verify(0xA0012750, '1306c01f')
    }
    # Independently decode the JAL targets rather than rely on text disassembly.
    targets = []
    for address in (0xA001264A, 0xA0012A08):
        word = struct.unpack_from('<I', blob, address-0xA0000000+0x1200)[0]
        immediate = ((word>>31)<<20)|(((word>>12)&255)<<12)|(((word>>20)&1)<<11)|(((word>>21)&1023)<<1)
        if immediate & (1<<20):
            immediate -= 1<<21
        targets.append((address+immediate)&0xFFFFFFFF)
    assert targets == [0xA00458E6, 0xA00458E6]
    assert blob.startswith(b'Lubrificating: %u\r\n\x00', 0x114A64)
    assert blob.startswith(b'User logged %u %u\r\n\x00', 0x114D64)
    report = {'sourceSha256': EXPECTED, 'hardwareAccessed': False,
              'firmwareModified': False, 'telemetryFeatureImplemented': False,
              'sites': sites, 'sharedFormatterTarget': hex(targets[0]),
              'candidateFields': {
                  'applicationOffset0x204Bit0': 'Application armed state, set at A001A0E2; NOT actual sensor flow alone.',
                  'applicationOffset0x204Bit26': 'Set on login at A0011804; cleared at A0019BFC and A001C44A.',
                  'applicationOffset0x264': 'Public name output (32-byte buffer) of DB read-user at A0022478, supplied to UI as name. Not UUID.',
                  'applicationOffset0x284': 'Unrelated 128-byte buffer; not exposed by the experimental telemetry patch.',
                  'applicationOffset0x358': 'Float sensor sample; firmware compares >= 1.0 at A0019C98-A0019CA4.'},
              'blockingUnknowns': [
                  'Atomic capture across RFID user switch, application start and logout.',
                  'Exact user UUID/record layout and name ownership/length.',
                  'Authoritative sensor-based definition of actual application in progress.',
                  'Reliable boot identity, heartbeat sequence and monotonic uptime acquisition.',
                  'Caller buffer capacities and complete ABI on both serial and HTTP paths.',
                  'Code/constant allocation and boot/partition acceptance for an expanded image.',
                  'Physical validation and recovery method before installing a new binary feature.'],
              'conclusion': 'Two route instruction edits are not sufficient for telemetry. Do not label the previous OTA as implementing this feature.'}
    output.parent.mkdir(parents=True, exist_ok=True)
    output.write_text(json.dumps(report, indent=2), encoding='utf-8')
    print(json.dumps({'instructionSitesVerified': len(sites), 'sharedFormatterTarget': report['sharedFormatterTarget'],
                      'telemetryFeatureImplemented': False, 'hardwareAccessed': False, 'output': str(output)}))


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('firmware', type=Path)
    parser.add_argument('--output', type=Path, default=Path('output/firmware-audit/telemetry-v134/verified-sites.json'))
    args = parser.parse_args()
    inspect(args.firmware, args.output)
