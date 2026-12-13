import { defineConfig, loadEnv } from 'vite';
import react from '@vitejs/plugin-react';
import tailwindcss from '@tailwindcss/vite';
import { optimizedMedia } from './scripts/vite-plugins';

export default defineConfig(({ mode }) => {
  const env = loadEnv(mode, process.cwd(), '');
  return {
    plugins: [react(), tailwindcss(), optimizedMedia()],
    resolve: { preserveSymlinks: true },
    server: {
      host: '127.0.0.1',
      port: 5173,
      strictPort: true,
      proxy: {
        '/api': {
          target: env.API_PROXY_TARGET || 'http://localhost:5062',
          changeOrigin: true,
          secure: env.API_PROXY_INSECURE !== 'true',
        },
      },
    },
    preview: { host: '127.0.0.1' },
    build: { target: 'es2022', sourcemap: false },
  };
});
