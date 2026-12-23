import type { Locale } from '../i18n/types';

/**
 * The facts the Impressum (§ 5 DDG) and the Datenschutzerklärung (Art. 13 GDPR) are built from.
 * Keep them true: these pages are a legal statement. Empty values are shown as "[missing]"
 * and the build prints a warning (scripts/generate-seo.mjs) until they are filled in.
 */
export const legalDetails = {
  name: 'Sina Hajianmanesh',
  /** Street and house number: a postal address is required (a P.O. box is not enough). */
  street: 'Bodinusstraße 8',
  postalCode: '50735',
  city: 'Köln',
  country: { de: 'Deutschland', en: 'Germany' },
  email: 'sina@sinahm.de',
  /** Optional, but a second quick way to reach you besides e-mail is recommended. */
  phone: '+49 157 74016210',
  /** The company that runs the server, e.g. "Hetzner Online GmbH, Industriestr. 25, 91710 Gunzenhausen". */
  hostingProvider: 'Contabo GmbH, Welfenstraße 22, 81541 München, Deutschland',
  /** How long server log files are kept. Ubuntu's nginx keeps 14 daily files by default. */
  logRetentionDays: 14,
  /** Date of this version (YYYY-MM-DD). */
  updated: '2026-12-22',
};

export type LegalPageKind = 'impressum' | 'privacy';
export const legalPaths: Record<LegalPageKind, string> = {
  impressum: 'impressum',
  privacy: 'datenschutz',
};

/** Required details that are still empty. */
export function missingLegalDetails() {
  const required = { street: legalDetails.street, postalCode: legalDetails.postalCode };
  return [
    ...Object.entries(required)
      .filter(([, value]) => !value.trim())
      .map(([key]) => key),
    ...(legalDetails.hostingProvider.trim() ? [] : ['hostingProvider']),
  ];
}

export interface LegalSection {
  heading: string;
  /** Address-like lines, shown one per line. */
  lines?: string[];
  paragraphs?: string[];
  items?: string[];
}
export interface LegalDocument {
  title: string;
  /** Translation notice for non-German pages. */
  note?: string;
  sections: LegalSection[];
  updated: string;
}

const missing = (language: 'de' | 'en') => (language === 'de' ? '[fehlt]' : '[missing]');
const value = (text: string, language: 'de' | 'en') => text.trim() || missing(language);

function addressLines(language: 'de' | 'en') {
  const d = legalDetails;
  return [
    d.name,
    value(d.street, language),
    `${value(d.postalCode, language)} ${d.city}`,
    d.country[language],
  ];
}

function contactLines(language: 'de' | 'en') {
  const d = legalDetails;
  return [
    `${language === 'de' ? 'E-Mail' : 'Email'}: ${d.email}`,
    ...(d.phone.trim() ? [`${language === 'de' ? 'Telefon' : 'Phone'}: ${d.phone}`] : []),
  ];
}

function updatedText(language: 'de' | 'en') {
  const [year, month, day] = legalDetails.updated.split('-');
  return language === 'de'
    ? `Stand: ${day}.${month}.${year}`
    : `Last updated: ${legalDetails.updated}`;
}

function impressum(language: 'de' | 'en'): LegalDocument {
  if (language === 'de')
    return {
      title: 'Impressum',
      updated: updatedText('de'),
      sections: [
        { heading: 'Angaben gemäß § 5 DDG', lines: addressLines('de') },
        { heading: 'Kontakt', lines: contactLines('de') },
        {
          heading: 'Verantwortlich für den Inhalt nach § 18 Abs. 2 MStV',
          lines: addressLines('de'),
        },
        {
          heading: 'Haftung für Links',
          paragraphs: [
            'Diese Website enthält Links zu externen Websites (z. B. GitHub, LinkedIn oder Websites von Projekten). Für deren Inhalte sind ausschließlich die jeweiligen Anbieter verantwortlich. Zum Zeitpunkt der Verlinkung waren keine Rechtsverstöße erkennbar. Werden mir Rechtsverletzungen bekannt, entferne ich die betreffenden Links umgehend.',
          ],
        },
      ],
    };
  return {
    title: 'Legal notice',
    updated: updatedText('en'),
    sections: [
      {
        heading: 'Information according to § 5 DDG (German Digital Services Act)',
        lines: addressLines('en'),
      },
      { heading: 'Contact', lines: contactLines('en') },
      {
        heading: 'Responsible for the content according to § 18 (2) MStV',
        lines: addressLines('en'),
      },
      {
        heading: 'Liability for links',
        paragraphs: [
          'This website links to external websites (for example GitHub, LinkedIn or project websites). Their providers alone are responsible for their content. No legal violations were apparent when the links were set. If I become aware of any, I will remove the links concerned without delay.',
        ],
      },
    ],
  };
}

