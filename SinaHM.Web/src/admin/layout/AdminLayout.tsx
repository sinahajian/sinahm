import { useState } from 'react';
import { Link, NavLink, Outlet } from 'react-router';
import { ExternalLink, LayoutDashboard, LogOut, Menu, X } from 'lucide-react';
import { SessionExpiredDialog } from '../auth/SessionExpiredDialog';
import { useAuthState } from '../auth/useAuthState';
import { adminSections } from '../sections';

/** Sidebar (a menu on small screens), the current page, and the sign-in dialog when the session ends. */
export default function AdminLayout() {
  const auth = useAuthState();
  const [menuOpen, setMenuOpen] = useState(false);
  const closeMenu = () => setMenuOpen(false);
  const userName =
    auth.status === 'active'
      ? auth.session.userName
      : auth.status === 'expired'
        ? auth.userName
        : '';
  const endsAt =
    auth.status === 'active' && Number.isFinite(auth.session.expiresAt)
      ? new Date(auth.session.expiresAt).toLocaleTimeString([], {
          hour: '2-digit',
          minute: '2-digit',
        })
      : null;

  return (
    <div className="admin-shell">
      <a className="skip-link" href="#admin-main">
        Skip to content
      </a>
      <header className="admin-topbar">
        <Link to="/admin" className="admin-brand">
          SinaHM <span>admin</span>
        </Link>
        <button
          type="button"
          className="admin-icon-button"
          aria-expanded={menuOpen}
          aria-controls="admin-sidebar"
          aria-label={menuOpen ? 'Close menu' : 'Open menu'}
          onClick={() => setMenuOpen((open) => !open)}
        >
          {menuOpen ? <X size={20} /> : <Menu size={20} />}
        </button>
      </header>

      <aside id="admin-sidebar" className={`admin-sidebar${menuOpen ? ' open' : ''}`}>
        <Link to="/admin" className="admin-brand admin-sidebar-brand" onClick={closeMenu}>
          SinaHM <span>admin</span>
        </Link>
        <nav aria-label="Admin">
          <NavLink to="/admin" end className="admin-nav-link" onClick={closeMenu}>
            <LayoutDashboard size={18} aria-hidden="true" />
            Overview
          </NavLink>
          {adminSections.map(({ path, label, icon: Icon }) => (
            <NavLink
              key={path}
              to={`/admin/${path}`}
              className="admin-nav-link"
              onClick={closeMenu}
            >
              <Icon size={18} aria-hidden="true" />
              {label}
            </NavLink>
          ))}
        </nav>
        <div className="admin-sidebar-footer">
          <p>
            Signed in as <strong>{userName}</strong>
            {endsAt && <span className="admin-session-end">Session ends at {endsAt}</span>}
          </p>
          <a className="admin-nav-link" href="/" target="_blank" rel="noreferrer">
            <ExternalLink size={18} aria-hidden="true" />
            View website
          </a>
          <Link className="admin-nav-link" to="/admin/logout">
            <LogOut size={18} aria-hidden="true" />
            Sign out
          </Link>
        </div>
      </aside>
      {menuOpen && <div className="admin-backdrop" onClick={closeMenu} aria-hidden="true" />}

      <main id="admin-main" className="admin-main" tabIndex={-1}>
        <Outlet />
      </main>
      {auth.status === 'expired' && <SessionExpiredDialog userName={auth.userName} />}
    </div>
  );
}
