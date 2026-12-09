import { Github, Globe, Instagram, Linkedin, Mail, Phone, type LucideProps } from 'lucide-react';

function OrcidIcon({ size = 24, color = 'currentColor', ...props }: LucideProps) {
  return (
    <svg width={size} height={size} viewBox="0 0 24 24" fill={color} role="img" {...props}>
      <circle cx="12" cy="12" r="11" fill="none" stroke={color} strokeWidth="1.5" />
      <circle cx="7" cy="7" r="1" />
      <path d="M6.2 9h1.6v9H6.2zM10 6h3.1a6 6 0 0 1 0 12H10zm1.6 1.6v8.8h1.5a4.4 4.4 0 0 0 0-8.8z" />
    </svg>
  );
}

const icons = {
  Email: Mail,
  GitHub: Github,
  LinkedIn: Linkedin,
  Phone,
  Website: Globe,
  Instagram,
  ORCID: OrcidIcon,
};

/** The icon for a contact type ("GitHub", "Email", …). Unknown types get a globe. */
export function ContactIcon({ type, ...props }: { type: string } & LucideProps) {
  const Icon = icons[type as keyof typeof icons] ?? Globe;
  return <Icon {...props} />;
}
