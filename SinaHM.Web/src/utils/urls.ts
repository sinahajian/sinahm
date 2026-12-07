import { apiBase } from '../services/config';

export function safeUrl(
  value?: string | null,
  kind: 'web' | 'contact' = 'web',
): string | undefined {
  if (!value?.trim()) return undefined;
  try {
    const url = new URL(value.trim(), new URL(apiBase, window.location.origin).origin);
    const allowed =
      kind === 'contact' ? ['https:', 'http:', 'mailto:', 'tel:'] : ['https:', 'http:'];
    return allowed.includes(url.protocol) ? url.href : undefined;
  } catch {
    return undefined;
  }
}
