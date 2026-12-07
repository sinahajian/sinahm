import { describe, expect, it } from 'vitest';
import { experienceYears } from '../src/utils/metrics';
import type { WorkExperience } from '../src/types/contracts';

const job = (startDate: string, endDate: string | null): WorkExperience => ({
  id: 1,
  startDate,
  endDate,
  isCurrent: !endDate,
  companyName: 'Test fixture',
  jobTitle: '',
  location: '',
  description: '',
  responsibilities: [],
  achievements: [],
  companyLogoUrl: null,
  companyWebsite: null,
  skills: [],
});

describe('recorded experience', () => {
  it('does not count concurrent roles twice', () => {
    const jobs = [job('2020-01-01', '2022-01-01'), job('2021-01-01', '2023-01-01')];
    expect(experienceYears(jobs, new Date('2024-01-01'))).toBe(3);
  });
  it('excludes gaps between roles', () => {
    const jobs = [job('2020-01-01', '2021-01-01'), job('2023-01-01', '2024-01-01')];
    expect(experienceYears(jobs, new Date('2024-01-01'))).toBe(2);
  });
  it('ends a current role at today and never counts future experience', () => {
    expect(experienceYears([job('2020-01-01', null)], new Date('2022-01-01'))).toBe(2);
    expect(experienceYears([job('2030-01-01', null)], new Date('2022-01-01'))).toBeNull();
  });
  it('does not invent a value for empty or invalid history', () => {
    expect(experienceYears([])).toBeNull();
    expect(experienceYears([job('invalid', '2022-01-01')])).toBeNull();
  });
});
