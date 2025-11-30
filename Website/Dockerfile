FROM node:20-alpine

WORKDIR /app

# Копируем package.json и устанавливаем зависимости
COPY package*.json ./
RUN npm install

# Копируем ВСЁ содержимое проекта
COPY . .

# Запускаем сборку (tsc + копирование HTML и CSS в dist)
RUN npm run build

EXPOSE 80

# Запускаем http-server через npx (локально установленный пакет)
CMD ["npx", "http-server", "-p", "80"]