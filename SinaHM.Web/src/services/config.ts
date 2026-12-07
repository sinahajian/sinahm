const configuredBase = import.meta.env.VITE_API_BASE_URL as string | undefined;
export const apiBase = (configuredBase || '/api').replace(/\/+$/, '');
