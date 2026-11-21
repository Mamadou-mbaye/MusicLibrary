# Fase 1: build del frontend
FROM node:24-alpine AS vue-build
WORKDIR /app

## Installa pnpm
RUN npm install --global pnpm@12.15.0

## Copiare solo i file che servono per l'install per sfruttare la cache a stratti di docker
COPY frontend/MusicLibrary.Web/package.json \
     frontend/MusicLibrary.Web/pnpm-lock.yaml \
     frontend/MusicLibrary.Web/pnpm-workspace.yaml ./
RUN pnpm install --frozen-lockfile

# Copiare il resto del progetto per la build 
COPY frontend/MusicLibrary.Web/ ./
RUN pnpm run build

# Fase 2: build del backend
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS api-build
WORKDIR /src

# Copia i project file prima per sfruttare la cache del restore
COPY src/MusicLibrary.Api/MusicLibrary.Api.csproj MusicLibrary.Api/
COPY src/MusicLibrary.Application/MusicLibrary.Application.csproj MusicLibrary.Application/
RUN dotnet restore MusicLibrary.Api/MusicLibrary.Api.csproj

# Copia i sorgenti e pubblica l'API
COPY src/ .
RUN dotnet publish MusicLibrary.Api/MusicLibrary.Api.csproj \
    --configuration Release \
    --output /out \
    --no-restore

# Fase 3: immagine finale
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app

COPY --from=api-build /out .
COPY --from=vue-build /app/dist ./wwwroot

USER $APP_UID

ENTRYPOINT ["dotnet", "MusicLibrary.Api.dll"]


