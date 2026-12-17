"""Offline packaging regression tests. No physical equipment is accessed."""
import hashlib
import struct
import tempfile
import unittest
from pathlib import Path

from finalizar_ota_rota_v134 import build, validate
from preparar_correcao_rota_v134 import EXPECTED


class PackagingTests(unittest.TestCase):
    source = Path('C:/Users/Theo/Downloads/08388001_FW_v_1_34.ota')

    def test_build_and_original_preservation(self):
        original = self.source.read_bytes()
        with tempfile.TemporaryDirectory(prefix='SLI-ota-offline-') as directory:
            target = Path(directory)/'experimental.ota'
            report = build(self.source, target)
            candidate = target.read_bytes()
            self.assertEqual(len(candidate), len(original))
            self.assertEqual(candidate[0x200:0x1200], original[0x200:0x1200])
            self.assertEqual(len(report['changedOffsets']), 34)
            self.assertTrue(report['originalPreserved'])
            self.assertFalse(report['physicalInstallationAuthorized'])
            self.assertEqual(validate(candidate)['sha256'], report['integrity']['sha256'])
            with self.assertRaises(FileExistsError):
                build(self.source, target)
        self.assertEqual(hashlib.sha256(self.source.read_bytes()).hexdigest(), EXPECTED)

    def test_invalid_input_and_output(self):
        with self.assertRaises(ValueError):
            build(self.source, self.source)
        with tempfile.TemporaryDirectory(prefix='SLI-ota-invalid-') as directory:
            source = Path(directory)/'wrong.ota'
            source.write_bytes(b'wrong firmware')
            with self.assertRaises(ValueError):
                build(source, Path(directory)/'output.ota')

    def test_integrity_rejects_corruption(self):
        original = self.source.read_bytes()
        for offset in (0, 16, 0x14, 0x40, 0x24C6F):
            damaged = bytearray(original)
            damaged[offset] ^= 1
            with self.assertRaises(ValueError, msg=f'Corruption at {offset:#x}'):
                validate(damaged)
        # Valid outer SHA does not hide an invalid boot/flash/clock CRC.
        for offset in (0x208, 0x210, 0x268):
            damaged = bytearray(original)
            damaged[offset] ^= 1
            damaged[0x40:0x60] = hashlib.sha256(damaged[0x200:]).digest()
            with self.assertRaises(ValueError):
                validate(damaged)


if __name__ == '__main__':
    unittest.main(verbosity=2)
