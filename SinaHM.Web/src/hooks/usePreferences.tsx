import { createContext, useContext, useEffect, useState, type ReactNode } from 'react';
import { readPreference, savePreference } from '../utils/storage';

const PreferencesContext = createContext<{
  theme: 'dark' | 'light';
  toggleTheme: () => void;
  lightweight: boolean;
  toggleLightweight: () => void;
  reducedMotion: boolean;
} | null>(null);

export function PreferencesProvider({ children }: { children: ReactNode }) {
  const [theme, setTheme] = useState<'dark' | 'light'>(() =>
    readPreference('theme') === 'light' ? 'light' : 'dark',
  );
  const [lightweight, setLightweight] = useState(() => readPreference('lightweight') === 'true');
  const [reducedMotion, setReducedMotion] = useState(
    () => matchMedia('(prefers-reduced-motion: reduce)').matches,
  );
  useEffect(() => {
    const media = matchMedia('(prefers-reduced-motion: reduce)');
    const change = () => setReducedMotion(media.matches);
    media.addEventListener('change', change);
    return () => media.removeEventListener('change', change);
  }, []);
  useEffect(() => {
    document.documentElement.dataset.theme = theme;
    document
      .querySelector('meta[name="theme-color"]')
      ?.setAttribute('content', theme === 'dark' ? '#101114' : '#F6F7F9');
    savePreference('theme', theme);
  }, [theme]);
  useEffect(() => {
    document.documentElement.dataset.lightweight = String(lightweight);
    savePreference('lightweight', String(lightweight));
  }, [lightweight]);
  return (
    <PreferencesContext.Provider
      value={{
        theme,
        toggleTheme: () => setTheme((value) => (value === 'dark' ? 'light' : 'dark')),
        lightweight,
        toggleLightweight: () => setLightweight((value) => !value),
        reducedMotion,
      }}
    >
      {children}
    </PreferencesContext.Provider>
  );
}

export function usePreferences() {
  const value = useContext(PreferencesContext);
  if (!value) throw new Error('PreferencesProvider is required');
  return value;
}
