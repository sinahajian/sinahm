"""Verify public responses are crawler artifacts, not the SPA fallback or a login page."""
import os
import time
import urllib.request
import xml.etree.ElementTree as ET

site = os.environ["SITE_URL"].rstrip("/")
checks = {"/llms.txt": "# Sina Hajianmanesh", "/robots.txt": f"Sitemap: {site}/sitemap.xml", "/sitemap.xml": "<urlset"}
for path, marker in checks.items():
    for attempt in range(5):
        try:
            with urllib.request.urlopen(site + path, timeout=20) as response:
                body = response.read().decode("utf-8")
                if marker not in body:
                    raise ValueError(f"Unexpected public response for {path}")
                if path == "/sitemap.xml":
                    ET.fromstring(body)
            break
        except Exception:
            if attempt == 4:
                raise
            time.sleep(3)
print("Public sitemap, robots.txt and llms.txt verified.")
