# App updates

Admin endpoints require the existing Bearer JWT:

- GET /api/admin/apps/ — list
- GET /api/admin/apps/{id} — detail
- POST /api/admin/apps/ — create (201)
- PUT /api/admin/apps/{id} — replace
- DELETE /api/admin/apps/{id} — delete (204)

Example create/update body (replace the identifier and store URL with the real values):

```json
{
  "name": "DeutschRoom",
  "platform": "Android",
  "appIdentifier": "example.deutschroom",
  "latestVersionCode": 12,
  "minimumSupportedVersionCode": 8,
  "updateMessage": "A new version is available.",
  "storeUrl": "https://play.google.com/store/apps/details?id=example.deutschroom"
}
```

Public Unity request, no login or personal identifiers required:

`GET /api/apps/check-update?appIdentifier=example.deutschroom&platform=Android`

`platform` (Android or iOS) is optional. Send it when the Android package name and the iOS
bundle ID are the same; without it, such an identifier returns 409.

```json
{
  "latestVersionCode": 12,
  "minimumSupportedVersionCode": 8,
  "updateMessage": "A new version is available.",
  "storeUrl": "https://play.google.com/store/apps/details?id=example.deutschroom"
}
```

Platforms are Android or iOS (case insensitive input). Each platform has independent
version numbers and a matching HTTPS store URL. On iOS, use an agreed positive integer
build counter consistently in the client and API. Do not compare version display strings.
Unknown apps return 404, invalid inputs 400, duplicate app/platform combinations 409
(the unique database index also prevents concurrent duplicate inserts).
Only raise the minimum supported version when older clients cannot work. Publish update
metadata after the release is available to the intended users; this API does not detect
Google Play staged rollout eligibility. Clients should handle network errors without
locking users out.

The AddApps migration is applied by the existing Docker startup migration setting.
No further migration is needed for these API/service additions. No app records are seeded.

Run service regression checks with `dotnet run --project tests/AppChecks`.

The public endpoint takes appIdentifier (and optionally platform) and returns version metadata; Unity compares versions locally. Admin writes still require JWT.

Apps can also be managed in the admin area under /admin/apps.
