import { contentSections } from './pages/contentSchema';
import { AtSign, Users, KeyRound, Smartphone, type LucideIcon } from 'lucide-react';

/** The content areas in the sidebar and on the overview. Add one entry per new admin screen. */
export interface AdminSection {
  /** Below /admin, e.g. "contacts". */
  path: string;
  label: string;
  description: string;
  icon: LucideIcon;
}

export const adminSections: AdminSection[] = [
  ...contentSections.map((section) => ({
    path: section.path,
    label: section.label,
    description: `Manage ${section.label.toLowerCase()}${section.translated.length ? ' and translations' : ''}.`,
    icon: AtSign,
  })),
  {
    path: 'apps',
    label: 'Apps',
    description: 'Version numbers and update messages for your published mobile apps.',
    icon: Smartphone,
  },
  {
    path: 'users',
    label: 'Users',
    description: 'Create and remove administrator accounts.',
    icon: Users,
  },
  {
    path: 'password',
    label: 'Change password',
    description: 'Update your account password.',
    icon: KeyRound,
  },
  {
    path: 'contacts',
    label: 'Contacts',
    description: 'Email, social profiles and other ways to reach you.',
    icon: AtSign,
  },
];
