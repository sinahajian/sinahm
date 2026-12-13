import { Link } from 'react-router';
import { ChevronRight } from 'lucide-react';
import { AdminPage } from '../layout/AdminPage';
import { adminSections } from '../sections';

export default function OverviewPage() {
  return (
    <AdminPage
      title="Overview"
      description="Choose what to edit. Changes appear on the public website after saving."
    >
      <ul className="admin-section-grid">
        {adminSections.map(({ path, label, description, icon: Icon }) => (
          <li key={path}>
            <Link className="admin-section-card" to={`/admin/${path}`}>
              <Icon size={20} aria-hidden="true" />
              <span>
                <strong>{label}</strong>
                <span className="muted">{description}</span>
              </span>
              <ChevronRight size={18} aria-hidden="true" />
            </Link>
          </li>
        ))}
      </ul>
    </AdminPage>
  );
}
