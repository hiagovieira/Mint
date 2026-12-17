"""Historical V1.35 repackaging: wrong transport hook, do not install.

Use gerar_ota_telemetria_v136.py for the corrected HTTP hook candidate.

No compilation, upload, hardware write or device reboot. Boot/board policy and
all instructions are preserved. This is not a manufacturer-issued release.
"""
import argparse
import hashlib
import json
from pathlib import Path

from finalizar_ota_rota_v134 import validate

EXPECTED_SOURCE = 'db5df219c87d8294427a19e78760a6ffbdd570e41f7612d3b94a9435a899ed04'
VERSION_OFFSET = 0x340
OLD_VERSION = b'V.1.34\0'
NEW_VERSION = b'V.1.35\0'


def build(source, output):
    source, output = Path(source), Path(output)
    if source.resolve() == output.resolve():
        raise ValueError('Input cannot be overwritten')
    original = source.read_bytes()
    if hashlib.sha256(original).hexdigest() != EXPECTED_SOURCE:
        raise ValueError('Only the exact audited telemetry candidate is supported')
    validate(original)
    if original[VERSION_OFFSET:VERSION_OFFSET + len(OLD_VERSION)] != OLD_VERSION:
        raise ValueError('Unexpected version metadata')
    if original.count(OLD_VERSION) != 1:
        raise ValueError('Version is ambiguous; audit runtime strings before packaging')
    targets = [output, output.with_suffix('.manifest.json'), output.with_suffix('.sha256')]
    for path in targets:
        if path.exists():
            raise FileExistsError(str(path))
    candidate = bytearray(original)
    candidate[VERSION_OFFSET:VERSION_OFFSET + len(NEW_VERSION)] = NEW_VERSION
    candidate[0x40:0x60] = hashlib.sha256(candidate[0x200:]).digest()
    integrity = validate(candidate)
    changes = [i for i, (before, after) in enumerate(zip(original, candidate)) if before != after]
    allowed = set(range(0x40, 0x60)) | set(range(VERSION_OFFSET, VERSION_OFFSET + len(NEW_VERSION)))
    if len(candidate) != len(original) or not set(changes) <= allowed:
        raise ValueError('Unexpected payload change')
    if candidate[0x1200:] != original[0x1200:]:
        raise ValueError('Code changed during versioning')
    if OLD_VERSION in candidate or candidate.count(NEW_VERSION) != 1:
        raise ValueError('Incorrect output version')
    output.parent.mkdir(parents=True, exist_ok=True)
    with output.open('xb') as file:
        file.write(candidate)
    manifest = {
        'status': 'EXPERIMENTAL_NOT_HARDWARE_VALIDATED',
        'file': str(output), 'version': 'V.1.35', 'application': '08388001_FW',
        'derivedFromVersion': 'V.1.34', 'sourceSha256': EXPECTED_SOURCE,
        'integrity': integrity, 'changedOffsets': [hex(i) for i in changes],
        'scope': 'Version metadata plus outer payload SHA256; telemetry and route fixes preserved.',
        'codeUnchangedFromAuditedTelemetryCandidate': True,
        'bootAndBoardConfigurationPreserved': True,
        'originalCompilationDatePreserved': True,
        'sourcePreserved': hashlib.sha256(source.read_bytes()).hexdigest() == EXPECTED_SOURCE,
        'hardwareAccessed': False, 'installed': False,
        'transport': 'Telemetry over HTTP getdatas.api?registers only; USB unchanged.',
        'pending': ['Physical boot and version display/RPC verification.',
                    'Partition capacity, recovery method and task stack margin.',
                    'Physical sensor, operator login/logout and route display validation.'],
    }
    with targets[1].open('x', encoding='utf-8') as file:
        json.dump(manifest, file, indent=2)
    with targets[2].open('x', encoding='ascii') as file:
        file.write(integrity['sha256'] + '  ' + output.name + '\n')
    return manifest


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('source', type=Path)
    parser.add_argument('output', type=Path)
    args = parser.parse_args()
    print(json.dumps(build(args.source, args.output), indent=2))
