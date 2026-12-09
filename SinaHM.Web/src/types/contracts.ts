// Mirrors the public camelCase JSON responses in ../Contracts. Dates are ISO DateOnly strings.
export interface Profile {
  firstName: string;
  lastName: string;
  fullName: string;
  displayName?: string | null;
  title: string;
  description: string;
  aboutMe: string;
  location: string;
  hobbies: string[];
  photoUrl: string | null;
  resumeUrl: string | null;
  isAvailable: boolean;
}
export interface SkillSummary {
  id: number;
  name: string;
  iconUrl: string | null;
  level: string | null;
}
export interface Skill extends SkillSummary {
  description: string;
  children: Skill[];
}
export interface ProjectSummary {
  id: number;
  name: string;
  shortDescription: string;
  coverImageUrl: string | null;
  type: string;
  status: string;
  isFeatured: boolean;
  androidUrl?: string | null;
  iosUrl?: string | null;
  websiteUrl?: string | null;
  gitHubUrl: string | null;
  demoUrl: string | null;
  technologySkills: SkillSummary[];
  architectureSkills: SkillSummary[];
}
export interface Project extends ProjectSummary {
  description: string;
  overview: string;
  myResponsibilities: string | null;
  images: string[];
  startDate: string | null;
  endDate: string | null;
}
export interface WorkExperience {
  id: number;
  companyName: string;
  jobTitle: string;
  location: string;
  description: string;
  responsibilities: string[];
  achievements: string[];
  startDate: string;
  endDate: string | null;
  isCurrent: boolean;
  companyLogoUrl: string | null;
  companyWebsite: string | null;
  skills: SkillSummary[];
}
export interface Research {
  id: number;
  title: string;
  abstract: string;
  keywords: string[];
  authors: string[];
  publisher: string | null;
  conferenceName: string | null;
  doi: string | null;
  publicationUrl: string | null;
  gitHubUrl: string | null;
  publicationDate: string | null;
  status: string;
}
export interface Education {
  id: number;
  instituteName: string;
  degreeName: string;
  fieldOfStudy: string;
  description: string | null;
  startDate: number;
  endDate: number | null;
  grade: string | null;
  instituteLogoUrl: string | null;
}
export interface Certification {
  id: number;
  name: string;
  description: string | null;
  institute: string;
  level: string | null;
  issueDate: string | null;
  expirationDate: string | null;
  isExpired: boolean;
  credentialId: string | null;
  credentialUrl: string | null;
  imageUrl: string | null;
}
export interface SpokenLanguage {
  id: number;
  name: string;
  level: string;
  certificate: string | null;
}
export interface Contact {
  id: number;
  type: string;
  value: string;
  url: string | null;
}
export interface SupportedLanguage {
  code: string;
  name: string;
  nativeName: string;
  isDefault: boolean;
  isRtl: boolean;
}
export interface CustomSection {
  id: number;
  slug: string;
  name: string;
  shortDescription: string;
  iconUrl: string | null;
  coverImageUrl: string | null;
  externalUrl: string | null;
  showInDock: boolean;
}
export interface CustomSectionDetails extends Omit<CustomSection, 'showInDock'> {
  description: string;
  images: string[];
  items: {
    id: number;
    title: string;
    description: string;
    imageUrl: string | null;
    link: string | null;
  }[];
}

export interface FavoriteBook {
  id: number;
  title: string;
  notes: string;
  author: string | null;
  coverImageUrl: string;
}
