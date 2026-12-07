import { Github, Globe, Instagram, Linkedin, Mail, Phone, type LucideProps } from 'lucide-react';

const icons = {
  Email: Mail,
  GitHub: Github,
  LinkedIn: Linkedin,
  Phone,
  Website: Globe,
  Instagram,
};

/** The icon for a contact type ("GitHub", "Email", …). Unknown types get a globe. */
export function ContactIcon({ type, ...props }: { type: string } & LucideProps) {
  const Icon = icons[type as keyof typeof icons] ?? Globe;
  return <Icon {...props} />;
}
