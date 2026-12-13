import { useState } from 'react';
import { Link, useNavigate, useParams, useSearchParams } from 'react-router';
import {
  createAdminResource,
  useDeleteResource,
  useResourceItem,
  useResourceList,
  useSaveResource,
} from '../api/resources';
import { DataTable } from '../components/DataTable';
import { DeleteButton } from '../components/DeleteButton';
import { useNotify } from '../components/Notifications';
import { EmptyState, QueryContent, VisibilityBadge } from '../components/States';
import { CheckboxField, NumberField, SelectField, TextAreaField, TextField } from '../forms/fields';
import { fieldId } from '../forms/fieldErrors';
import { ErrorSummary } from '../forms/ErrorSummary';
import { FormActions } from '../forms/FormActions';
import { useAdminForm } from '../forms/useAdminForm';
import { AdminPage } from '../layout/AdminPage';
import { AdminNotFoundPage } from './ErrorPages';
import {
  contentName,
  emptyTranslation,
  skillsResource,
  customSectionsResource,
  type ContentField,
  type ContentRow,
  type ContentSave,
  type ContentSection,
  type FieldValue,
} from './contentSchema';

const languagesResource = createAdminResource<{ id: number; code: string; name: string }, object>(
  'supported-languages',
);

export function ContentListPage({ section }: { section: ContentSection }) {
  const query = useResourceList(section.resource);
  const remove = useDeleteResource(section.resource);
  const notify = useNotify();
  const base = `/admin/${section.path}`;
  const [search] = useSearchParams();
  const sectionId = section.path === 'custom-section-items' ? Number(search.get('sectionId')) : 0;
  const parentSections = useResourceList(
    customSectionsResource,
    section.path === 'custom-section-items',
  );
  const context = sectionId > 0 ? `?sectionId=${sectionId}` : '';
  return (
    <AdminPage
      title={section.label}
      actions={
        <Link className="button button-primary button-small" to={`${base}/new${context}`}>
          New {section.singular}
        </Link>
      }
    >
      {sectionId > 0 && (
        <p>
          Showing items in section #{sectionId}. <Link to={base}>Show all items</Link>
        </p>
      )}
      <QueryContent query={query} loadingLabel={`Loading ${section.label.toLowerCase()}…`}>
        {(rows) => (
          <DataTable
            caption={section.label}
            rows={sectionId > 0 ? rows.filter((row) => row.customSectionId === sectionId) : rows}
            rowKey={(row) => row.id}
            columns={[
              {
                header: 'Name',
                cell: (row) => <Link to={`${base}/${row.id}${context}`}>{contentName(row)}</Link>,
              },
              ...(section.translated.length
                ? [
                    {
                      header: 'Translations',
                      cell: (row: ContentRow) => row.translations.map((t) => t.langCode).join(', '),
                    },
                  ]
                : []),
              ...(section.path === 'supported-languages'
                ? [
                    { header: 'Code', cell: (row: ContentRow) => String(row.code) },
                    {
                      header: 'Default',
                      cell: (row: ContentRow) => (row.isDefault ? 'Yes' : 'No'),
                    },
                    {
                      header: 'Enabled',
                      cell: (row: ContentRow) => (row.isEnabled ? 'Yes' : 'No'),
                    },
                  ]
                : []),
              ...(section.path === 'custom-section-items'
                ? [
                    {
                      header: 'Section',
                      cell: (row: ContentRow) => {
                        const parent = parentSections.data?.find(
                          (s) => s.id === row.customSectionId,
                        );
                        return parent ? contentName(parent) : `Section #${row.customSectionId}`;
                      },
                    },
                  ]
                : []),
              { header: 'Order', cell: (row) => row.displayOrder, numeric: true },
              { header: 'Status', cell: (row) => <VisibilityBadge visible={row.isVisible} /> },
            ]}
            actions={(row) => (
              <>
                <Link className="button button-small" to={`${base}/${row.id}${context}`}>
                  Edit
                </Link>
                {section.path === 'custom-sections' && (
                  <Link
                    className="button button-small"
                    to={`/admin/custom-section-items?sectionId=${row.id}`}
                  >
                    Items
                  </Link>
                )}
                <DeleteButton
                  message={
                    section.path === 'custom-sections'
                      ? 'This section and all its items will be permanently deleted.'
                      : undefined
                  }
                  label={contentName(row)}
                  onDelete={async () => {
                    await remove.mutateAsync(row.id);
                    notify({ kind: 'success', message: `${section.label} record deleted.` });
                  }}
                />
              </>
            )}
            empty={<EmptyState title={`No ${section.label.toLowerCase()} yet.`} />}
          />
        )}
      </QueryContent>
    </AdminPage>
  );
}

