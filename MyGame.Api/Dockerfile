#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM node:26.15.0-alpine AS frontend-build
WORKDIR /app/client

COPY MyGame.Web/package*.json ./

RUN npm ci
COPY MyGame.Web/ ./

RUN npm run build

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS backend-build

WORKDIR /src
COPY Directory.Packages.props .
COPY MyGame.Api/MyGame.Api.csproj MyGame.Api/
COPY MyGame.Database/MyGame.Database.csproj MyGame.Database/
COPY MyGame.Infrastructure/MyGame.Infrastructure.csproj MyGame.Infrastructure/
COPY MyGame.Packages/MyGame.Packages.csproj MyGame.Packages/
COPY MyGame.Security/MyGame.Security.csproj MyGame.Security/
COPY MyGame.Sessions/MyGame.Sessions.csproj MyGame.Sessions/
COPY MyGame.Packages.Contracts/MyGame.Packages.Contracts.csproj MyGame.Packages.Contracts/
COPY MyGame.Packages.Tests/MyGame.Packages.Tests.csproj MyGame.Packages.Tests/
COPY MyGame.Security.Contracts/MyGame.Security.Contracts.csproj MyGame.Security.Contracts/
COPY MyGame.Sessions.Contracts/MyGame.Sessions.Contracts.csproj MyGame.Sessions.Contracts/

RUN dotnet restore MyGame.Api/MyGame.Api.csproj

COPY MyGame.Api/ MyGame.Api/
COPY MyGame.Database/ MyGame.Database/
COPY MyGame.Infrastructure/ MyGame.Infrastructure/
COPY MyGame.Packages/ MyGame.Packages/
COPY MyGame.Security/ MyGame.Security/
COPY MyGame.Sessions/ MyGame.Sessions/
COPY MyGame.Packages.Contracts/ MyGame.Packages.Contracts/
COPY MyGame.Packages.Tests/ MyGame.Packages.Tests/
COPY MyGame.Security.Contracts/ MyGame.Security.Contracts/
COPY MyGame.Sessions.Contracts/ MyGame.Sessions.Contracts/
COPY --from=frontend-build /app/client/dist/mygame/browser/ /src/MyGame.Api/wwwroot/

RUN dotnet publish MyGame.Api/MyGame.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

COPY ./ffprobe /usr/bin

WORKDIR /app
COPY --from=backend-build /app/publish .

EXPOSE 80
EXPOSE 8080

ENTRYPOINT ["dotnet", "MyGame.Api.dll"]