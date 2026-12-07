import { Download } from 'lucide-react';
import { useLocale } from '../../i18n/LocaleProvider';
import { useContacts, useProfile } from '../../hooks/usePortfolio';
import { ContactIcon } from '../../components/ContactIcon';
import { ExternalLink, QueryPanel } from '../../components/ui';
import { contactUrl } from '../../utils/contacts';

export function ContactSection() {
  const { t, label } = useLocale();
  const contacts = useContacts();
  const profile = useProfile();
  return (
    <section id="contact" className="contact-section section" aria-labelledby="contact-title">
      <div className="contact-orbit" aria-hidden="true" />
      <div className="contact-content">
        <p className="eyebrow">
          <span />
          {t('contact')}
        </p>
        <h2 id="contact-title">
          {t('contactTitle')}
          <br />
          <span>{t('contactAccent')}</span>
        </h2>
        <p className="contact-intro">{t('contactIntro')}</p>
        <QueryPanel query={contacts} empty={!contacts.data?.length} emptyText={t('contactEmpty')}>
          <div className="contact-links">
            {contacts.data?.map((contact) => {
              const href = contactUrl(contact);
              return href ? (
                <ExternalLink
                  href={href}
                  key={contact.id}
                  className={`contact-link ${contact.type === 'Email' ? 'contact-email' : ''}`}
                >
                  <ContactIcon type={contact.type} size={20} />
                  <span>
                    {contact.type === 'Email' || contact.type === 'Phone'
                      ? contact.value
                      : label(contact.type)}
                  </span>
                </ExternalLink>
              ) : (
                <span className="contact-link" key={contact.id}>
                  <ContactIcon type={contact.type} size={20} />
                  {contact.value}
                </span>
              );
            })}
          </div>
        </QueryPanel>
        <ExternalLink href={profile.data?.resumeUrl} className="text-button contact-cv" download>
          <Download size={16} />
          {t('downloadCv')}
        </ExternalLink>
      </div>
    </section>
  );
}
