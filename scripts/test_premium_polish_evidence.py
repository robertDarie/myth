"""Offline contracts for march-capture proof; these never fabricate native evidence."""
import copy
import unittest

from check_premium_polish_evidence import validate_native_march


class NativeMarchProof(unittest.TestCase):
    def setUp(self):
        self.valid = {
            "formation": True, "afterDelivery": True, "activeMarches": 0,
            "wood": 108, "beforeWood": 100,
            "cargoAtRecall": 5, "deliveredAmount": 6,
            "armyId": "synthetic-march", "reportID": "new-delivery",
            "baselineReportIDs": ["old-report"],
            "selectedTroops": 900, "reservesBefore": 1000, "reservesAfter": 1000,
        }

    def rejected(self, changes):
        proof = copy.deepcopy(self.valid)
        proof.update(changes)
        with self.assertRaises(ValueError):
            validate_native_march(proof)

    def test_strict_valid_capture(self):
        validate_native_march(self.valid)
        proof = copy.deepcopy(self.valid)
        proof["baselineReportIDs"] = []
        proof["deliveredAmount"] = proof["cargoAtRecall"]
        proof["reservesBefore"] = proof["reservesAfter"] = proof["selectedTroops"]
        validate_native_march(proof)

    def test_old_five_field_passive_wood_success_is_rejected(self):
        with self.assertRaisesRegex(ValueError, "cargoAtRecall"):
            validate_native_march({"formation": True, "afterDelivery": True,
                                   "activeMarches": 0, "wood": 102, "beforeWood": 100})

    def test_zero_or_invalid_cargo(self):
        for value in (0, -1, True, 5.0, "5", None):
            with self.subTest(value=value):
                self.rejected({"cargoAtRecall": value})

    def test_short_or_invalid_delivery(self):
        for value in (0, 4, True, 6.0, "6", None):
            with self.subTest(value=value):
                self.rejected({"deliveredAmount": value})

    def test_reused_report_or_invalid_identity(self):
        self.rejected({"reportID": "old-report"})
        for key in ("armyId", "reportID"):
            for value in ("", " ", " padded ", 1, None):
                with self.subTest(key=key, value=value):
                    self.rejected({key: value})

    def test_malformed_baseline_reports(self):
        for value in (None, "old-report", [""], [" old "], [1],
                      ["old-report", "old-report"]):
            with self.subTest(value=value):
                self.rejected({"baselineReportIDs": value})

    def test_troops_must_return_exactly(self):
        for key, values in (("selectedTroops", (0, -1, True, 900.0, "900", None)),
                            ("reservesBefore", (899, True, 1000.0, "1000", None)),
                            ("reservesAfter", (999, 1001, True, 1000.0, "1000", None))):
            for value in values:
                with self.subTest(key=key, value=value):
                    self.rejected({key: value})

    def test_active_march_or_noncanonical_success_flags(self):
        for value in (1, -1, False, 0.0, "0", None):
            with self.subTest(value=value):
                self.rejected({"activeMarches": value})
        for key in ("formation", "afterDelivery"):
            for value in (False, 1, "true", None):
                with self.subTest(key=key, value=value):
                    self.rejected({key: value})

    def test_missing_fields_or_nonobject_proof(self):
        for key in ("formation", "afterDelivery", "activeMarches", "cargoAtRecall",
                    "deliveredAmount", "armyId", "reportID", "baselineReportIDs",
                    "selectedTroops", "reservesBefore", "reservesAfter"):
            proof = copy.deepcopy(self.valid)
            del proof[key]
            with self.subTest(key=key), self.assertRaises(ValueError):
                validate_native_march(proof)
        for proof in (None, [], "legacy PASS", 1):
            with self.subTest(proof=proof), self.assertRaises(ValueError):
                validate_native_march(proof)


if __name__ == "__main__":
    unittest.main()
