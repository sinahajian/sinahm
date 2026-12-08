import type { Locale } from '../i18n/types';
import type { Profile } from '../types/contracts';

// Editorial search copy based on the owner's résumé. Keep this in sync with major profile changes.
export const identity = {
  name: 'Sina Hajianmanesh',
  // The name as written in each site language (Persian script on /fa).
  localizedName: { en: 'Sina Hajianmanesh', de: 'Sina Hajianmanesh', fa: 'سینا حاجیان\u200cمنش' },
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
  sameAs: ['https://www.linkedin.com/in/sina-h/', 'https://github.com/sinahajian'],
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
export function personName(locale: Locale, profile?: Pick<Profile, 'fullName'> | null) {
  return locale === 'fa' ? identity.localizedName.fa : profile?.fullName || identity.name;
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
    booksTitle: 'Favorite books | Sina Hajianmanesh',
    booksDescription: 'Books I’ve read and enjoyed.',
    homeTitle: 'Sina Hajianmanesh | .NET Developer in Cologne',
    description:
      'Sina Hajianmanesh, C#/.NET software engineer in Cologne. ASP.NET Core web applications, APIs, PostgreSQL, SQL Server and Docker. Explore projects and experience.',
    jobTitle: 'C# / .NET Software Engineer',
    projectsTitle: 'C# & ASP.NET Core Projects | Sina Hajianmanesh',
    projectsDescription:
      'Explore Sina Hajianmanesh’s software projects, including a multilingual ASP.NET Core learning platform with PostgreSQL, Docker and role-based access.',
    homeLabel: 'Profile',
    projectsLabel: 'Projects',
    resumeTitle: 'Résumé | Sina Hajianmanesh, .NET Developer',
    resumeDescription:
      'Résumé of Sina Hajianmanesh, C#/.NET software engineer: experience, projects, education and skills. View online, print or download as PDF.',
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
    booksTitle: 'Lieblingsbücher | Sina Hajianmanesh',
    booksDescription: 'Bücher, die ich gelesen habe und empfehle.',
    homeTitle: 'Sina Hajianmanesh | .NET Entwickler Köln',
    description:
      'Sina Hajianmanesh, C#/.NET-Softwareentwickler in Köln. ASP.NET Core, Web-APIs, PostgreSQL, SQL Server und Docker. Projekte und Berufserfahrung im Überblick.',
    jobTitle: 'C# / .NET Softwareentwickler',
    projectsTitle: 'C# & ASP.NET Core Projekte | Sina Hajianmanesh',
    projectsDescription:
      'Softwareprojekte von Sina Hajianmanesh: eine mehrsprachige ASP.NET-Core-Lernplattform mit PostgreSQL, Docker und rollenbasierten Zugriffsrechten.',
    homeLabel: 'Profil',
    projectsLabel: 'Projekte',
    resumeTitle: 'Lebenslauf | Sina Hajianmanesh, .NET Entwickler',
    resumeDescription:
      'Lebenslauf von Sina Hajianmanesh, C#/.NET-Softwareentwickler: Berufserfahrung, Projekte, Ausbildung und Kenntnisse. Online ansehen, drucken oder als PDF herunterladen.',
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
    booksTitle: 'کتاب\u200cهای موردعلاقه | سینا حاجیان\u200cمنش',
    booksDescription: 'کتاب\u200cهایی که خوانده\u200cام و دوست داشته\u200cام.',
    homeTitle: 'سینا حاجیان‌منش | توسعه‌دهنده دات‌نت در کلن',
    description:
      'سینا حاجیان‌منش، مهندس نرم‌افزار C# و دات‌نت در کلن آلمان. توسعه وب با ASP.NET Core، API، PostgreSQL، SQL Server و Docker. پروژه‌ها و سوابق کاری.',
    jobTitle: 'مهندس نرم‌افزار C# و دات‌نت',
    projectsTitle: 'پروژه‌های C# و ASP.NET Core | سینا حاجیان‌منش',
    projectsDescription:
      'پروژه‌های نرم‌افزاری سینا حاجیان‌منش، از جمله پلتفرم آموزشی چندزبانه با ASP.NET Core، PostgreSQL، Docker و دسترسی مبتنی بر نقش.',
    homeLabel: 'معرفی',
    projectsLabel: 'پروژه‌ها',
    resumeTitle: 'رزومه | سینا حاجیان‌منش، توسعه‌دهنده دات‌نت',
    resumeDescription:
      'رزومه سینا حاجیان‌منش، مهندس نرم‌افزار C# و دات‌نت: سوابق کاری، پروژه‌ها، تحصیلات و مهارت‌ها. مشاهده آنلاین، چاپ یا دانلود PDF.',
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
