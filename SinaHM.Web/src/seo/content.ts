import type { Locale } from '../i18n/types';
import type { Profile } from '../types/contracts';

// Editorial search copy based on the owner's résumé. Keep this in sync with major profile changes.
export const identity = {
  name: 'Sina Manesh',
  fullName: 'Sina Hajianmanesh',
  email: 'sina@sinahm.de',
  website: 'https://sinahm.de',
  // The name as written in each site language (Persian script on /fa).
  localizedName: { en: 'Sina Manesh', de: 'Sina Manesh', fa: 'سینا منش' },
  // Where I live and work – used for local search ("developer in Cologne") and the Person schema.
  location: {
    locality: { en: 'Cologne', de: 'Köln', fa: 'کلن' },
    region: { en: 'North Rhine-Westphalia', de: 'Nordrhein-Westfalen', fa: 'نوردراین-وستفالن' },
    country: { en: 'Germany', de: 'Deutschland', fa: 'آلمان' },
    countryCode: 'DE',
  },
  // Spoken languages as BCP 47 codes, strongest first.
  languages: ['fa', 'de', 'en'],
  photo: '/media/sina-hajianmanesh.png',
  sameAs: [
    'https://www.linkedin.com/in/sina-h',
    'https://github.com/sinahajian',
    'https://orcid.org/0009-0004-5753-4035',
  ],
  topics: [
    'C#',
    '.NET',
    'ASP.NET Core',
    'Web API',
    'PostgreSQL',
    'SQL Server',
    'Docker',
    'Microservices',
    'SOLID',
    'Domain-Driven Design',
  ],
};

/** The owner's name for a page: Persian script on Persian pages, otherwise the profile's name. */
export function personName(
  locale: Locale,
  profile?: Pick<Profile, 'fullName' | 'displayName'> | null,
) {
  return locale === 'fa'
    ? identity.localizedName.fa
    : profile?.displayName || profile?.fullName || identity.name;
}

export const seoContent: Record<
  Locale,
  {
    booksTitle: string;
    booksDescription: string;
    homeTitle: string;
    description: string;
    jobTitle: string;
    projectsTitle: string;
    projectsDescription: string;
    homeLabel: string;
    projectsLabel: string;
    resumeTitle: string;
    resumeDescription: string;
    resumeLabel: string;
    experienceLabel: string;
    educationLabel: string;
    skillsLabel: string;
    booksLabel: string;
    summaryLabel: string;
    projectsSelectedLabel: string;
    certificationsLabel: string;
    languagesLabel: string;
    contactLabel: string;
    pdfLabel: string;
    presentLabel: string;
  }
