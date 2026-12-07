# Serving the frontend from Presentation.Api

Build the frontend and copy the **contents** of `SinaHM.Web/dist/` into the API's `wwwroot/` directory during deployment. Do not overwrite any existing uploaded media there. This can be done in a build pipeline; the API does not need Node.js at runtime.

The current host does not enable static files. Add these middleware calls in `Program.cs` after `app.UseHttpsRedirection()` and before endpoint mappings:

```csharp
app.UseDefaultFiles();
app.UseStaticFiles();
```

After the existing `MapPublicEndpoints`, `MapAuthEndpoints`, and `MapAdminEndpoints` calls, add:

```csharp
// Unknown API routes must remain 404, never an HTML response.
app.Map("/api/{**path}", () => Results.NotFound());

// React Router handles dynamic frontend pages without a generated snapshot.
app.MapFallbackToFile("spa.html");
```

ASP.NET Core route precedence keeps existing specific API endpoints ahead of the catch-all. `MapFallbackToFile` is the lowest-priority route and does not replace existing API endpoints. Verify `/api/projects/`, an unknown `/api/...` route, and a direct `/en/projects/{id}` refresh in your deployment.

`UseDefaultFiles` serves generated locale directories (such as `/de/index.html`) and may redirect
directory URLs to a trailing slash. Metadata retains the canonical URL without the trailing slash.
For deployment without directory redirects, the provided nginx configuration serves each generated
HTML document directly at its canonical route. Keep the localized directories when copying `dist`.

Keep `VITE_API_BASE_URL=/api` when the UI and API share an origin. Static media paths in API content must be served by the host or point to a separately hosted absolute URL. The snippets are integration instructions only; the existing backend was left unchanged by the frontend implementation.