function privacy(language: 'de' | 'en'): LegalDocument {
  const d = legalDetails;
  const days = d.logRetentionDays;
  if (language === 'de')
    return {
      title: 'Datenschutzerklärung',
      updated: updatedText('de'),
      sections: [
        {
          heading: '1. Verantwortlicher',
          lines: [...addressLines('de'), ...contactLines('de')],
        },
        {
          heading: '2. Das Wichtigste in Kürze',
          items: [
            'Diese Website setzt keine Cookies.',
            'Es gibt keine Analyse- oder Tracking-Werkzeuge, keine Werbung und keine eingebetteten Inhalte anderer Anbieter (z. B. Videos, Karten oder Social-Media-Plugins).',
            'Schriftarten und Bilder werden von diesem Server geladen, nicht von Dritten.',
            'Ihre Einstellungen (Sprache, helles oder dunkles Design, Leichtmodus) speichert nur Ihr Browser.',
          ],
        },
        {
          heading: '3. Hosting und Server-Logdateien',
          paragraphs: [
            `Die Website wird auf einem Server bei folgendem Anbieter betrieben: ${value(d.hostingProvider, 'de')}. Mit dem Anbieter besteht ein Vertrag zur Auftragsverarbeitung nach Art. 28 DSGVO.`,
            'Bei jedem Aufruf verarbeitet der Webserver technisch notwendige Daten, die Ihr Browser übermittelt: IP-Adresse, Datum und Uhrzeit, aufgerufene Adresse, übertragene Datenmenge, Statuscode, die zuvor besuchte Seite (Referrer) sowie Browser und Betriebssystem (User-Agent).',
            `Zweck ist die Auslieferung der Website sowie die Sicherheit und Stabilität des Betriebs, etwa die Abwehr von Angriffen. Rechtsgrundlage ist Art. 6 Abs. 1 lit. f DSGVO; das berechtigte Interesse liegt in genau diesen Zwecken. Die Logdateien werden nach spätestens ${days} Tagen gelöscht, außer ein Sicherheitsvorfall erfordert eine längere Aufbewahrung zur Aufklärung.`,
          ],
        },
        {
          heading: '4. Speicherung im Browser (keine Cookies)',
          paragraphs: [
            'Damit Ihre Einstellungen beim nächsten Besuch erhalten bleiben, speichert die Website diese im lokalen Speicher Ihres Browsers (localStorage): die gewählte Sprache (sinahm-locale), das Design (sinahm-theme), den Leichtmodus (sinahm-lightweight) und dass Sie den Datenschutzhinweis geschlossen haben (sinahm-privacy-notice). Diese Werte verlassen Ihren Browser nicht und werden nicht an den Server übertragen.',
            'Die Speicherung ist für die von Ihnen gewünschte Funktion unbedingt erforderlich (§ 25 Abs. 2 Nr. 2 TDDDG). Sie können die Werte jederzeit über die Einstellungen Ihres Browsers löschen.',
          ],
        },
        {
          heading: '5. Kontakt per E-Mail',
          paragraphs: [
            'Wenn Sie mir eine E-Mail schreiben, verarbeite ich Ihre Adresse und Ihre Nachricht, um Ihre Anfrage zu beantworten. Rechtsgrundlage ist Art. 6 Abs. 1 lit. b DSGVO, wenn Ihre Anfrage auf einen Vertrag zielt (z. B. eine Stellenanfrage), sonst Art. 6 Abs. 1 lit. f DSGVO. Ich lösche die Daten, wenn die Anfrage erledigt ist und keine gesetzlichen Aufbewahrungspflichten entgegenstehen.',
          ],
        },
        {
          heading: '6. Links zu anderen Websites',
          paragraphs: [
            'Links etwa zu GitHub, LinkedIn oder ORCID sind einfache Verweise. Daten werden an diese Anbieter erst übertragen, wenn Sie einen Link anklicken; dann gilt deren Datenschutzerklärung.',
          ],
        },
        {
          heading: '7. Ihre Rechte',
          paragraphs: ['Sie haben das Recht auf:'],
          items: [
            'Auskunft über Ihre gespeicherten Daten (Art. 15 DSGVO),',
            'Berichtigung (Art. 16 DSGVO) und Löschung (Art. 17 DSGVO),',
            'Einschränkung der Verarbeitung (Art. 18 DSGVO),',
            'Datenübertragbarkeit (Art. 20 DSGVO),',
            'Widerspruch gegen eine Verarbeitung auf Grundlage von Art. 6 Abs. 1 lit. f DSGVO (Art. 21 DSGVO),',
            'Beschwerde bei einer Datenschutz-Aufsichtsbehörde (Art. 77 DSGVO), z. B. bei der Landesbeauftragten für Datenschutz und Informationsfreiheit Nordrhein-Westfalen (www.ldi.nrw.de).',
          ],
        },
        {
          heading: '8. Verschlüsselung',
          paragraphs: ['Die Verbindung zu dieser Website ist per TLS (HTTPS) verschlüsselt.'],
        },
        {
          heading: '9. Keine Pflicht zur Bereitstellung, keine automatisierten Entscheidungen',
          paragraphs: [
            'Sie sind nicht verpflichtet, personenbezogene Daten bereitzustellen; ohne die technisch notwendigen Verbindungsdaten kann die Website jedoch nicht angezeigt werden. Eine automatisierte Entscheidungsfindung oder Profilbildung findet nicht statt.',
          ],
        },
      ],
    };
  return {
    title: 'Privacy policy',
    updated: updatedText('en'),
    sections: [
      { heading: '1. Controller', lines: [...addressLines('en'), ...contactLines('en')] },
      {
        heading: '2. In short',
        items: [
          'This website sets no cookies.',
          'There are no analytics or tracking tools, no advertising and no embedded content from other providers (such as videos, maps or social media plugins).',
          'Fonts and images are loaded from this server, not from third parties.',
          'Your settings (language, light or dark theme, lightweight mode) are stored only by your browser.',
        ],
      },
      {
        heading: '3. Hosting and server log files',
        paragraphs: [
          `The website runs on a server of this provider: ${value(d.hostingProvider, 'en')}. A data processing agreement under Art. 28 GDPR is in place with the provider.`,
          'With every request, the web server processes technically necessary data sent by your browser: IP address, date and time, the address requested, the amount of data transferred, the status code, the previously visited page (referrer), and browser and operating system (user agent).',
          `The purpose is to deliver the website and to keep it secure and stable, for example to fend off attacks. The legal basis is Art. 6 (1) (f) GDPR; the legitimate interest lies in exactly these purposes. Log files are deleted after ${days} days at the latest, unless a security incident requires keeping them longer to investigate it.`,
        ],
      },
      {
        heading: '4. Storage in your browser (no cookies)',
        paragraphs: [
          'So that your settings are kept for your next visit, the website stores them in your browser’s local storage (localStorage): the chosen language (sinahm-locale), the theme (sinahm-theme), lightweight mode (sinahm-lightweight) and that you closed the privacy notice (sinahm-privacy-notice). These values never leave your browser and are not sent to the server.',
          'This storage is strictly necessary for the function you asked for (§ 25 (2) no. 2 TDDDG). You can delete the values at any time in your browser settings.',
        ],
      },
      {
        heading: '5. Contact by email',
        paragraphs: [
          'If you email me, I process your address and your message to answer your request. The legal basis is Art. 6 (1) (b) GDPR if your request aims at a contract (for example a job offer), otherwise Art. 6 (1) (f) GDPR. I delete the data once the request is settled, unless legal retention periods apply.',
        ],
      },
      {
        heading: '6. Links to other websites',
        paragraphs: [
          'Links, for example to GitHub, LinkedIn or ORCID, are plain links. No data is sent to these providers until you click one; their privacy policies apply from then on.',
        ],
      },
      {
        heading: '7. Your rights',
        paragraphs: ['You have the right to:'],
        items: [
          'access to your stored data (Art. 15 GDPR),',
          'rectification (Art. 16 GDPR) and erasure (Art. 17 GDPR),',
          'restriction of processing (Art. 18 GDPR),',
          'data portability (Art. 20 GDPR),',
          'object to processing based on Art. 6 (1) (f) GDPR (Art. 21 GDPR),',
          'lodge a complaint with a data protection supervisory authority (Art. 77 GDPR), for example the State Commissioner for Data Protection and Freedom of Information of North Rhine-Westphalia (www.ldi.nrw.de).',
        ],
      },
      {
        heading: '8. Encryption',
        paragraphs: ['The connection to this website is encrypted with TLS (HTTPS).'],
      },
      {
        heading: '9. No obligation, no automated decisions',
        paragraphs: [
          'You are not obliged to provide personal data; without the technically necessary connection data, however, the website cannot be shown. There is no automated decision-making or profiling.',
        ],
      },
    ],
  };
}

