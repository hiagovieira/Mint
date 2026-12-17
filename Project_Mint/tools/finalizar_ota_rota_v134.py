"""Build an experimental RAW OTA offline from the exact audited original.

No upload, serial/network access, eFuse operation, or device reboot is provided.
Preserves the original boot flags, board settings, metadata and image size.
"""
import argparse
import hashlib
import json
import struct
import zlib
from pathlib import Path

from diagnosticar_rota_firmware_v134 import decode_addi
from preparar_correcao_rota_v134 import EXPECTED, FIXES


def validate(blob):
    def require(condition, message):
        if not condition:
            raise ValueError(message)
    require(blob[:16] == b'BL60X_OTA_Ver1.0', 'OTA magic mismatch')
    require(blob[16:20] == b'RAW ', 'Only original RAW format supported')
    require(blob[0x200:0x204] == b'BFNP', 'Boot magic mismatch')
    u32 = lambda offset: struct.unpack_from('<I', blob, offset)[0]
    require(u32(0x14) == len(blob)-0x200, 'Wrong OTA payload size')
    require(u32(0x284) == len(blob)-0x1200, 'Wrong image size')
    require(blob[0x40:0x60] == hashlib.sha256(blob[0x200:]).digest(), 'Invalid OTA SHA256')
    for start, end, stored in [(0x200, 0x2FC, 0x2FC), (0x20C, 0x260, 0x260), (0x268, 0x274, 0x274)]:
        require(zlib.crc32(blob[start:end]) == u32(stored), f'CRC failure at {stored:#x}')
    # The original is unsigned/unencrypted, with its existing hash-ignore flag
    # and DEADBEEF sentinel. Do not change these or silently accept other images.
    require(u32(0x278) == 0x72CF0100, 'Unexpected boot/security configuration')
    require(blob[0x288:0x2A8] == struct.pack('<I', 0xDEADBEEF)+bytes(28), 'Unexpected original boot hash')
    return {'payloadSha256': blob[0x40:0x60].hex(), 'crcChecksPassed': 3,
            'bootFlags': hex(u32(0x278)), 'bootHashPolicy': 'original flag and sentinel preserved',
            'fileBytes': len(blob), 'sha256': hashlib.sha256(blob).hexdigest()}


def build(source, output):
    if source.resolve() == output.resolve():
        raise ValueError('Original cannot be overwritten')
    original = source.read_bytes()
    if hashlib.sha256(original).hexdigest() != EXPECTED:
        raise ValueError('Only the exact audited original is supported')
    validate(original)
    candidate = bytearray(original)
    for offset, immediate, _ in FIXES:
        if decode_addi(original, offset) != {'rd': 20, 'rs1': 20, 'immediate': -0xD0}:
            raise ValueError('Unexpected original instruction')
        word = struct.unpack_from('<I', original, offset)[0]
        struct.pack_into('<I', candidate, offset, (word & 0xFFFFF) | ((immediate & 0xFFF) << 20))
        assert decode_addi(candidate, offset) == {'rd': 20, 'rs1': 20, 'immediate': immediate}
    candidate[0x40:0x60] = hashlib.sha256(candidate[0x200:]).digest()
    checks = validate(candidate)
    allowed = set(range(0x40, 0x60)) | {o+i for o, _, _ in FIXES for i in range(4)}
    differences = [i for i, (a, b) in enumerate(zip(original, candidate)) if a != b]
    assert len(candidate) == len(original) and set(differences) <= allowed
    assert candidate[0x200:0x1200] == original[0x200:0x1200]
    output.parent.mkdir(parents=True, exist_ok=True)
    with output.open('xb') as file:
        file.write(candidate)
    assert output.read_bytes() == candidate
    assert hashlib.sha256(source.read_bytes()).hexdigest() == EXPECTED
    manifest = {'status': 'EXPERIMENTAL_NOT_HARDWARE_VALIDATED', 'file': str(output),
                'originalSha256': EXPECTED, 'integrity': checks,
                'changedOffsets': [hex(i) for i in differences],
                'originalPreserved': True, 'bootAndBoardConfigurationPreserved': True,
                'versionMetadataPreserved': True, 'hardwareAccessed': False,
                'physicalInstallationAuthorized': False,
                'scope': 'Two route parent lookup instructions only; cleanup defects are NOT changed.',
                'pending': ['Verify original installed binary and recovery method.',
                            'Explicit authorization for physical firmware installation.',
                            'Device boot, route display and persistence tests.'],
                'formatReferences': [
                    'https://github.com/bouffalolab/bouffalo_sdk/blob/a1ff6ad1b90734e84bb6f9b2bf835bcf29e1acc5/components/fota/ota/ota.h',
                    'https://github.com/bouffalolab/bouffalo_sdk/blob/a1ff6ad1b90734e84bb6f9b2bf835bcf29e1acc5/examples/boot2_isp/port/bl616/bflb_port_boot2.h',
                    'https://github.com/bouffalolab/bouffalo_sdk/blob/a1ff6ad1b90734e84bb6f9b2bf835bcf29e1acc5/examples/boot2_isp/port/bl616/bflb_port_boot2.c']}
    output.with_suffix('.manifest.json').write_text(json.dumps(manifest, indent=2), encoding='utf-8')
    output.with_suffix('.sha256').write_text(checks['sha256']+'  '+output.name+'\n', encoding='ascii')
    return manifest


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('firmware', type=Path)
    parser.add_argument('output', type=Path)
    args = parser.parse_args()
    print(json.dumps(build(args.firmware, args.output), indent=2))
