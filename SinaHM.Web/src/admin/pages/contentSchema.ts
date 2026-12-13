import type {
  AdminDto,
  SaveCertificationRequest,
  SaveResearchRequest,
  SaveFavoriteBookRequest,
  SaveLanguageRequest,
  SaveCustomSectionRequest,
  SaveCustomSectionItemRequest,
  SaveSupportedLanguageRequest,
  SaveProfileRequest,
  SaveProjectRequest,
  SaveSkillRequest,
  SaveWorkExperienceRequest,
  SaveEducationRequest,
} from '../contracts';
import { createAdminResource } from '../api/resources';

export type FieldValue = string | number | boolean | null | string[] | number[];
export type Translation = { langCode: string } & Record<string, FieldValue>;
export interface ContentSave {
  displayOrder: number;
  isVisible: boolean;
  translations: Translation[];
  [key: string]: FieldValue | Translation[];
}
export type ContentRow = AdminDto<ContentSave>;
export interface ContentField {
  name: string;
  label: string;
  kind?: 'text' | 'long' | 'lines' | 'date' | 'year' | 'boolean' | 'skills' | 'parent' | 'section';
  options?: string[];
  required?: boolean;
  nullable?: boolean;
}
export interface ContentSection {
  path: string;
  label: string;
  singular: string;
  fields: ContentField[];
  translated: ContentField[];
  defaults: ContentSave;
  resource: ReturnType<typeof createAdminResource<ContentRow, ContentSave>>;
}
const field = (
  name: string,
  label: string,
  extra: Omit<ContentField, 'name' | 'label'> = {},
): ContentField => ({ name, label, ...extra });
const text = (name: string, label: string, required = false) => field(name, label, { required });
const long = (name: string, label: string) => field(name, label, { kind: 'long' });
const lines = (name: string, label: string) => field(name, label, { kind: 'lines' });
const nullable = (name: string, label: string) => field(name, label, { nullable: true });
const date = (name: string, label: string, required = false) =>
  field(name, label, { kind: 'date', nullable: !required, required });
const skill = (name: string, label: string) => field(name, label, { kind: 'skills' });

// `satisfies` checks the defaults against the C# save contracts mirrored in contracts.ts.
const profile = {
  firstName: '',
  lastName: '',
  displayName: null,
  isAvailable: false,
  photoUrl: null,
  displayOrder: 0,
  isVisible: true,
  translations: [],
} satisfies SaveProfileRequest;
const project = {
  technologySkillIds: [],
  architectureSkillIds: [],
  androidUrl: null,
  iosUrl: null,
  gitHubUrl: null,
  demoUrl: null,
  websiteUrl: null,
  coverImageUrl: null,
  images: [],
  startDate: null,
  endDate: null,
  status: 'Planned',
  type: 'Personal',
  isFeatured: false,
  displayOrder: 0,
  isVisible: true,
  translations: [],
} satisfies SaveProjectRequest;
const skillDefaults = {
  parentId: null,
  level: null,
  iconUrl: null,
  displayOrder: 0,
  isVisible: true,
  translations: [],
} satisfies SaveSkillRequest;
const work = {
  companyName: '',
  startDate: '',
  endDate: null,
  companyLogoUrl: null,
  companyWebsite: null,
  skillIds: [],
  displayOrder: 0,
  isVisible: true,
  translations: [],
} satisfies SaveWorkExperienceRequest;
const education = {
  startDate: new Date().getFullYear(),
  endDate: null,
  grade: null,
  instituteLogoUrl: null,
  displayOrder: 0,
  isVisible: true,
  translations: [],
} satisfies SaveEducationRequest;