export function ContentEditPage({ section }: { section: ContentSection }) {
  const { id } = useParams();
  if (id === undefined) return <ContentEditor key={section.path} section={section} />;
  const number = Number(id);
  if (!Number.isInteger(number) || number <= 0) return <AdminNotFoundPage />;
  return <ExistingContent key={`${section.path}/${number}`} section={section} id={number} />;
}
function ExistingContent({ section, id }: { section: ContentSection; id: number }) {
  const query = useResourceItem(section.resource, id);
  return (
    <QueryContent query={query} loadingLabel={`Loading ${section.singular}…`}>
      {(row) => <ContentEditor key={row.id} section={section} row={row} />}
    </QueryContent>
  );
}

function ContentEditor({ section, row }: { section: ContentSection; row?: ContentRow }) {
  const navigate = useNavigate();
  const notify = useNotify();
  const save = useSaveResource(section.resource, row?.id);
  const skills = useResourceList(
    skillsResource,
    section.fields.some((f) => f.kind === 'skills' || f.kind === 'parent'),
  );
  const languages = useResourceList(languagesResource, section.translated.length > 0);
  const parentSections = useResourceList(
    customSectionsResource,
    section.fields.some((f) => f.kind === 'section'),
  );
  const [search] = useSearchParams();
  const parentId = Number(search.get('sectionId'));
  const listPath = `/admin/${section.path}${section.path === 'custom-section-items' && parentId > 0 ? `?sectionId=${parentId}` : ''}`;
  const [language, setLanguage] = useState(
    row?.translations.some((t) => t.langCode === 'en')
      ? 'en'
      : (row?.translations[0]?.langCode ?? 'en'),
  );
  // Copy only save fields; keep every existing translation, including disabled languages.
  const initial: ContentSave = row
    ? (Object.fromEntries(
        Object.keys(section.defaults).map((key) => [key, row[key]]),
      ) as ContentSave)
    : {
        ...section.defaults,
        ...(section.path === 'custom-section-items' && Number.isInteger(parentId) && parentId > 0
          ? { customSectionId: parentId }
          : {}),
        translations: [],
      };
  const form = useAdminForm(initial, {
    onSubmit: (values) => save.mutateAsync(values),
    onSaved: () => {
      notify({ kind: 'success', message: `${section.label} saved.` });
      navigate(listPath);
    },
  });
  const index = form.values.translations.findIndex((t) => t.langCode === language);
  const translation = form.values.translations[index];
  const codes = [
    ...new Set([
      'en',
      'de',
      'fa',
      ...(languages.data ?? []).map((l) => l.code),
      ...form.values.translations.map((t) => t.langCode),
    ]),
  ];
  const errorFor = (name: string) => form.summary.errors[name]?.join(' ');

  function renderField(field: ContentField, translated = false) {
    const name = translated ? `translations[${index}].${field.name}` : field.name;
    const value = translated
      ? (translation?.[field.name] ?? null)
      : (form.values[field.name] as FieldValue);
    const change = (next: FieldValue) => {
      if (translated)
        form.set(
          'translations',
          form.values.translations.map((t, i) => (i === index ? { ...t, [field.name]: next } : t)),
        );
      else form.set(field.name, next);
    };
    const props = { name, label: field.label, required: field.required, error: errorFor(name) };
    if (field.kind === 'boolean')
      return <CheckboxField key={name} {...props} value={Boolean(value)} onChange={change} />;
    if (field.kind === 'skills')
      return (
        <fieldset key={name} className="admin-field">
          <legend>{field.label}</legend>
          <QueryContent query={skills} loadingLabel="Loading skills…">
            {(rows) =>
              rows.length ? (
                rows.map((skill) => (
                  <CheckboxField
                    key={skill.id}
                    name={`${name}-${skill.id}`}
                    label={contentName(skill)}
                    value={(value as number[]).includes(skill.id)}
                    onChange={(checked) =>
                      change(
                        checked
                          ? [...(value as number[]), skill.id]
                          : (value as number[]).filter((id) => id !== skill.id),
                      )
                    }
                  />
                ))
              ) : (
                <p>No skills available. Create skills first.</p>
              )
            }
          </QueryContent>
          {Array.isArray(value) &&
            (value as number[])
              .filter((id) => !skills.data?.some((s) => s.id === id))
              .map((id) => (
                <CheckboxField
                  key={id}
                  name={`${name}-${id}`}
                  label={`Skill #${id} (unavailable)`}
                  value
                  onChange={() => change((value as number[]).filter((v) => v !== id))}
                />
              ))}
          {props.error && <p className="admin-field-error">{props.error}</p>}
        </fieldset>
      );
    if (field.kind === 'section')
      return (
        <QueryContent key={name} query={parentSections} loadingLabel="Loading custom sections…">
          {(rows) => (
            <SelectField
              {...props}
              value={String(value || '')}
              onChange={(v) => change(Number(v))}
              options={[
                { value: '', label: 'Choose a section' },
                ...rows.map((s) => ({ value: String(s.id), label: contentName(s) })),
              ]}
              hint={rows.length ? undefined : 'Create a custom section before adding items.'}
            />
          )}
        </QueryContent>
      );
    if (field.kind === 'parent')
      return (
        <QueryContent key={name} query={skills} loadingLabel="Loading parent skills…">
          {(rows) => (
            <SelectField
              {...props}
              value={value === null ? '' : String(value)}
              onChange={(v) => change(v ? Number(v) : null)}
              options={[
                { value: '', label: 'None (top-level category)' },
                ...rows
                  .filter((s) => s.id !== row?.id)
                  .map((s) => ({ value: String(s.id), label: contentName(s) })),
              ]}
            />
          )}
        </QueryContent>
      );
    if (field.options)
      return (
        <SelectField
          key={name}
          {...props}
          value={String(value ?? '')}
          options={
            field.nullable ? [{ value: '', label: 'None' }, ...field.options] : field.options
          }
          onChange={(v) => change(v || (field.nullable ? null : ''))}
        />
      );
    if (field.kind === 'lines')
      return (
        <TextAreaField
          key={name}
          {...props}
          hint="One item per line."
          value={(value as string[]).join('\n')}
          onChange={(v) => change(v === '' ? [] : v.split('\n'))}
        />
      );
    if (field.kind === 'long')
      return (
        <TextAreaField
          key={name}
          {...props}
          value={String(value ?? '')}
          onChange={(v) => change(v || (field.nullable ? null : ''))}
        />
      );
    return (
      <TextField
        key={name}
        {...props}
        type={field.kind === 'date' ? 'date' : field.kind === 'year' ? 'number' : 'text'}
        value={String(value ?? '')}
        onChange={(v) =>
          change(
            field.kind === 'year'
              ? v === ''
                ? field.nullable
                  ? null
                  : ''
                : Number(v)
              : v || (field.nullable ? null : ''),
          )
        }
      />
    );
  }
  return (
    <AdminPage
      title={`${row ? 'Edit' : 'New'} ${section.singular}`}
      back={{ to: listPath, label: section.label }}
    >
      <form className="admin-form" noValidate onSubmit={form.handleSubmit}>
        <ErrorSummary
          {...form.summary}
          onFocusField={(name) => {
            const match = name.match(/^translations\[(\d+)\]/);
            if (match) {
              const target = form.values.translations[Number(match[1])];
              if (target) setLanguage(target.langCode);
            }
            requestAnimationFrame(() => {
              const control = document.getElementById(fieldId(name));
              control?.scrollIntoView({ block: 'center' });
              control?.focus();
            });
          }}
        />
        <div className="admin-form-grid">
          {section.fields.map((f) => renderField(f))}
          <NumberField label="Display order" {...form.field('displayOrder')} />
          <CheckboxField label="Visible on the website" {...form.field('isVisible')} />
        </div>
        {section.translated.length > 0 && (
          <fieldset className="admin-translations">
            <legend>Translations</legend>
            <div role="tablist" aria-label="Content language">
              {codes.map((code) => (
                <button
                  key={code}
                  type="button"
                  role="tab"
                  id={`language-${code}`}
                  aria-selected={language === code}
                  aria-controls="translation-panel"
                  onClick={() => setLanguage(code)}
                  className="button button-small"
                >
                  {{ en: 'English', de: 'German', fa: 'Persian' }[code] ?? code}
                  {form.values.translations.some((t) => t.langCode === code) ? ' ✓' : ''}
                  {form.summary.errors &&
                  Object.keys(form.summary.errors).some((key) =>
                    key.startsWith(
                      `translations[${form.values.translations.findIndex((t) => t.langCode === code)}]`,
                    ),
                  )
                    ? ' !'
                    : ''}
                </button>
              ))}
            </div>
            <div role="tabpanel" id="translation-panel" aria-labelledby={`language-${language}`}>
              {translation ? (
                <>
                  <div className="admin-form-grid">
                    {section.translated.map((f) => renderField(f, true))}
                  </div>
                  <button
                    type="button"
                    className="button button-small"
                    onClick={() =>
                      form.set(
                        'translations',
                        form.values.translations.filter((t) => t.langCode !== language),
                      )
                    }
                  >
                    Remove {language} translation
                  </button>
                </>
              ) : (
                <>
                  <p>
                    No translation in this language. Adding one makes its required fields mandatory.
                  </p>
                  <QueryContent query={languages} loadingLabel="Loading site languages…">
                    {(rows) =>
                      rows.some((l) => l.code === language) ? (
                        <button
                          type="button"
                          className="button button-secondary"
                          onClick={() =>
                            form.set('translations', [
                              ...form.values.translations,
                              emptyTranslation(section, language),
                            ])
                          }
                        >
                          Add {language} translation
                        </button>
                      ) : (
                        <p>
                          This language must be configured in the backend before adding a
                          translation.
                        </p>
                      )
                    }
                  </QueryContent>
                </>
              )}
            </div>
          </fieldset>
        )}
        {section.path === 'supported-languages' && (
          <p className="admin-hint">
            Making this language the default replaces the previous default. The default must stay
            enabled. Disable languages with existing translations instead of deleting them. New
            language codes also require public UI dictionaries before the site can display them.
          </p>
        )}
        {section.path === 'profiles' && (
          <p className="admin-hint">
            Social and contact links are managed under Contacts. Resume links are managed in each
            translation.
          </p>
        )}
        {section.path === 'skills' && (
          <p className="admin-hint">
            Use parent skills for categories. Assign this skill to projects in the project editor.
          </p>
        )}
        <FormActions
          submitLabel={row ? 'Save changes' : `Create ${section.singular}`}
          submitting={form.submitting}
          dirty={form.dirty}
          cancelTo={listPath}
        />
      </form>
      {form.unsavedChangesDialog}
    </AdminPage>
  );
}
