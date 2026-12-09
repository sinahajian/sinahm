import { useEffect } from 'react';
import { useLocation } from 'react-router';

export function RouteEffects() {
  const { pathname, hash } = useLocation();
  useEffect(() => {
    if (!hash) window.scrollTo({ top: 0, behavior: 'instant' });
    const findTarget = () => {
      let id: string;
      try {
        id = decodeURIComponent(hash.slice(1));
      } catch {
        return false;
      }
      const target = hash
        ? document.getElementById(id)
        : document.querySelector<HTMLElement>('main h1');
      if (!target) return false;
      target.setAttribute('tabindex', '-1');
      target.focus({ preventScroll: true });
      if (hash) target.scrollIntoView({ behavior: 'instant' });
      return true;
    };
    if (findTarget()) return;
    const observer = new MutationObserver(() => {
      if (findTarget()) observer.disconnect();
    });
    observer.observe(document.getElementById('main')!, { childList: true, subtree: true });
    const timeout = window.setTimeout(() => observer.disconnect(), 5000);
    return () => {
      observer.disconnect();
      clearTimeout(timeout);
    };
  }, [pathname, hash]);
  return null;
}
