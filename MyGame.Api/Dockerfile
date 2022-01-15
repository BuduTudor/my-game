#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build

RUN set -x \
    && add-apt-repository ppa:mc3man/trusty-media \
    && apt-get update \
    && apt-get dist-upgrade \
    && apt-get install -y --no-install-recommends \
        ffmpeg \ 

WORKDIR /src
COPY ["MyGame.Api/MyGame.Api.csproj", "MyGame.Api/"]
RUN dotnet restore "MyGame.Api/MyGame.Api.csproj"
COPY . .
WORKDIR "/src/MyGame.Api"
RUN dotnet build "MyGame.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "MyGame.Api.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "MyGame.Api.dll"]