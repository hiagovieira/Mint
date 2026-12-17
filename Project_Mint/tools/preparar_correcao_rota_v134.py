"""Prepare an OFFLINE experimental patch; never opens a port or uploads firmware.

The output deliberately is not an .ota file: packaging/boot compatibility and the
physical screen still require validation. The original is never overwritten.
"""
import argparse
import hashlib
import json
import struct
from pathlib import Path

from diagnosticar_rota_firmware_v134 import decode_addi, reconstruct

EXPECTED = '32f528f7f7675da5475c06405a4cc743c0ad2dd0466bdfb23bd6d86a52315333'
FIXES = [(0x24C6C, -0xC0, 'component'), (0x24CD0, -0xB0, 'machine')]


def prepare(source, destination):
    original = source.read_bytes()
    if hashlib.sha256(original).hexdigest() != EXPECTED:
        raise ValueError('Input must be the exact previously audited V1.34 image')
    if source.resolve() == destination.resolve():
        raise ValueError('Original must not be overwritten')
    if destination.suffix.lower() == '.ota':
        raise ValueError('Experimental output must not be named as an installable OTA')
    patched = bytearray(original)
    changes = []
    for offset, immediate, field in FIXES:
        assert decode_addi(original, offset) == {'rd': 20, 'rs1': 20, 'immediate': -0xD0}
        word = struct.unpack_from('<I', original, offset)[0]
        struct.pack_into('<I', patched, offset, (word & 0xFFFFF) | ((immediate & 0xFFF) << 20))
        assert decode_addi(patched, offset) == {'rd': 20, 'rs1': 20, 'immediate': immediate}
        # The register before each ADDI is the record base + 0xD0.
        for base in (0x1000, 0x62000000, 0xA0000000):
            assert base + 0xD0 + decode_addi(patched, offset)['immediate'] == base + (16 if field == 'component' else 32)
        changes.append({'offset': hex(offset), 'before': original[offset:offset+4].hex(),
                        'after': bytes(patched[offset:offset+4]).hex(), 'lookup': field})

    # Exercise distinct plants/machines/components: no shared-UUID workaround.
    points, components, machines = {}, {}, {}
    for plant in range(1, 5):
        for machine in range(1, 4):
            machine_id = f'machine-{plant}-{machine}'
            machines[machine_id] = f'plant-{plant}'
            for component in range(1, 4):
                component_id = f'component-{plant}-{machine}-{component}'
                components[component_id] = machine_id
                for point in range(1, 5):
                    points[f'point-{plant}-{machine}-{component}-{point}'] = component_id
    for point, component in points.items():
        machine = components[component]
        assert reconstruct(point, points, components, machines, True) == [point, component, machine, machines[machine]]
        assert reconstruct(point, points, components, machines, False)[2] not in machines
    differences = [i for i, (a, b) in enumerate(zip(original, patched)) if a != b]
    allowed = {offset+i for offset, _, _ in FIXES for i in range(4)}
    assert differences and set(differences) <= allowed and len(original) == len(patched)
    destination.parent.mkdir(parents=True, exist_ok=True)
    # Keep stale checksums intentionally: this is a code-patch specimen, NOT an
    # OTA update. Do not forge a successful package validation result.
    with destination.open('xb') as handle:
        handle.write(patched)
    report = {'originalSha256': EXPECTED, 'experimentalSha256': hashlib.sha256(patched).hexdigest(),
              'originalUnchanged': hashlib.sha256(source.read_bytes()).hexdigest() == EXPECTED,
              'changes': changes, 'differentByteOffsets': [hex(i) for i in differences],
              'topologyPointsTested': len(points), 'hardwareAccessed': False,
              'installable': False, 'checksumsUpdated': False,
              'limitations': ['Static ADDI execution and hierarchy model only, not full firmware emulation.',
                             'Boot integrity and OTA acceptance have not been validated.',
                             'No physical UI or power-cycle persistence test.'],
              'output': str(destination)}
    assert report['originalUnchanged']
    destination.with_suffix(destination.suffix+'.json').write_text(json.dumps(report, indent=2), encoding='utf-8')
    return report


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('firmware', type=Path)
    parser.add_argument('output', type=Path)
    args = parser.parse_args()
    print(json.dumps(prepare(args.firmware, args.output), indent=2))