function section(
  path: string,
  label: string,
  singular: string,
  defaults: ContentSave,
  fields: ContentField[],
  translated: ContentField[] = [],
): ContentSection {
  const resource = createAdminResource<ContentRow, ContentSave>(path);
  // Untranslated resources share the editor's empty translations array internally only.
  const normalize = (row: ContentRow): ContentRow => ({
    ...row,
    translations: row.translations ?? [],
  });
  const payload = (values: ContentSave) =>
    Object.fromEntries(
      Object.entries(values).filter(([key]) => translated.length > 0 || key !== 'translations'),
    ) as ContentSave;
  return {
    path,
    label,
    singular,
    defaults,
    fields,
    translated,
    resource: {
      ...resource,
      list: async (signal) => (await resource.list(signal)).map(normalize),
      get: async (id, signal) => normalize(await resource.get(id, signal)),
      create: (values) => resource.create(payload(values)),
      update: (id, values) => resource.update(id, payload(values)),
    },
  };
}
export const contentSections = [
  section(
    'profiles',
    'Profile',
    'profile',
    profile,
    [
      text('firstName', 'First name', true),
      text('lastName', 'Last name', true),
      nullable('displayName', 'Display name'),
      nullable('photoUrl', 'Photo URL'),
      field('isAvailable', 'Available for work', { kind: 'boolean' }),
    ],
    [
      text('title', 'Title', true),
      long('description', 'Description'),
      long('aboutMe', 'About me'),
      text('location', 'Location'),
      lines('hobbies', 'Hobbies'),
      nullable('resumeUrl', 'Resume URL'),
    ],
  ),
  section(
    'projects',
    'Projects',
    'project',
    project,
    [
      field('status', 'Status', { options: ['Planned', 'InProgress', 'Completed', 'Archived'] }),
      field('type', 'Type', {
        options: ['Personal', 'Commercial', 'Academic', 'OpenSource', 'Freelance'],
      }),
      field('isFeatured', 'Featured project', { kind: 'boolean' }),
      date('startDate', 'Start date'),
      date('endDate', 'End date'),
      nullable('androidUrl', 'Android URL'),
      nullable('iosUrl', 'iOS URL'),
      nullable('gitHubUrl', 'GitHub URL'),
      nullable('demoUrl', 'Demo URL'),
      nullable('websiteUrl', 'Website URL'),
      nullable('coverImageUrl', 'Cover image URL'),
      lines('images', 'Image URLs'),
      skill('technologySkillIds', 'Technology skills'),
      skill('architectureSkillIds', 'Architecture skills'),
    ],
    [
      text('name', 'Name', true),
      long('shortDescription', 'Short description'),
      long('description', 'Description'),
      long('overview', 'Overview'),
      field('myResponsibilities', 'My responsibilities', { kind: 'long', nullable: true }),
    ],
  ),
  section(
    'skills',
    'Skills',
    'skill',
    skillDefaults,
    [
      field('parentId', 'Parent skill / category', { kind: 'parent', nullable: true }),
      field('level', 'Level', {
        nullable: true,
        options: ['Beginner', 'Elementary', 'Intermediate', 'Advanced', 'Expert'],
      }),
      nullable('iconUrl', 'Icon URL'),
    ],
    [text('name', 'Name', true), long('description', 'Description')],
  ),
  section(
    'work-experiences',
    'Work experience',
    'work experience',
    work,
    [
      text('companyName', 'Company name', true),
      date('startDate', 'Start date', true),
      date('endDate', 'End date'),
      nullable('companyLogoUrl', 'Company logo URL'),
      nullable('companyWebsite', 'Company website'),
      skill('skillIds', 'Skills'),
    ],
    [
      text('jobTitle', 'Job title', true),
      text('location', 'Location'),
      long('description', 'Description'),
      lines('responsibilities', 'Responsibilities'),
      lines('achievements', 'Achievements'),
    ],
  ),
  section(
    'educations',
    'Education',
    'education',
    education,
    [
      field('startDate', 'Start year', { kind: 'year', required: true }),
      field('endDate', 'End year', { kind: 'year', nullable: true }),
      nullable('grade', 'Grade'),
      nullable('instituteLogoUrl', 'Institute logo URL'),
    ],
    [
      text('instituteName', 'Institute name', true),
      text('degreeName', 'Degree name', true),
      text('fieldOfStudy', 'Field of study'),
      field('description', 'Description', { kind: 'long', nullable: true }),
    ],
  ),
  section(
    'certifications',
    'Certifications',
    'certification',
    {
      institute: '',
      level: null,
      issueDate: null,
      expirationDate: null,
      credentialId: null,
      credentialUrl: null,
      imageUrl: null,
      displayOrder: 0,
      isVisible: true,
      translations: [],
    } satisfies SaveCertificationRequest,
    [
      text('institute', 'Institute', true),
      nullable('level', 'Level'),
      date('issueDate', 'Issue date'),
      date('expirationDate', 'Expiration date'),
      nullable('credentialId', 'Credential ID'),
      nullable('credentialUrl', 'Credential URL'),
      nullable('imageUrl', 'Image URL'),
    ],
    [
      text('name', 'Name', true),
      field('description', 'Description', { kind: 'long', nullable: true }),
    ],
  ),
  section(
    'researches',
    'Research',
    'research',
    {
      authors: [],
      publisher: null,
      conferenceName: null,
      doi: null,
      publicationUrl: null,
      gitHubUrl: null,
      publicationDate: null,
      status: 'InProgress',
      displayOrder: 0,
      isVisible: true,
      translations: [],
    } satisfies SaveResearchRequest,
    [
      lines('authors', 'Authors'),
      nullable('publisher', 'Publisher'),
      nullable('conferenceName', 'Conference name'),
      nullable('doi', 'DOI'),
      nullable('publicationUrl', 'Publication URL'),
      nullable('gitHubUrl', 'GitHub URL'),
      date('publicationDate', 'Publication date'),
      field('status', 'Status', {
        options: ['InProgress', 'Submitted', 'UnderReview', 'Accepted', 'Published'],
      }),
    ],
    [text('title', 'Title', true), long('abstract', 'Abstract'), lines('keywords', 'Keywords')],
  ),
  section(
    'favorite-books',
    'Favorite books',
    'favorite book',
    {
      coverImageUrl: '',
      author: null,
      displayOrder: 0,
      isVisible: true,
      translations: [],
    } satisfies SaveFavoriteBookRequest,
    [text('coverImageUrl', 'Cover image URL', true), nullable('author', 'Author')],
    [text('title', 'Title', true), long('notes', 'Notes')],
  ),
  section(
    'languages',
    'Spoken languages',
    'spoken language',
    {
      ...({
        name: '',
        level: 'A1',
        certificate: null,
        displayOrder: 0,
        isVisible: true,
      } satisfies SaveLanguageRequest),
      translations: [],
    },
    [
      text('name', 'Name', true),
      field('level', 'Proficiency', { options: ['A1', 'A2', 'B1', 'B2', 'C1', 'C2', 'Native'] }),
      nullable('certificate', 'Certificate'),
    ],
  ),
  section(
    'custom-sections',
    'Custom sections',
    'custom section',
    {
      slug: '',
      iconUrl: null,
      coverImageUrl: null,
      images: [],
      externalUrl: null,
      showInDock: false,
      displayOrder: 0,
      isVisible: true,
      translations: [],
    } satisfies SaveCustomSectionRequest,
    [
      text('slug', 'Slug', true),
      nullable('iconUrl', 'Icon URL'),
      nullable('coverImageUrl', 'Cover image URL'),
      lines('images', 'Image URLs'),
      nullable('externalUrl', 'External URL'),
      field('showInDock', 'Show in navigation', { kind: 'boolean' }),
    ],
    [
      text('name', 'Name', true),
      long('shortDescription', 'Short description'),
      long('description', 'Description'),
    ],
  ),
  section(
    'custom-section-items',
    'Custom section items',
    'custom section item',
    {
      customSectionId: 0,
      imageUrl: null,
      link: null,
      displayOrder: 0,
      isVisible: true,
      translations: [],
    } satisfies SaveCustomSectionItemRequest,
    [
      field('customSectionId', 'Custom section', { kind: 'section', required: true }),
      nullable('imageUrl', 'Image URL'),
      nullable('link', 'Link'),
    ],
    [text('title', 'Title', true), long('description', 'Description')],
  ),
  section(
    'supported-languages',
    'Site languages',
    'site language',
    {
      ...({
        code: '',
        name: '',
        nativeName: '',
        isDefault: false,
        isEnabled: true,
        isRtl: false,
        displayOrder: 0,
        isVisible: true,
      } satisfies SaveSupportedLanguageRequest),
      translations: [],
    },
    [
      text('code', 'Language code', true),
      text('name', 'Name', true),
      text('nativeName', 'Native name'),
      field('isDefault', 'Default language', { kind: 'boolean' }),
      field('isEnabled', 'Enabled for visitors', { kind: 'boolean' }),
      field('isRtl', 'Right-to-left content language', { kind: 'boolean' }),
    ],
  ),
];
export const customSectionsResource = contentSections.find(
  (s) => s.path === 'custom-sections',
)!.resource;
export const skillsResource = contentSections.find((s) => s.path === 'skills')!.resource;
export function contentName(row: ContentRow): string {
  const t = row.translations?.find((t) => t.langCode === 'en') ?? row.translations?.[0];
  return String(
    row.displayName ||
      [row.firstName, row.lastName].filter(Boolean).join(' ') ||
      row.companyName ||
      row.name ||
      t?.name ||
      t?.instituteName ||
      t?.title ||
      row.slug ||
      `Record ${row.id}`,
  );
}
export function emptyTranslation(section: ContentSection, langCode: string): Translation {
  return {
    langCode,
    ...Object.fromEntries(
      section.translated.map((f) => [f.name, f.kind === 'lines' ? [] : f.nullable ? null : '']),
    ),
  };
}
