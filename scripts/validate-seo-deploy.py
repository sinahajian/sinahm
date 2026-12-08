"""Validate trusted deployment settings before accessing the API or SSH server."""
import os
import re
from urllib.parse import urlsplit


def validate(settings):
    for key in ("SITE_URL", "SEO_API_BASE_URL", "DEPLOY_HOST", "DEPLOY_USER", "DEPLOY_PATH", "SSH_KEY", "KNOWN_HOSTS"):
        if not settings.get(key, "").strip():
            raise ValueError(f"Missing {key}; configure the production GitHub environment.")
    site = urlsplit(settings["SITE_URL"])
    api = urlsplit(settings["SEO_API_BASE_URL"])
    for key, url in (("SITE_URL", site), ("SEO_API_BASE_URL", api)):
        if url.scheme != "https" or not url.hostname or url.username or url.password or url.query or url.fragment:
            raise ValueError(f"{key} must be a public HTTPS URL without credentials, query or fragment.")
    if site.path not in ("", "/"):
        raise ValueError("SITE_URL must be an origin without a path.")
    if not re.fullmatch(r"[A-Za-z0-9][A-Za-z0-9.-]*", settings["DEPLOY_HOST"]):
        raise ValueError("DEPLOY_HOST must be an SSH hostname or IPv4 address.")
    if not re.fullmatch(r"[A-Za-z0-9_][A-Za-z0-9_.-]*", settings["DEPLOY_USER"]):
        raise ValueError("Invalid DEPLOY_USER.")
    if not settings["DEPLOY_PATH"].startswith("/") or "\n" in settings["DEPLOY_PATH"]:
        raise ValueError("DEPLOY_PATH must be an absolute server directory.")


if __name__ == "__main__":
    validate(os.environ)
