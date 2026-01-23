# =========================
# Stage 1: Build
# =========================
FROM node:24-alpine AS build
WORKDIR /app

# ติดตั้ง dependency
COPY package*.json ./
RUN npm ci

# copy source
COPY . .

# build angular
RUN npm run build


# =========================
# Stage 2: Runtime
# =========================
FROM nginx:alpine

# ลบ default nginx config
RUN rm /etc/nginx/conf.d/default.conf

# ใช้ nginx.conf ของเรา
COPY nginx.conf /etc/nginx/conf.d/default.conf

# COPY dist
COPY --from=build /app/dist/thaibev-03-fe/browser /usr/share/nginx/html

EXPOSE 80
CMD ["nginx", "-g", "daemon off;"]
