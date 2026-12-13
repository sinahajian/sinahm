# The admin area

`/admin` is where the owner edits the portfolio. It talks only to the authenticated `/api/admin`
endpoints; the API keeps all rules (validation, permissions). The admin UI is in English.

## How it is put together

`src/main.tsx` starts one of two apps depending on the URL:

- `/en`, `/de`, `/fa` … the public site (`app/AppRoutes.tsx`), unchanged.
- `/admin/...` the admin app (`admin/AdminApp.tsx`), loaded only on admin URLs, so visitors never
  download it. It has its own data router (needed by the unsaved-changes warning, `useBlocker`) and
  its own query cache, which always refetches and is cleared on sign-out.

```text
admin/
  AdminApp.tsx       router, query cache, notifications
  routes.tsx         every admin URL
  sections.ts        sidebar and overview entries
  contracts.ts       admin API types (save request + id)
  api/               fetch with the token (client.ts), resources and query hooks (resources.ts)
  auth/              session store, sign-in, sign-out, RequireAuth, session-expired dialog
  layout/            sidebar layout, page frame
  components/        DataTable, DeleteButton, Modal/ConfirmDialog, notifications, states
  forms/             useAdminForm, field controls, error summary, unsaved-changes guard
  pages/             one folder per section (contacts/ is the reference)
```

## Sign-in and session

- `POST /api/auth/login` returns a JWT (valid 60 minutes by default). It is kept in
  `sessionStorage`: a reload keeps you signed in; closing the tab signs you out. Every admin request
  sends it as `Authorization: Bearer …`.
- The session ends at the token's `expiresAt` (a timer, re-checked when the tab becomes visible) or
  on any 401 from `/api/admin`. Then a dialog asks for the password **over the current page**:
  unsaved input stays, and you save again after signing in.
- Opening an admin URL without a session goes to `/admin/login` and returns to that URL afterwards
  (only `/admin` paths are accepted as return targets).
- Sign-out is the route `/admin/logout`, so it asks first when a form has unsaved changes.
- The API limits sign-in to 5 attempts per minute; the page then says to wait.

## Forms

```tsx
const save = useSaveResource(contactsResource, contact?.id);
const form = useAdminForm(toForm(contact), {
  onSubmit: (values) => save.mutateAsync(values),
  onSaved: () => {
    notify({ kind: 'success', message: 'Contact saved.' });
    navigate('/admin/contacts');
  },
});

<form noValidate onSubmit={form.handleSubmit}>
  <ErrorSummary {...form.summary} />
  <TextField label="Value" required {...form.field('value')} />
  <FormActions
    submitLabel="Save changes"
    submitting={form.submitting}
    dirty={form.dirty}
    cancelTo="/admin/contacts"
  />
</form>;
{
  form.unsavedChangesDialog;
}
```

- **Validation lives in the API only**, so the rules are never duplicated. A 400 response's field
  names (`Translations[0].Name`) are mapped onto form names (`translations[0].name`): each message
  appears under its field (linked with `aria-describedby`, `aria-invalid`) and in the summary,
  which takes focus and jumps to a field when a message is clicked. Editing a field clears its message.
  Use the API's JSON field names as control names so they match.
- **Unsaved changes**: leaving through a link, back/forward or sign-out asks first; closing or
  reloading the tab shows the browser's warning. After a successful save the form is clean again.
- Keep optional texts as `''` in the form values (not `null`), so an untouched form is not "changed".
  The API stores empty optional texts as null anyway.

## Shared pieces

| Piece                                                                       | Use                                                             |
| --------------------------------------------------------------------------- | --------------------------------------------------------------- |
| `DataTable`                                                                 | Columns, rows, an actions column and an empty state             |
| `QueryContent`                                                              | Loading, error with "Try again", or the data                    |
| `LoadingState`, `ErrorState`, `EmptyState`                                  | The same states on their own                                    |
| `DeleteButton`                                                              | Asks before deleting; shows why a delete was refused (e.g. 409) |
| `Modal`, `ConfirmDialog`                                                    | Native `<dialog>`: focus stays inside, Esc cancels              |
| `useNotify()`                                                               | `notify({ kind: 'success' \| 'error' \| 'info', message })`     |
| `TextField`, `TextAreaField`, `NumberField`, `SelectField`, `CheckboxField` | Labelled controls with hint and error                           |
| `AdminPage`                                                                 | Heading, description, back link, actions and the tab title      |

## Content management

The sidebar includes Profile (`profiles`), Projects, Skills, Work experience (`work-experiences`),
Education (`educations`), Certifications, Research (`researches`), Favorite books, Spoken languages
(`languages`), Contacts, Custom sections, Custom section items and Site languages (`supported-languages`). Each content area supports listing, creating, editing,
deleting with confirmation, visibility and display order.

