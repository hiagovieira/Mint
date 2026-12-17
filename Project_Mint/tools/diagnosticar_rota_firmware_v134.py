"""Read-only evidence and reconstruction test. Does not patch or flash firmware."""
import argparse
import hashlib
import json
import struct
from pathlib import Path


def decode_addi(blob, offset):
    instruction = struct.unpack_from('<I', blob, offset)[0]
    if instruction & 0x7f != 0x13 or (instruction >> 12) & 7:
        raise ValueError(f'Expected ADDI at file offset {offset:#x}')
    immediate = instruction >> 20
    if immediate & 0x800:
        immediate -= 0x1000
    return {'rd': (instruction >> 7) & 31, 'rs1': (instruction >> 15) & 31,
            'immediate': immediate}


def reconstruct(point_id, points, components, machines, corrected):
    """Model only fInsertRoute's three UUID lookup/copy stages, not the device."""
    invalid = 'FFFFFFFF-FFFF-FFFF-FFFF-FFFFFFFFFFFF'
    route = [point_id, invalid, invalid, invalid]
    point = points.get(route[0])
    if point is None:
        raise ValueError('Point absent')
    route[1] = point
    # V1.34 instructions use the start of the route for both lookups.
    component = components.get(route[1] if corrected else route[0])
    if component is not None:
        route[2] = component
    machine = machines.get(route[2] if corrected else route[0])
    if machine is not None:
        route[3] = machine
    return route


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('firmware', type=Path)
    parser.add_argument('--output', type=Path,
                        default=Path('output/communication-validation/route-v134-evidence.json'))
    args = parser.parse_args()
    blob = args.firmware.read_bytes()
    if blob[0x340:0x346] != b'V.1.34':
        raise ValueError('Not the expected V.1.34 image header')
    patches = []
    for address, desired, field in [(0xA0023A6C, -0xC0, 'component UUID, route +16'),
                                    (0xA0023AD0, -0xB0, 'machine UUID, route +32')]:
        offset = address - 0xA0000000 + 0x1200
        decoded = decode_addi(blob, offset)
        if decoded != {'rd': 20, 'rs1': 20, 'immediate': -0xD0}:
            raise ValueError(f'Image differs at {address:#x}: {decoded}')
        patches.append({'imageAddress': hex(address), 'fileOffset': hex(offset),
                        'actualInstruction': 'addi s4,s4,-0xD0',
                        'expectedImmediate': desired, 'expectedLookupField': field})

    plant = '10000000-0000-4000-8000-000000000001'
    machine = '20000000-0000-4000-8000-000000000001'
    points = {f'50000000-0000-4000-8000-{i:012X}':
              f'30000000-0000-4000-8000-{i:012X}' for i in (5, 6)}
    components = {component: machine for component in points.values()}
    machines = {machine: plant}
    bad = [reconstruct(p, points, components, machines, False) for p in points]
    good = [reconstruct(p, points, components, machines, True) for p in points]
    checks = {
        'original_keeps_point_and_component': all(r[0] in points and r[1] in components for r in bad),
        'original_fails_machine_and_plant_links': all(r[2] not in machines and r[3] != plant for r in bad),
        'corrected_resolves_all_distinct_uuid_links': all(r[2] == machine and r[3] == plant for r in good),
        'corrected_preserves_distinct_points_and_components': good[0][:2] != good[1][:2],
        'original_and_corrected_have_same_route_count': len(bad) == len(good) == 2,
    }
    if not all(checks.values()):
        raise AssertionError(checks)
    report = {'readOnly': True, 'firmwareModified': False, 'hardwareAccessed': False,
              'firmware': str(args.firmware), 'version': 'V.1.34',
              'sha256': hashlib.sha256(blob).hexdigest(), 'proposedSourceCorrections': patches,
              'checks': checks, 'originalModel': bad, 'correctedModel': good,
              'limitations': 'Static instruction verification and UUID lookup model, not full firmware emulation or a tested OTA update.'}
    args.output.parent.mkdir(parents=True, exist_ok=True)
    args.output.write_text(json.dumps(report, indent=2), encoding='utf-8')
    print(json.dumps({'checksPassed': len(checks), 'evidence': str(args.output),
                      'sha256': report['sha256'], 'firmwareModified': False}))


if __name__ == '__main__':
    main()
