import { useQuery } from '@tanstack/react-query';
import { portfolio } from '../services/portfolio';
import { useLocale } from '../i18n/LocaleProvider';
import type { PersonFacts } from '../seo/metadata';

export function useProfile() {
  const { contentLanguage, contentReady } = useLocale();
  return useQuery({ ...portfolio.profile(contentLanguage), enabled: contentReady });
}
export function useProjects() {
  const { contentLanguage, contentReady } = useLocale();
  return useQuery({ ...portfolio.projects(contentLanguage), enabled: contentReady });
}
export function useProject(id: number, enabled = true) {
  const { contentLanguage, contentReady } = useLocale();
  return useQuery({
    ...portfolio.project(id, contentLanguage),
    enabled: contentReady && enabled && Number.isSafeInteger(id) && id > 0,
  });
}
export function useSkills() {
  const { contentLanguage, contentReady } = useLocale();
  return useQuery({ ...portfolio.skills(contentLanguage), enabled: contentReady });
}
export function useExperience() {
  const { contentLanguage, contentReady } = useLocale();
  return useQuery({ ...portfolio.experience(contentLanguage), enabled: contentReady });
}
export function useResearch() {
  const { contentLanguage, contentReady } = useLocale();
  return useQuery({ ...portfolio.research(contentLanguage), enabled: contentReady });
}
export function useEducation() {
  const { contentLanguage, contentReady } = useLocale();
  return useQuery({ ...portfolio.education(contentLanguage), enabled: contentReady });
}
export function useCertifications() {
  const { contentLanguage, contentReady } = useLocale();
  return useQuery({ ...portfolio.certifications(contentLanguage), enabled: contentReady });
}
export function useSections() {
  const { contentLanguage, contentReady } = useLocale();
  return useQuery({ ...portfolio.sections(contentLanguage), enabled: contentReady });
}
export function useCustomSection(slug: string) {
  const { contentLanguage, contentReady } = useLocale();
  return useQuery({
    ...portfolio.section(slug, contentLanguage),
    enabled: contentReady && Boolean(slug),
  });
}
export const useContacts = () => useQuery(portfolio.contacts());
export const useSpokenLanguages = () => useQuery(portfolio.languages());

export function useFavoriteBooks() {
  const { contentLanguage, contentReady } = useLocale();
  return useQuery({ ...portfolio.books(contentLanguage), enabled: contentReady });
}

/** Résumé facts for the Person structured data (same as the build-time pages, so nothing is lost after JavaScript runs). */
export function usePersonFacts(): PersonFacts {
  return {
    experience: useExperience().data,
    education: useEducation().data,
    certifications: useCertifications().data,
    contacts: useContacts().data,
  };
}
