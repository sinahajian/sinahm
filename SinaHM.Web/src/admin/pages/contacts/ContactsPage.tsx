import { Link } from 'react-router';
import { Pencil, Plus } from 'lucide-react';
import { contactsResource, useDeleteResource, useResourceList } from '../../api/resources';
import { DataTable } from '../../components/DataTable';
import { DeleteButton } from '../../components/DeleteButton';
import { useNotify } from '../../components/Notifications';
import { EmptyState, QueryContent, VisibilityBadge } from '../../components/States';
import type { ContactAdmin } from '../../contracts';
import { AdminPage } from '../../layout/AdminPage';

export default function ContactsPage() {
  const contacts = useResourceList(contactsResource);
  const remove = useDeleteResource(contactsResource);
  const notify = useNotify();
  const name = (contact: ContactAdmin) => `${contact.type} contact “${contact.value}”`;

  return (
    <AdminPage
      title="Contacts"
      description="Shown in the contact section of the website, sorted by display order."
      actions={
        <Link className="button button-primary button-small" to="/admin/contacts/new">
          <Plus size={16} aria-hidden="true" />
          New contact
        </Link>
      }
    >
      <QueryContent query={contacts} loadingLabel="Loading contacts…">
        {(rows) => (
          <DataTable
            caption="Contacts"
            rows={rows}
            rowKey={(contact) => contact.id}
            columns={[
              { header: 'Type', cell: (contact) => contact.type },
              {
                header: 'Value',
                cell: (contact) => (
                  <Link to={`/admin/contacts/${contact.id}`}>{contact.value}</Link>
                ),
              },
              {
                header: 'Link',
                cell: (contact) =>
                  contact.url ? (
                    <span className="admin-truncate" title={contact.url}>
                      {contact.url}
                    </span>
                  ) : (
                    <span className="muted">—</span>
                  ),
              },
              { header: 'Order', cell: (contact) => contact.displayOrder, numeric: true },
              {
                header: 'Status',
                cell: (contact) => <VisibilityBadge visible={contact.isVisible} />,
              },
            ]}
            actions={(contact) => (
              <>
                <Link
                  className="admin-icon-button"
                  to={`/admin/contacts/${contact.id}`}
                  aria-label={`Edit ${name(contact)}`}
                  title="Edit"
                >
                  <Pencil size={16} aria-hidden="true" />
                </Link>
                <DeleteButton
                  label={name(contact)}
                  onDelete={async () => {
                    await remove.mutateAsync(contact.id);
                    notify({ kind: 'success', message: 'Contact deleted.' });
                  }}
                />
              </>
            )}
            empty={
              <EmptyState
                title="No contacts yet."
                action={
                  <Link className="button button-secondary button-small" to="/admin/contacts/new">
                    Add the first contact
                  </Link>
                }
              />
            }
          />
        )}
      </QueryContent>
    </AdminPage>
  );
}