> = {
  en: {
    booksTitle: 'Favorite books | Sina Manesh',
    booksDescription: 'Books I’ve read and enjoyed.',
    homeTitle: 'Sina Manesh | .NET Developer in Cologne',
    description:
      'Sina Manesh, C#/.NET software engineer in Cologne. ASP.NET Core web applications, APIs, PostgreSQL, SQL Server and Docker. Explore projects and experience.',
    jobTitle: 'Software Engineer / .NET Developer',
    projectsTitle: 'C# & ASP.NET Core Projects | Sina Manesh',
    projectsDescription:
      'Software projects by Sina Manesh: a management and learning platform for a language school in Cologne, a tour booking website with online payment, Unity projects and Flutter apps.',
    homeLabel: 'Profile',
    projectsLabel: 'Projects',
    resumeTitle: 'Résumé | Sina Manesh, .NET Developer',
    resumeDescription:
      'Résumé of Sina Manesh, C#/.NET software engineer: experience, projects, education and skills. View online, print or download as PDF.',
    resumeLabel: 'Résumé',
    experienceLabel: 'Experience',
    educationLabel: 'Education',
    skillsLabel: 'Technical skills',
    booksLabel: 'Books',
    summaryLabel: 'Summary',
    projectsSelectedLabel: 'Selected projects',
    certificationsLabel: 'Certifications',
    languagesLabel: 'Languages',
    contactLabel: 'Contact',
    pdfLabel: 'Download the résumé as PDF',
    presentLabel: 'present',
  },
  de: {
    booksTitle: 'Lieblingsbücher | Sina Manesh',
    booksDescription: 'Bücher, die ich gelesen habe und empfehle.',
    homeTitle: 'Sina Manesh | .NET Entwickler Köln',
    description:
      'Sina Manesh, C#/.NET-Softwareentwickler in Köln. ASP.NET Core, Web-APIs, PostgreSQL, SQL Server und Docker. Projekte und Berufserfahrung im Überblick.',
    jobTitle: 'Softwareentwickler / .NET-Entwickler',
    projectsTitle: 'C# & ASP.NET Core Projekte | Sina Manesh',
    projectsDescription:
      'Softwareprojekte von Sina Manesh: eine Verwaltungs- und Lernplattform für eine Sprachschule in Köln, eine Buchungswebsite für Touren mit Online-Zahlung, Unity-Projekte und Flutter-Apps.',
    homeLabel: 'Profil',
    projectsLabel: 'Projekte',
    resumeTitle: 'Lebenslauf | Sina Manesh, .NET Entwickler',
    resumeDescription:
      'Lebenslauf von Sina Manesh, C#/.NET-Softwareentwickler: Berufserfahrung, Projekte, Ausbildung und Kenntnisse. Online ansehen, drucken oder als PDF herunterladen.',
    resumeLabel: 'Lebenslauf',
    experienceLabel: 'Berufserfahrung',
    educationLabel: 'Ausbildung',
    skillsLabel: 'Technische Kenntnisse',
    booksLabel: 'Bücher',
    summaryLabel: 'Profil',
    projectsSelectedLabel: 'Ausgewählte Projekte',
    certificationsLabel: 'Zertifikate',
    languagesLabel: 'Sprachen',
    contactLabel: 'Kontakt',
    pdfLabel: 'Lebenslauf als PDF herunterladen',
    presentLabel: 'heute',
  },
  fa: {
    booksTitle: 'کتاب\u200cهای موردعلاقه | سینا منش',
    booksDescription: 'کتاب\u200cهایی که خوانده\u200cام و دوست داشته\u200cام.',
    homeTitle: 'سینا منش | توسعه‌دهنده دات‌نت در کلن',
    description:
      'سینا منش، مهندس نرم‌افزار C# و دات‌نت در کلن آلمان. توسعه وب با ASP.NET Core، API، PostgreSQL، SQL Server و Docker. پروژه‌ها و سوابق کاری.',
    jobTitle: 'مهندس نرم‌افزار / توسعه‌دهنده دات‌نت',
    projectsTitle: 'پروژه‌های C# و ASP.NET Core | سینا منش',
    projectsDescription:
      'پروژه‌های نرم‌افزاری سینا منش: پلتفرم مدیریت و آموزش برای یک آموزشگاه زبان در کلن، وب‌سایت رزرو تور با پرداخت آنلاین، پروژه‌های Unity و اپلیکیشن‌های Flutter.',
    homeLabel: 'معرفی',
    projectsLabel: 'پروژه‌ها',
    resumeTitle: 'رزومه | سینا منش، توسعه‌دهنده دات‌نت',
    resumeDescription:
      'رزومه سینا منش، مهندس نرم‌افزار C# و دات‌نت: سوابق کاری، پروژه‌ها، تحصیلات و مهارت‌ها. مشاهده آنلاین، چاپ یا دانلود PDF.',
    resumeLabel: 'رزومه',
    experienceLabel: 'سوابق کاری',
    educationLabel: 'تحصیلات',
    skillsLabel: 'مهارت‌های فنی',
    booksLabel: 'کتاب‌ها',
    summaryLabel: 'خلاصه',
    projectsSelectedLabel: 'پروژه‌های منتخب',
    certificationsLabel: 'گواهی‌نامه‌ها',
    languagesLabel: 'زبان‌ها',
    contactLabel: 'تماس',
    pdfLabel: 'دانلود رزومه (PDF)',
    presentLabel: 'اکنون',
  },
};