`pages/contentSchema.ts` describes the content areas, language settings and their fields;
`pages/ContentPages.tsx` provides their shared list/editor. The schema defaults are checked against
the TypeScript save contracts. Dates use date inputs; education dates are years. Blank optional
end dates are saved as null (current employment/studies). Images and documents use URL fields.

English, German and Persian tabs edit content translations. Other stored/configured languages
also remain accessible. A missing translation is added explicitly, only for a configured site
language; existing translations are preserved until explicitly removed. The backend requires a
translation in the site's default language. Errors mark their language tab, and clicking an error
in the summary opens the corresponding tab and focuses the field.

Projects select technology and architecture skills separately. Work experience selects skills.
Skills use a parent skill for hierarchy/categories; project associations are edited on Projects.
Profile contact/social links remain in Contacts; resume URLs belong to each profile translation.

`tests/adminContent.test.tsx` covers editing all translated resources without losing hidden status or
other translations, project creation with dates and relationships, translation error navigation,
and confirmed deletion. It also checks spoken-language proficiency, site-language flags and
section-item filtering/creation. These tests fake HTTP responses; they do not prove a live database round trip.

### Custom sections and languages

Use **Items** beside a custom section to manage just its items. The parent is preselected for a
new item and can be changed using the section selector. Deleting a section also deletes its items;
the confirmation explains this. URL fields accept media/document links; there is no upload API.

Spoken languages have proficiency and optional certificate fields, without content translations.
Site languages control code, names, order, visibility, default, enabled status and content direction.
These settings do not translate the English admin interface. The backend enforces default-language
rules and refuses deletion of languages still used by translations; those languages can be disabled.
Additional public UI language codes still require corresponding frontend dictionaries.

### Accounts

**Users** (`/admin/users`) lists administrator accounts. **New user** creates an account; deletion
requires confirmation and displays backend conflicts, including the last-account restriction.
Deleting the signed-in account signs it out after the server confirms deletion. The API does not
provide user renaming, roles or password-reset operations, so those controls are not offered.

**Change password** (`/admin/password`) sends the current and new passwords to
`PUT /api/admin/users/me/password`. Backend validation appears beside the relevant field. Successful
submission leaves the form so passwords are no longer displayed. Account/password forms use the
same unsaved-changes guard and session-expiration handling as content forms. Existing JWTs retain
the backend's existing expiration behavior; these screens do not add server-side token revocation.

`tests/adminAccounts.test.tsx` checks account creation/conflicts, password validation and success,
last-account deletion refusal and sign-out after deleting the signed-in account.

## Adding a section

1. `contracts.ts`: the save request type and `type ProjectAdmin = AdminDto<SaveProjectRequest>`
   (mirror `Contracts/Projects/SaveProjectRequest.cs`).
2. `api/resources.ts`: `export const projectsResource = createAdminResource<ProjectAdmin, SaveProjectRequest>('projects');`
3. `pages/projects/`: a list page and an edit page; copy `pages/contacts/` and change the fields.
4. `routes.tsx`: the list, `new` and `:id` routes. `sections.ts`: one entry for the sidebar.
5. `tests/admin.test.tsx`: extend the fake API if the new page needs it.

## Deployment

`nginx.conf` serves the app shell for `/admin` URLs with `Cache-Control: no-store` (the back button
cannot show admin pages from memory after sign-out) and `X-Robots-Tag: noindex`. The pages also set
a `noindex` robots meta tag. Hosting through ASP.NET's `MapFallbackToFile` needs no change.

## Verification commands

From the repository root:

```sh
npm test --prefix SinaHM.Web
npm run lint --prefix SinaHM.Web
npm run build --prefix SinaHM.Web
python3 tests/admin/check_api.py
```

The API runner needs the .NET SDK, restored backend dependencies, a running Docker daemon and a
locally available `postgres:17-alpine` image (`docker pull postgres:17-alpine` if needed). It uses
Python's standard library. It builds the API, starts a uniquely named temporary PostgreSQL
container and a local API process with random test credentials, applies migrations, and cleans
up both on success or failure. Publishing and résumé seeding are disabled. It never uses your
application's database or account secrets.

The verified baseline is 91 passing frontend tests and 264 real HTTP assertions. The live checks
cover authentication rejection (including expired JWTs), every content resource's create/read/
update/delete cycle, hidden records, every translation including disabled languages, skill
relationships, public visibility/order/fallback/content updates, failed-write atomicity, site
language rules, user/password operations and custom-section deletion cascades. The regression
case for a language used only by favorite books now returns 409 instead of 500.

Frontend tests also cover expired-session recovery without losing unsaved input, leaving dirty
forms, field errors and confirmations. Deleting the signed-in account follows the normal logout
route and clears the query cache. The CSP test matches the external theme script; the media
manifest plugin is registered and its build dependency is installed.

These are DOM tests and live HTTP/database checks. They do not establish browser-rendered visual
fidelity or verify an existing deployment. Static SEO snapshots need rebuilding after content
changes; the live public API assertions do not imply that already-deployed HTML snapshots changed.
