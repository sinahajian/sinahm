# Build context: SinaHM.Web (see docker-compose.yml).

FROM node:22-alpine AS build
WORKDIR /app

COPY package.json package-lock.json ./
RUN npm ci

COPY . .
# Same-origin API: nginx below forwards /api to the API container.
ENV VITE_API_BASE_URL=/api
ARG VITE_SITE_URL=https://sinahm.de
ENV VITE_SITE_URL=$VITE_SITE_URL
ARG SEO_API_BASE_URL
ENV SEO_API_BASE_URL=$SEO_API_BASE_URL
RUN npm run build

FROM nginx:1.27-alpine AS runtime
COPY nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /app/dist /usr/share/nginx/html
EXPOSE 80