function persianPrivacy(): LegalDocument {
  const d = legalDetails;
  return {
    title: 'سیاست حفظ حریم خصوصی',
    updated: `آخرین به‌روزرسانی: ${d.updated}`,
    note: 'این متن ترجمهٔ فارسی است. متن آلمانی این صفحه در نسخهٔ آلمانی سایت ملاک حقوقی است.',
    sections: [
      {
        heading: '۱. مسئول پردازش داده‌ها',
        lines: [...addressLines('en'), ...contactLines('en')],
      },
      {
        heading: '۲. نکات اصلی',
        items: [
          'این وب‌سایت از کوکی استفاده نمی‌کند.',
          'ابزار تحلیل یا ردیابی، تبلیغات و محتوای جاسازی‌شدهٔ دیگر ارائه‌دهندگان، مانند ویدئو، نقشه یا افزونهٔ شبکه‌های اجتماعی، در سایت وجود ندارد.',
          'فونت‌ها و تصاویر از سرور همین سایت بارگیری می‌شوند.',
          'تنظیمات زبان، پوستهٔ روشن یا تیره و حالت سبک فقط در مرورگر شما ذخیره می‌شوند.',
        ],
      },
      {
        heading: '۳. میزبانی و گزارش‌های سرور',
        paragraphs: [
          `میزبان این وب‌سایت ${d.hostingProvider} است. قرارداد پردازش داده مطابق مادهٔ ۲۸ GDPR با ارائه‌دهنده منعقد شده است.`,
          'در هر بازدید، سرور داده‌های فنی ارسالی مرورگر را پردازش می‌کند: نشانی IP، تاریخ و زمان، نشانی درخواست‌شده، حجم دادهٔ منتقل‌شده، کد وضعیت، صفحهٔ ارجاع‌دهنده و اطلاعات مرورگر و سیستم‌عامل.',
          `هدف، نمایش سایت و حفظ امنیت و پایداری آن، از جمله مقابله با حملات است. مبنای قانونی، مادهٔ ۶ بند ۱ قسمت f از GDPR و منفعت مشروع در همین اهداف است. گزارش‌ها حداکثر پس از ${d.logRetentionDays} روز حذف می‌شوند، مگر اینکه بررسی یک رخداد امنیتی به نگهداری طولانی‌تر نیاز داشته باشد.`,
        ],
      },
      {
        heading: '۴. ذخیره‌سازی در مرورگر بدون کوکی',
        paragraphs: [
          'برای حفظ تنظیمات در بازدید بعدی، زبان (sinahm-locale)، پوسته (sinahm-theme)، حالت سبک (sinahm-lightweight) و بسته‌شدن اطلاعیهٔ حریم خصوصی (sinahm-privacy-notice) در localStorage مرورگر ذخیره می‌شوند. این مقادیر از مرورگر شما خارج نمی‌شوند و به سرور ارسال نمی‌شوند.',
          'این ذخیره‌سازی برای عملکردی که درخواست کرده‌اید ضروری است (§ 25 Abs. 2 Nr. 2 TDDDG). می‌توانید این داده‌ها را هر زمان از تنظیمات مرورگر پاک کنید.',
        ],
      },
      {
        heading: '۵. تماس از طریق ایمیل',
        paragraphs: [
          'اگر ایمیل بفرستید، نشانی ایمیل و پیام شما برای پاسخ‌گویی پردازش می‌شود. اگر درخواست شما به قراردادی مربوط باشد، مانند پیشنهاد شغلی، مبنای قانونی مادهٔ ۶ بند ۱ قسمت b از GDPR و در غیر این صورت قسمت f همان بند است. پس از رسیدگی به درخواست، داده‌ها حذف می‌شوند، مگر اینکه الزام قانونی برای نگهداری وجود داشته باشد.',
        ],
      },
      {
        heading: '۶. پیوند به وب‌سایت‌های دیگر',
        paragraphs: [
          'پیوندهای GitHub، LinkedIn یا ORCID پیوندهای معمولی هستند. تنها با کلیک روی آن‌ها داده به ارائه‌دهندهٔ مربوط منتقل می‌شود و پس از آن سیاست حریم خصوصی همان ارائه‌دهنده اعمال می‌شود.',
        ],
      },
      {
        heading: '۷. حقوق شما',
        items: [
          'دسترسی به داده‌های ذخیره‌شدهٔ خود (مادهٔ ۱۵ GDPR).',
          'اصلاح و حذف داده‌ها (مواد ۱۶ و ۱۷ GDPR).',
          'محدودکردن پردازش (مادهٔ ۱۸ GDPR).',
          'انتقال‌پذیری داده‌ها (مادهٔ ۲۰ GDPR).',
          'اعتراض به پردازش مبتنی بر مادهٔ ۶ بند ۱ قسمت f از GDPR (مادهٔ ۲۱).',
          'شکایت نزد مرجع نظارت بر حفاظت از داده‌ها (مادهٔ ۷۷ GDPR)، برای نمونه مسئول حفاظت از داده‌ها و آزادی اطلاعات ایالت نوردراین وستفالن (www.ldi.nrw.de).',
        ],
      },
      {
        heading: '۸. رمزگذاری',
        paragraphs: ['ارتباط با این وب‌سایت با TLS (HTTPS) رمزگذاری می‌شود.'],
      },
      {
        heading: '۹. اختیاری‌بودن ارائهٔ داده و نبود تصمیم‌گیری خودکار',
        paragraphs: [
          'الزامی به ارائهٔ داده‌های شخصی ندارید؛ بااین‌حال بدون داده‌های فنی ضروری اتصال، نمایش سایت ممکن نیست. تصمیم‌گیری خودکار یا پروفایل‌سازی انجام نمی‌شود.',
        ],
      },
    ],
  };
}

const persianNote =
  'این صفحه به زبان انگلیسی است. متن آلمانی این صفحه (در نسخهٔ آلمانی سایت) ملاک حقوقی است.';
const englishNote = 'Translation for convenience. The German version is legally binding.';

/** Localized legal text, with a translation notice where applicable. */
export function legalDocument(kind: LegalPageKind, locale: Locale): LegalDocument {
  if (kind === 'privacy' && locale === 'fa') return persianPrivacy();
  const language = locale === 'de' ? 'de' : 'en';
  const document = kind === 'impressum' ? impressum(language) : privacy(language);
  return {
    ...document,
    note: locale === 'de' ? undefined : locale === 'fa' ? persianNote : englishNote,
  };
}
