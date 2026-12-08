import { queryOptions } from '@tanstack/react-query';
import { get, getOptional } from './client';
import type {
  FavoriteBook,
  Profile,
  Skill,
  Project,
  ProjectSummary,
  WorkExperience,
  Research,
  Education,
  Certification,
  SpokenLanguage,
  Contact,
  SupportedLanguage,
  CustomSection,
  CustomSectionDetails,
} from '../types/contracts';

const localized = <T>(key: string, path: string, lang: string) =>
  queryOptions({
    queryKey: [key, lang],
    queryFn: ({ signal }) => get<T>(path, signal, lang),
  });

export const portfolio = {
  books: (lang: string) => localized<FavoriteBook[]>('favorite-books', '/favorite-books', lang),
  profile: (lang: string) =>
    queryOptions({
      queryKey: ['profile', lang],
      queryFn: ({ signal }) => getOptional<Profile>('/profile/', signal, lang),
    }),
  projects: (lang: string) => localized<ProjectSummary[]>('projects', '/projects/', lang),
  project: (id: number, lang: string) =>
    queryOptions({
      queryKey: ['project', id, lang],
      queryFn: ({ signal }) => getOptional<Project>(`/projects/${id}`, signal, lang),
    }),
  skills: (lang: string) => localized<Skill[]>('skills', '/skills', lang),
  experience: (lang: string) =>
    localized<WorkExperience[]>('experience', '/work-experiences', lang),
  research: (lang: string) => localized<Research[]>('research', '/researches', lang),
  education: (lang: string) => localized<Education[]>('education', '/educations', lang),
  certifications: (lang: string) =>
    localized<Certification[]>('certifications', '/certifications', lang),
  sections: (lang: string) => localized<CustomSection[]>('sections', '/custom-sections/', lang),
  section: (slug: string, lang: string) =>
    queryOptions({
      queryKey: ['section', slug, lang],
      queryFn: ({ signal }) =>
        getOptional<CustomSectionDetails>(
          `/custom-sections/${encodeURIComponent(slug)}`,
          signal,
          lang,
        ),
    }),
  languages: () =>
    queryOptions({
      queryKey: ['spoken-languages'],
      queryFn: ({ signal }) => get<SpokenLanguage[]>('/languages', signal),
    }),
  contacts: () =>
    queryOptions({
      queryKey: ['contacts'],
      queryFn: ({ signal }) => get<Contact[]>('/contacts', signal),
    }),
  supportedLanguages: () =>
    queryOptions({
      queryKey: ['supported-languages'],
      queryFn: ({ signal }) => get<SupportedLanguage[]>('/supported-languages', signal),
    }),
};
