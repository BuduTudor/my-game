FROM node:16.14.2-alpine3.14 as builder

WORKDIR /usr/src/app

COPY package*.json .
RUN npm install

COPY . .

RUN npm run build

# Switch to the scratch image

FROM nginx:latest

# Copy the static website
# Use the .dockerignore file to control what ends up inside the image!
COPY --from=builder /usr/src/app/dist/playground /usr/share/nginx/html

EXPOSE 80