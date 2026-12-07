export function readPreference(key: string): string | null {
  try {
    return localStorage.getItem(`sinahm-${key}`);
  } catch {
    return null;
  }
}
export function savePreference(key: string, value: string) {
  try {
    localStorage.setItem(`sinahm-${key}`, value);
  } catch {
    /* Preferences still work for this session. */
  }
}
