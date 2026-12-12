import re
import sys
from dataclasses import dataclass
from pathlib import Path


@dataclass(frozen=True, slots=True)
class Rule:
    pattern: re.Pattern[str]
    reason: str


@dataclass(frozen=True, slots=True)
class Finding:
    path: Path
    line_number: int
    match: str
    reason: str


class MissingFileError(FileNotFoundError):
    pass


class UnsupportedFileError(ValueError):
    pass


SUPPORTED_SUFFIXES = frozenset({".tex", ".cs", ".razor"})
REPO_ROOT = Path(__file__).resolve().parent.parent
DEFAULT_GLOBS = (
    "resume.tex",
    "site/Data/*.cs",
    "site/Components/*.razor",
    "site/Pages/*.razor",
)


def build_rule(phrase: str, reason: str) -> Rule:
    return Rule(re.compile(rf"\b{phrase}\b", re.IGNORECASE), reason)


RULES = (
    build_rule(r"passionate", "Show it through the work."),
    build_rule(r"innovative", "Show it through the work."),
    build_rule(r"results[- ]driven", "Show it through the work."),
    build_rule(r"detail[- ]oriented", "Show it through the work."),
    build_rule(r"self[- ]starter", "Show it through the work."),
    build_rule(r"cutting[- ]edge", "Name the technique."),
    build_rule(r"state[- ]of[- ]the[- ]art", "Name the benchmark result."),
    build_rule(r"world[- ]class", "Name the result."),
    build_rule(r"best[- ]in[- ]class", "Name the result."),
    build_rule(r"end[- ]to[- ]end", "List the stages you built."),
    build_rule(r"leverag\w*", "Write 'use'."),
    build_rule(r"production[- ]grade", "Name the test, the load or the users."),
    build_rule(r"seamless\w*", "Delete it."),
    build_rule(r"synerg\w*", "Delete it."),
    build_rule(r"game[- ]chang\w*", "Delete it."),
    build_rule(r"thought leader\w*", "Delete it."),
    build_rule(r"spearhead\w*", "Write 'led' or 'started'."),
    build_rule(
        r"((take|taking|bring|bringing)(\s+\S+){1,3}|models?)\s+to\s+production",
        "Slogan. Say what you built and where it runs.",
    ),
)


def find_in_text(text: str, path: Path) -> list[Finding]:
    findings = []

    for line_number, line in enumerate(text.splitlines(), start=1):
        for rule in RULES:
            hit = rule.pattern.search(line)

            if hit is None:
                continue

            findings.append(Finding(path, line_number, hit.group(0), rule.reason))

    return findings


def check_file(path: Path) -> list[Finding]:
    if path.suffix not in SUPPORTED_SUFFIXES:
        raise UnsupportedFileError(
            f"{path}: suffix {path.suffix!r} not in {sorted(SUPPORTED_SUFFIXES)}"
        )

    if not path.is_file():
        raise MissingFileError(f"{path}: file not found")

    return find_in_text(path.read_text(encoding="utf-8"), path)


def collect_default_paths(root: Path) -> list[Path]:
    return [path for pattern in DEFAULT_GLOBS for path in sorted(root.glob(pattern))]


def main(arguments: list[str]) -> int:
    paths = [Path(argument) for argument in arguments]

    if not paths:
        paths = collect_default_paths(REPO_ROOT)

    findings = [finding for path in paths for finding in check_file(path)]

    for finding in findings:
        print(
            f"{finding.path}:{finding.line_number}: '{finding.match}' - {finding.reason}"
        )

    if findings:
        print(f"\ncheck_voice: {len(findings)} problem(s). See STYLE.md.")
        return 1

    return 0


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))
