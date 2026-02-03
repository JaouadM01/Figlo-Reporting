# Stage 1
FROM node:latest as build
WORKDIR /app

ENV NODE_OPTIONS=--max_old_space_size=2048

# Install Angular CLI to run Build #
RUN npm install -g @angular/cli --force

COPY package.json .
RUN npm install --force
COPY . .
ARG CONFIGMODE
RUN ng build --configuration $CONFIGMODE

 # BASE IMAGE with an alias #
FROM nginx as runtime
COPY /nginx/nginx-custom.conf /etc/nginx/conf.d/default.conf
COPY /nginx/security-headers.conf /etc/nginx/conf.d/security-headers.conf
# Copy contents from the other container with alias "build" #
# onto the specified path in the current container#
COPY --from=build /app/dist/browser /usr/share/nginx/html

# Copy the EntryPoint
COPY /entryPoint.sh /
RUN chmod +x entryPoint.sh
ENTRYPOINT ["sh","/entryPoint.sh"]
CMD ["nginx", "-g", "daemon off;"]

