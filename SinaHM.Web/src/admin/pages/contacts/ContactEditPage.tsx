import { useNavigate, useParams } from 'react-router';
import { contactsResource, useResourceItem, useSaveResource } from '../../api/resources';
import { useNotify } from '../../components/Notifications';
import { QueryContent } from '../../components/States';
import { contactTypes, type ContactAdmin, type SaveContactRequest } from '../../contracts';
import { ErrorSummary } from '../../forms/ErrorSummary';
import { FormActions } from '../../forms/FormActions';
import { CheckboxField, NumberField, SelectField, TextField } from '../../forms/fields';
import { useAdminForm } from '../../forms/useAdminForm';
import { AdminPage } from '../../layout/AdminPage';
import { AdminNotFoundPage } from '../ErrorPages';

const listPath = '/admin/contacts';

/** /admin/contacts/new creates, /admin/contacts/:id edits. */
export default function ContactEditPage() {
  const { id } = useParams();
  if (id === undefined) return <ContactEditor />;
  const contactId = Number(id);
  if (!Number.isInteger(contactId) || contactId <= 0) return <AdminNotFoundPage />;
  return <ExistingContact id={contactId} />;
}

function ExistingContact({ id }: { id: number }) {
  const contact = useResourceItem(contactsResource, id);
  return (
    <QueryContent query={contact} loadingLabel="Loading contact…">
      {(data) => <ContactEditor key={data.id} contact={data} />}
    </QueryContent>
  );
}

/** The editable values. Optional texts are '' here, so an untouched form is never "changed". */
type ContactForm = Omit<SaveContactRequest, 'url'> & { url: string };

function toForm(contact?: ContactAdmin): ContactForm {
  return {
    type: contact?.type ?? 'Email',
    value: contact?.value ?? '',
    url: contact?.url ?? '',
    displayOrder: contact?.displayOrder ?? 0,
    isVisible: contact?.isVisible ?? true,
  };
}

function ContactEditor({ contact }: { contact?: ContactAdmin }) {
  const navigate = useNavigate();
  const notify = useNotify();
  const save = useSaveResource(contactsResource, contact?.id);
  const form = useAdminForm(toForm(contact), {
    onSubmit: (values) => save.mutateAsync(values),
    onSaved: () => {
      notify({ kind: 'success', message: contact ? 'Contact saved.' : 'Contact created.' });
      navigate(listPath);
    },
  });

  return (
    <AdminPage
      title={contact ? 'Edit contact' : 'New contact'}
      back={{ to: listPath, label: 'Contacts' }}
    >
      <form className="admin-form" noValidate onSubmit={form.handleSubmit}>
        <ErrorSummary {...form.summary} />
        <div className="admin-form-grid">
          <SelectField label="Type" required options={contactTypes} {...form.field('type')} />
          <TextField
            label="Value"
            required
            hint="What visitors see, e.g. an email address or a user name."
            {...form.field('value')}
          />
          <TextField
            label="Link"
            type="url"
            hint="Optional. Where the contact opens, e.g. https://github.com/your-name."
            {...form.field('url')}
          />
          <NumberField
            label="Display order"
            hint="Lower numbers are shown first."
            {...form.field('displayOrder')}
          />
          <CheckboxField
            label="Visible on the website"
            hint="Hidden contacts are kept here but not shown to visitors."
            {...form.field('isVisible')}
          />
        </div>
        <FormActions
          submitLabel={contact ? 'Save changes' : 'Create contact'}
          submitting={form.submitting}
          dirty={form.dirty}
          cancelTo={listPath}
        />
      </form>
      {form.unsavedChangesDialog}
    </AdminPage>
  );
}
