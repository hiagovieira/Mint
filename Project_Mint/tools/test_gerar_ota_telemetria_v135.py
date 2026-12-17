"""Offline version packaging regression tests; no equipment access."""
import hashlib
import tempfile
import unittest
from pathlib import Path
from gerar_ota_telemetria_v135 import build, EXPECTED_SOURCE
from finalizar_ota_rota_v134 import validate


class VersionTests(unittest.TestCase):
    source = Path('output/firmware-audit/telemetry-v134/08388001_FW_V1_34_ROTA_TELEMETRIA_EXPERIMENTAL.ota')

    def test_version_integrity_preservation_and_no_overwrite(self):
        original = self.source.read_bytes()
        with tempfile.TemporaryDirectory() as directory:
            output = Path(directory) / 'v135.ota'
            manifest = build(self.source, output)
            data = output.read_bytes()
            self.assertEqual(data[0x340:0x347], b'V.1.35\0')
            self.assertNotIn(b'V.1.34\0', data)
            self.assertEqual(data[0x1200:], original[0x1200:])
            self.assertEqual(len(data), len(original))
            self.assertEqual(validate(data)['sha256'], manifest['integrity']['sha256'])
            self.assertEqual(hashlib.sha256(self.source.read_bytes()).hexdigest(), EXPECTED_SOURCE)
            self.assertFalse(manifest['installed'])
            with self.assertRaises(FileExistsError):
                build(self.source, output)
            with self.assertRaises(ValueError):
                build(self.source, self.source)

    def test_tampered_input_rejected_without_output(self):
        with tempfile.TemporaryDirectory() as directory:
            bad, output = Path(directory) / 'bad.ota', Path(directory) / 'out.ota'
            data = bytearray(self.source.read_bytes()); data[-1] ^= 1
            bad.write_bytes(data)
            with self.assertRaises(ValueError):
                build(bad, output)
            self.assertFalse(output.exists())


if __name__ == '__main__':
    unittest.main()
