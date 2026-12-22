import { useState } from 'react';
import { Link } from 'react-router';
import { ShieldCheck } from 'lucide-react';
import { useLocale } from '../i18n/LocaleProvider';
import { readPreference, savePreference } from '../utils/storage';
import { legalPaths } from '../legal/legal';

/**
 * A short note, not a consent dialog: the site sets no cookies and tracks nothing, so there is
 * nothing to consent to (§ 25 TDDDG). If analytics or embeds are ever added, this must become a
 * real opt-in banner. Fixed to the bottom, so it never moves the page (no layout shift).
 */
export function PrivacyNotice() {
  const { locale, t } = useLocale();
  const [open, setOpen] = useState(() => readPreference('privacy-notice') !== 'seen');
  if (!open) return null;
  return (
    <aside className="privacy-notice" aria-label={t('privacy')}>
      <ShieldCheck size={18} aria-hidden="true" />
      <p>
        {t('privacyNoticeText')} <Link to={`/${locale}/${legalPaths.privacy}`}>{t('privacy')}</Link>
      </p>
      <button
        className="button button-primary"
        onClick={() => {
          savePreference('privacy-notice', 'seen');
          setOpen(false);
        }}
      >
        {t('privacyNoticeOk')}
      </button>
    </aside>
  );
}
