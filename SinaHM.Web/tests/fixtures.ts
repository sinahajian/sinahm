// Test-only content. Never imported by src or included in the production bundle.
import type {
  Profile,
  Project,
  ProjectSummary,
  SupportedLanguage,
  CustomSectionDetails,
} from '../src/types/contracts';

export const profileFixture: Profile = {
  firstName: 'Test',
  lastName: 'Engineer',
  fullName: 'Test Engineer',
  title: 'Test developer',
  description: 'Profile description from the test API.',
  aboutMe: 'A biography from the test API.',
  location: 'Test location',
  hobbies: ['Reading'],
  photoUrl: null,
  resumeUrl: '/test-cv.pdf',
  isAvailable: true,
};
export const projectFixture: Project = {
  id: 7,
  name: 'Test project',
  shortDescription: 'A project used only in automated tests.',
  type: 'OpenSource',
  status: 'Completed',
  isFeatured: true,
  coverImageUrl: null,
  description: 'The detailed description.',
  overview: 'The project overview.',
  myResponsibilities: 'The recorded contribution.',
  gitHubUrl: 'https://example.test/repository',
  demoUrl: null,
  websiteUrl: null,
  images: [],
  startDate: '2024-01-01',
  endDate: '2024-03-01',
  technologySkills: [{ id: 1, name: 'C#', iconUrl: null, level: 'Advanced' }],
  architectureSkills: [{ id: 2, name: 'Layered architecture', iconUrl: null, level: null }],
};
export const secondProjectFixture: ProjectSummary = {
  id: 8,
  name: 'Another test project',
  shortDescription: 'Different category for filtering.',
  type: 'Academic',
  status: 'InProgress',
  isFeatured: false,
  coverImageUrl: null,
  gitHubUrl: null,
  demoUrl: null,
  technologySkills: [],
  architectureSkills: [],
};
export const languagesFixture: SupportedLanguage[] = [
  { code: 'en', name: 'English', nativeName: 'English', isDefault: true, isRtl: false },
  { code: 'de', name: 'German', nativeName: 'Deutsch', isDefault: false, isRtl: false },
  { code: 'fa', name: 'Persian', nativeName: 'فارسی', isDefault: false, isRtl: true },
];
export const sectionFixture: CustomSectionDetails = {
  id: 3,
  slug: 'test-section',
  name: 'Test section',
  shortDescription: 'A backend-defined section.',
  description: 'Content for the custom section.',
  iconUrl: null,
  coverImageUrl: null,
  externalUrl: null,
  images: [],
  items: [
    { id: 4, title: 'Test item', description: 'Published item text.', imageUrl: null, link: null },
  ],
};
