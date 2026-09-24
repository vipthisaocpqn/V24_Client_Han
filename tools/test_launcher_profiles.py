# -*- coding: utf-8 -*-
import hashlib
import os
import sys
import unittest
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
import ygame_launcher as launcher


class LauncherProfileTests(unittest.TestCase):
    def test_default_profile_is_v24(self):
        self.assertEqual(launcher.resolve_client_profile()["name"], "v24")
        self.assertTrue(launcher.resolve_client_profile()["stage_s_cfg"])

    def test_v25_profile_paths_and_hash(self):
        p = launcher.resolve_client_profile("v25")
        self.assertEqual(p["root"], r"D:\HKV25\HKF_V25_2")
        self.assertTrue(p["client_exe"].endswith(r"Client\YGOnline.exe"))
        self.assertFalse(p["stage_s_cfg"])
        self.assertEqual(len(p["sha256"]), 64)

    def test_environment_profile(self):
        old = os.environ.get("V24_CLIENT_PROFILE")
        try:
            os.environ["V24_CLIENT_PROFILE"] = "v25"
            self.assertEqual(launcher.resolve_client_profile()["name"], "v25")
        finally:
            if old is None:
                os.environ.pop("V24_CLIENT_PROFILE", None)
            else:
                os.environ["V24_CLIENT_PROFILE"] = old

    def test_invalid_profile(self):
        with self.assertRaises(ValueError):
            launcher.resolve_client_profile("v26")

    def test_v25_executable_hash_matches_baseline(self):
        p = launcher.resolve_client_profile("v25")
        actual = hashlib.sha256(Path(p["client_exe"]).read_bytes()).hexdigest()
        accepted = p.get("accepted_sha256", (p["sha256"],))
        self.assertIn(p["sha256"], accepted)
        self.assertIn(actual, accepted)


if __name__ == "__main__":
    unittest.main()
