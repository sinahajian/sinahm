import type { WorkExperience } from '../types/contracts';

/** Union of recorded employment intervals. Overlapping roles never count twice. */
export function experienceYears(jobs: WorkExperience[], today = new Date()): number | null {
  const endOfToday = Date.UTC(today.getUTCFullYear(), today.getUTCMonth(), today.getUTCDate());
  const intervals = jobs
    .map(
      (job) =>
        [
          Date.parse(job.startDate),
          job.endDate ? Math.min(Date.parse(job.endDate), endOfToday) : endOfToday,
        ] as const,
    )
    .filter(([start, end]) => Number.isFinite(start) && Number.isFinite(end) && end >= start)
    .sort((a, b) => a[0] - b[0]);
  if (!intervals.length) return null;
  let total = 0;
  let start = intervals[0]![0];
  let end = intervals[0]![1];
  for (const [nextStart, nextEnd] of intervals.slice(1)) {
    if (nextStart <= end) end = Math.max(end, nextEnd);
    else {
      total += end - start;
      start = nextStart;
      end = nextEnd;
    }
  }
  return Math.floor(((total + end - start) / (365.2425 * 86400000)) * 10) / 10;
}
