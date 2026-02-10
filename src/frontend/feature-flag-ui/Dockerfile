# ====================
# Frontend Dockerfile - Angular 17
# ====================

# Build stage
FROM node:20-alpine AS build
WORKDIR /app

# Copy package files
COPY package*.json ./

# Install dependencies
RUN npm ci --legacy-peer-deps

# Copy source code
COPY . .

# Build Angular app for production
RUN npm run build -- --configuration=production

# Runtime stage - Nginx
FROM nginx:alpine AS final

# Copy custom nginx config
COPY nginx.conf /etc/nginx/nginx.conf

# Copy built app from build stage
COPY --from=build /app/dist/feature-flag-ui/browser /usr/share/nginx/html

# Add healthcheck endpoint
RUN echo "OK" > /usr/share/nginx/html/health

EXPOSE 80

# Start nginx
CMD ["nginx", "-g", "daemon off;"]
