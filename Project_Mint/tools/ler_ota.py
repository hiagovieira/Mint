"""Read/extract a BL60X RAW OTA offline; never modifies input or accesses hardware."""
import argparse
import hashlib
import importlib
import json
import re
import struct
import sys
import zlib
from pathlib import Path


def cstring(data, offset, size):
    return data[offset:offset + size].split(b'\0', 1)[0].decode('ascii', errors='replace')


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('firmware', type=Path)
    parser.add_argument('--output', type=Path)
    parser.add_argument('--disassemble', action='store_true')
    parser.add_argument('--capstone-dir', type=Path)
    args = parser.parse_args()
    original = args.firmware.resolve(strict=True)
    blob = original.read_bytes()
    digest = hashlib.sha256(blob).hexdigest()
    if len(blob) < 0x1200 or not blob.startswith(b'BL60X_OTA_Ver1.0'):
        raise ValueError('Not a supported BL60X OTA container')
    if blob[0x10:0x14] != b'RAW ' or blob[0x200:0x204] != b'BFNP':
        raise ValueError('Only RAW OTA with BFNP image header is supported')
    output = args.output or Path('output/firmware-audit') / digest[:16]
    output.mkdir(parents=True, exist_ok=True)
    u32 = lambda offset: struct.unpack_from('<I', blob, offset)[0]
    crcs = []
    for name, start, end, stored in [('boot-header', 0x200, 0x2FC, 0x2FC),
                                      ('flash-config', 0x20C, 0x260, 0x260),
                                      ('clock-config', 0x268, 0x274, 0x274)]:
        actual = zlib.crc32(blob[start:end])
        crcs.append({'name': name, 'range': [hex(start), hex(end)],
                     'computed': f'{actual:08x}', 'stored': f'{u32(stored):08x}',
                     'matches': actual == u32(stored)})
    payload = blob[0x200:]
    report = {'input': str(original), 'fileBytes': len(blob), 'sha256': digest,
              'container': 'BL60X_OTA_Ver1.0', 'encoding': 'RAW',
              'containerDeclaredPayloadBytes': u32(0x14),
              'containerPayloadBytes': len(payload),
              'containerSizeMatches': u32(0x14) == len(payload),
              'containerStoredPayloadSha256': blob[0x40:0x60].hex(),
              'containerComputedPayloadSha256': hashlib.sha256(payload).hexdigest(),
              'payloadHashMatches': blob[0x40:0x60] == hashlib.sha256(payload).digest(),
              'application': cstring(blob, 0x320, 32),
              'version': cstring(blob, 0x340, 32),
              'compiledTimeLiteral': cstring(blob, 0x360, 16),
              'compiledDateLiteral': cstring(blob, 0x370, 16),
              'imageDeclaredBytes': u32(0x284), 'imageBytesFrom0x1200': len(blob) - 0x1200,
              'imageSizeMatches': u32(0x284) == len(blob) - 0x1200,
              'crc32Checks': crcs, 'hardwareAccessed': False, 'firmwareModified': False,
              'notes': ['Hash/CRC matches check consistency, not manufacturer authenticity.',
                        'String endpoints indicate compiled interfaces, not live availability.',
                        'Linear disassembly includes data and is not recovered C source.']}
    strings = [(m.start(), m.group().decode('ascii'))
               for m in re.finditer(rb'[\x20-\x7e]{4,}', blob)]
    (output / 'strings.txt').write_text('\n'.join(f'{offset:08X} {s}' for offset, s in strings), encoding='utf-8')
    endpoints = [{'fileOffset': hex(offset), 'path': value} for offset, value in strings
                 if re.fullmatch(r'/[A-Za-z0-9_]+\.api', value)]
    report['httpEndpointStrings'] = endpoints
    report['httpEndpointCount'] = len(endpoints)
    report['functionNameStrings'] = [{'fileOffset': hex(offset), 'name': value}
                                     for offset, value in strings
                                     if re.fullmatch(r'f[A-Z][A-Za-z0-9_]+', value)]
    (output / 'container-header-original.bin').write_bytes(blob[:0x200])
    (output / 'payload-original-analysis-only.bin').write_bytes(payload)
    (output / 'api-endpoints.json').write_text(json.dumps(endpoints, indent=2), encoding='utf-8')
    if args.disassemble:
        if args.capstone_dir:
            sys.path.insert(0, str(args.capstone_dir.resolve(strict=True)))
        capstone = importlib.import_module('capstone')
        decoder = capstone.Cs(capstone.CS_ARCH_RISCV,
                              capstone.CS_MODE_RISCV32 | capstone.CS_MODE_RISCVC)
        decoder.skipdata = True
        def skip(code, size, offset, _):
            value = code[offset]
            if not isinstance(value, int):
                value = ord(value)
            return 4 if offset + 3 < size and value & 3 == 3 else 2
        decoder.skipdata_callback = skip
        count = 0
        with (output / 'linear-riscv32-disassembly.txt').open('w', encoding='utf-8') as handle:
            handle.write('# Linear view of image starting at file 0x1200 / address 0xA0000000.\n'
                         '# Includes embedded data; unknown 32-bit custom instructions are preserved as bytes.\n')
            for ins in decoder.disasm(blob[0x1200:], 0xA0000000):
                handle.write(f'{ins.address:08X} {ins.bytes.hex():12} {ins.mnemonic:12} {ins.op_str}\n')
                count += 1
        report['linearDisassemblyRecords'] = count
    report['inputUnchangedAfterAnalysis'] = hashlib.sha256(original.read_bytes()).hexdigest() == digest
    report['integrityChecksPassed'] = (report['containerSizeMatches'] and report['imageSizeMatches']
                                       and report['payloadHashMatches'] and all(c['matches'] for c in crcs))
    (output / 'report.json').write_text(json.dumps(report, indent=2), encoding='utf-8')
    print(json.dumps({key: report[key] for key in ['version', 'application', 'fileBytes',
                     'sha256', 'integrityChecksPassed', 'httpEndpointCount', 'inputUnchangedAfterAnalysis']}))
    print(str(output.resolve()))
    if not report['integrityChecksPassed'] or not report['inputUnchangedAfterAnalysis']:
        raise SystemExit(1)


if __name__ == '__main__':
    main()
