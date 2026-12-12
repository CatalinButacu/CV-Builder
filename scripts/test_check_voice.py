import tempfile
import unittest
from pathlib import Path

from check_voice import (
    REPO_ROOT,
    MissingFileError,
    UnsupportedFileError,
    check_file,
    collect_default_paths,
    find_in_text,
    main,
)

SAMPLE = Path("sample.tex")


class FindInTextTest(unittest.TestCase):
    def test_clean_text_has_no_findings(self) -> None:
        text = "Software engineer with 4 years of professional C++ and Qt experience."

        self.assertEqual(find_in_text(text, SAMPLE), [])

    def test_buzzword_is_found_with_line_number(self) -> None:
        findings = find_in_text("first line\nA passionate engineer.", SAMPLE)

        self.assertEqual(len(findings), 1)
        self.assertEqual(findings[0].line_number, 2)
        self.assertEqual(findings[0].match.lower(), "passionate")

    def test_slogan_is_found(self) -> None:
        findings = find_in_text("I take AI models to production.", SAMPLE)

        self.assertEqual(len(findings), 1)

    def test_title_slogan_is_found(self) -> None:
        findings = find_in_text(
            "C++ Software Engineer | AI Models to Production", SAMPLE
        )

        self.assertEqual(len(findings), 1)

    def test_production_as_plain_noun_is_allowed(self) -> None:
        text = "Integrated them into production views."

        self.assertEqual(find_in_text(text, SAMPLE), [])

    def test_hyphen_and_space_variants_are_found(self) -> None:
        findings = find_in_text("end to end and end-to-end", SAMPLE)

        self.assertEqual(len(findings), 1)


class CheckFileTest(unittest.TestCase):
    def test_unsupported_suffix_raises(self) -> None:
        with self.assertRaises(UnsupportedFileError):
            check_file(Path("notes.md"))

    def test_missing_file_raises(self) -> None:
        with self.assertRaises(MissingFileError):
            check_file(Path("does-not-exist.tex"))

    def test_file_with_buzzword_is_reported(self) -> None:
        with tempfile.TemporaryDirectory() as folder:
            path = Path(folder) / "page.razor"
            path.write_text("<p>We leverage AI.</p>", encoding="utf-8")

            self.assertEqual(main([str(path)]), 1)


class RepoTest(unittest.TestCase):
    def test_default_paths_include_the_cv(self) -> None:
        self.assertIn(REPO_ROOT / "resume.tex", collect_default_paths(REPO_ROOT))

    def test_repo_text_passes(self) -> None:
        self.assertEqual(main([]), 0)


if __name__ == "__main__":
    unittest.main()
