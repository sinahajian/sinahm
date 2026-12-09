"""Build the public CV PDFs (English, German, Persian) from the website's résumé page.

The website is the single source of truth: this script opens /<lang>/resume in headless
Chrome and saves it with the site's print layout (two A4 pages, no projects, no private
address or phone number). Edit the content in the database (or seed), never here.

Usage:
    python3 scripts/build-public-cv.py                              # from https://sinahm.de
    python3 scripts/build-public-cv.py --site http://127.0.0.1:4173 # from a local preview

Output: output/pdf/sina-manesh-cv-en.pdf, -de.pdf and -fa.pdf.
Needs Google Chrome or Chromium; set CHROME=/path/to/chrome if it is not found.
Uses only the Python standard library.
"""
import argparse
import json
import os
import re
import shutil
import subprocess
import sys
import tempfile
import urllib.request
from pathlib import Path
from urllib.parse import urlparse

ROOT = Path(__file__).resolve().parents[1]
DEFAULT_OUTPUT = ROOT / "output" / "pdf"
LANGUAGES = ("en", "de", "fa")
MAX_PAGES = 2
CHROME_CANDIDATES = [
    "/Applications/Google Chrome.app/Contents/MacOS/Google Chrome",
    "/Applications/Chromium.app/Contents/MacOS/Chromium",
    "google-chrome",
    "google-chrome-stable",
    "chromium",
    "chromium-browser",
]


def find_chrome() -> str | None:
    configured = os.environ.get("CHROME")
    if configured:
        return configured
    for candidate in CHROME_CANDIDATES:
        if Path(candidate).is_file():
            return candidate
        found = shutil.which(candidate)
        if found:
            return found
    return None


def require_published_profile(site: str) -> None:
    """Stop early when the site has no content yet, instead of saving an empty or error page."""
    url = f"{site}/api/profile/?lang=en"
    try:
        with urllib.request.urlopen(url, timeout=20) as response:
            profile = json.load(response)
    except Exception as error:  # network error, 404 (no profile) or invalid JSON
        sys.exit(f"No published profile at {url} ({error}). Seed the database and start the site first.")
    if not profile.get("fullName"):
        sys.exit(f"The profile at {url} has no name. Seed the database first.")


def page_count(pdf: Path) -> int:
    return len(re.findall(rb"/Type\s*/Page[^s]", pdf.read_bytes()))


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("--site", default="https://sinahm.de", help="website origin, e.g. http://127.0.0.1:4173")
    parser.add_argument("--output", type=Path, default=DEFAULT_OUTPUT, help="folder for the PDF files")
    args = parser.parse_args()

    site = args.site.rstrip("/")
    if urlparse(site).scheme not in ("http", "https"):
        sys.exit("--site must start with http:// or https://")
    chrome = find_chrome()
    if not chrome:
        sys.exit("Google Chrome or Chromium was not found. Set CHROME=/path/to/chrome.")
    require_published_profile(site)

    args.output.mkdir(parents=True, exist_ok=True)
    status = 0
    with tempfile.TemporaryDirectory() as browser_profile:
        for language in LANGUAGES:
            target = args.output / f"sina-manesh-cv-{language}.pdf"
            target.unlink(missing_ok=True)
            subprocess.run(
                [
                    chrome,
                    "--headless=new",
                    "--disable-gpu",
                    f"--user-data-dir={browser_profile}",
                    "--no-pdf-header-footer",
                    "--print-to-pdf-no-header",
                    # Gives the page time to load the API content, the photo and the fonts.
                    "--virtual-time-budget=15000",
                    f"--print-to-pdf={target}",
                    f"{site}/{language}/resume",
                ],
                stdout=subprocess.DEVNULL,
                stderr=subprocess.DEVNULL,
                timeout=180,
                check=False,
            )
            if not target.is_file() or target.stat().st_size == 0:
                print(f"{language}: Chrome did not create {target}", file=sys.stderr)
                status = 1
                continue
            pages = page_count(target)
            print(f"{language}: {pages} page(s) -> {target}")
            if pages > MAX_PAGES:
                print(f"{language}: longer than {MAX_PAGES} pages; shorten the content or the print styles.", file=sys.stderr)
                status = 1
    return status


if __name__ == "__main__":
    sys.exit(main())
