import tailwindcss from '@tailwindcss/vite'
import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'
import sitemap from 'vite-plugin-sitemap'

const siteUrl = process.env.VITE_SITE_URL || 'https://example.com'

export default defineConfig({
  plugins: [
    react(),
    tailwindcss(),
    sitemap({
      hostname: siteUrl,
      dynamicRoutes: ['/projects', '/blog', '/admin/login'],
      readable: true,
      generateRobotsTxt: true,
      robots: [{ userAgent: '*', allow: '/', disallow: ['/admin'] }],
    }),
  ],
  server: {
    port: 5173,
    proxy: {
      '/api': {
        target: process.env.VITE_PROXY_API || 'http://localhost:5000',
        changeOrigin: true,
      },
    },
  },
})
