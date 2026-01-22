# Stage 1: Build Angular
FROM node:22-alpine AS build
WORKDIR /app

# Install Dependencies
COPY package*.json ./
RUN npm install

# Copy source code และ Build
COPY . .
RUN npm run build -- --configuration production

# Stage 2: Serve with Nginx
FROM nginx:alpine
WORKDIR /usr/share/nginx/html

# ลบ default content ของ nginx ทิ้ง
RUN rm -rf ./*

# Copy ผลลัพธ์จากการ Build (จากโฟลเดอร์ dist) มาวาง
# ⚠️ ตรง dist/your-app-name ต้องเช็คใน angular.json ว่า outputPath คืออะไร
COPY --from=build /app/dist/your-app-name .

# Copy ไฟล์ Config Nginx (ดูหัวข้อถัดไป)
COPY nginx.conf /etc/nginx/conf.d/default.conf

EXPOSE 80
CMD ["nginx", "-g", "daemon off;"]