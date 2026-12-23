/**
 * Admin API contracts (Contracts/* in the backend). Every admin read is the entity's save request
 * plus its `id`, so a response sent back to PUT unchanged changes nothing.
 */

export interface SortableRequest {
  displayOrder: number;
  isVisible: boolean;
}

export type AdminDto<TSave> = TSave & { id: number };

/** Contacts/SaveContactRequest.cs. `type` is a ContactType name. */
export interface SaveContactRequest extends SortableRequest {
  type: string;
  value: string;
  url: string | null;
}
export type ContactAdmin = AdminDto<SaveContactRequest>;

/** Domain/Enums/ContactType.cs */
export const contactTypes = [
  'Email',
  'Phone',
  'LinkedIn',
  'GitHub',
  'Instagram',
  'Website',
  'ORCID',
  'Other',
] as const;

/** Apps/AppContracts.cs. Version codes are whole numbers; latest must be at least minimum supported. */
export interface SaveAppRequest {
  name: string;
  platform: string;
  appIdentifier: string;
  latestVersionCode: number;
  minimumSupportedVersionCode: number;
  updateMessage: string;
  storeUrl: string;
}
export type AppAdmin = AdminDto<SaveAppRequest>;

/** Domain/Enums/AppPlatform.cs */
export const appPlatforms = ['Android', 'iOS'] as const;

export interface LoginRequest {
  userName: string;
  password: string;
}

export interface LoginResponse {
  accessToken: string;
  /** ISO date-time. */
  expiresAt: string;
  userName: string;
}

export interface CreatedResponse {
  id: number;
}

/** ASP.NET Core ProblemDetails; `errors` (field → messages) only on validation failures. */
export interface ProblemDetails {
  title?: string;
  detail?: string;
  status?: number;
  errors?: Record<string, string[]>;
}

// Content management save contracts mirror the backend.
export interface SaveProfileRequest extends SortableRequest {
  firstName: string;
  lastName: string;
  displayName: string | null;
  isAvailable: boolean;
  photoUrl: string | null;
  translations: ProfileTranslationRequest[];
}
export interface ProfileTranslationRequest {
  langCode: string;
  title: string;
  description: string;
  aboutMe: string;
  location: string;
  hobbies: string[];
  resumeUrl: string | null;
}
export interface SaveProjectRequest extends SortableRequest {
  technologySkillIds: number[];
  architectureSkillIds: number[];
  androidUrl: string | null;
  iosUrl: string | null;
  gitHubUrl: string | null;
  demoUrl: string | null;
  websiteUrl: string | null;
  coverImageUrl: string | null;
  images: string[];
  startDate: string | null;
  endDate: string | null;
  status: string;
  type: string;
  isFeatured: boolean;
  translations: ProjectTranslationRequest[];
}
export interface ProjectTranslationRequest {
  langCode: string;
  name: string;
  shortDescription: string;
  description: string;
  overview: string;
  myResponsibilities: string | null;
}
export interface SaveSkillRequest extends SortableRequest {
  parentId: number | null;
  level: string | null;
  iconUrl: string | null;
  translations: SkillTranslationRequest[];
}
export interface SkillTranslationRequest {
  langCode: string;
  name: string;
  description: string;
}
export interface SaveWorkExperienceRequest extends SortableRequest {
  companyName: string;
  startDate: string;
  endDate: string | null;
  companyLogoUrl: string | null;
  companyWebsite: string | null;
  skillIds: number[];
  translations: WorkExperienceTranslationRequest[];
}
export interface WorkExperienceTranslationRequest {
  langCode: string;
  jobTitle: string;
  location: string;
  description: string;
  responsibilities: string[];
  achievements: string[];
}
export interface SaveEducationRequest extends SortableRequest {
  startDate: number;
  endDate: number | null;
  grade: string | null;
  instituteLogoUrl: string | null;
  translations: EducationTranslationRequest[];
}
export interface EducationTranslationRequest {
  langCode: string;
  instituteName: string;
  degreeName: string;
  fieldOfStudy: string;
  description: string | null;
}

// Additional content and settings contracts.
export interface SaveCertificationRequest extends SortableRequest {
  institute: string;
  level: string | null;
  issueDate: string | null;
  expirationDate: string | null;
  credentialId: string | null;
  credentialUrl: string | null;
  imageUrl: string | null;
  translations: CertificationTranslationRequest[];
}
export interface CertificationTranslationRequest {
  langCode: string;
  name: string;
  description: string | null;
}
export interface SaveResearchRequest extends SortableRequest {
  authors: string[];
  publisher: string | null;
  conferenceName: string | null;
  doi: string | null;
  publicationUrl: string | null;
  gitHubUrl: string | null;
  publicationDate: string | null;
  status: string;
  translations: ResearchTranslationRequest[];
}
export interface ResearchTranslationRequest {
  langCode: string;
  title: string;
  abstract: string;
  keywords: string[];
}
export interface SaveFavoriteBookRequest extends SortableRequest {
  coverImageUrl: string;
  author: string | null;
  translations: FavoriteBookTranslationRequest[];
}
export interface FavoriteBookTranslationRequest {
  langCode: string;
  title: string;
  notes: string;
}
export interface SaveLanguageRequest extends SortableRequest {
  name: string;
  level: string;
  certificate: string | null;
}
export interface SaveCustomSectionRequest extends SortableRequest {
  slug: string;
  iconUrl: string | null;
  coverImageUrl: string | null;
  images: string[];
  externalUrl: string | null;
  showInDock: boolean;
  translations: CustomSectionTranslationRequest[];
}
export interface CustomSectionTranslationRequest {
  langCode: string;
  name: string;
  shortDescription: string;
  description: string;
}
export interface SaveCustomSectionItemRequest extends SortableRequest {
  customSectionId: number;
  imageUrl: string | null;
  link: string | null;
  translations: CustomSectionItemTranslationRequest[];
}
export interface CustomSectionItemTranslationRequest {
  langCode: string;
  title: string;
  description: string;
}
export interface SaveSupportedLanguageRequest extends SortableRequest {
  code: string;
  name: string;
  nativeName: string;
  isDefault: boolean;
  isEnabled: boolean;
  isRtl: boolean;
}

export interface UserAdmin {
  id: number;
  userName: string;
}
export interface CreateUserRequest {
  userName: string;
  password: string;
}
export interface ChangePasswordRequest {
  currentPassword: string;
  newPassword: string;
}
