FROM harbor.edcom.uz/internal/dotnet/aspnet:8.0 AS base

RUN apt-get update && apt-get install -y --no-install-recommends \
    curl \
    tzdata \
    fontconfig \
    libgdiplus \
    libc6 \
    libfontconfig1 \
    libfreetype6 \
    libharfbuzz0b \
    libgbm1 \
    libpng16-16 \
    libglu1-mesa \
    libjpeg62-turbo \
    libwebp7 \
    libx11-6 \
    icu-devtools \
    fonts-dejavu-core \
    fonts-dejavu-extra \
    fonts-liberation \
    fonts-noto-core \
    fonts-noto-cjk \
    cabextract \
    xfonts-utils \
    && fc-cache -fv \
    && rm -rf /var/lib/apt/lists/*

ENV TZ=Asia/Tashkent \
    DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=false

RUN groupadd -g 1000 appgroup && useradd -u 1000 -g appgroup -m appuser
WORKDIR /app

FROM harbor.edcom.uz/internal/dotnet/sdk:8.0 AS restore
ARG BUILD_CONFIGURATION=Release
ARG ASPNETCORE_ENVIRONMENT=Development
WORKDIR /src

COPY NuGet.config ./nuget.config

ENV DOTNET_SYSTEM_NET_DISABLEIPV6=1 \
    NUGET_CDN_DISABLED=true

COPY src/Edcom.Portal.Domain/*.csproj ./Edcom.Portal.Domain/
COPY src/Edcom.Portal.Application/*.csproj ./Edcom.Portal.Application/
COPY src/Edcom.Portal.Infrastructure/*.csproj ./Edcom.Portal.Infrastructure/
COPY src/Edcom.Portal.Api/*.csproj ./Edcom.Portal.Api/

WORKDIR /src/Edcom.Portal.Api
RUN dotnet restore --disable-parallel --verbosity minimal

FROM restore AS publish
ARG BUILD_CONFIGURATION=Release

COPY src/ /src/
WORKDIR /src/Edcom.Portal.Api

RUN dotnet publish "Edcom.Portal.Api.csproj" \
    -c $BUILD_CONFIGURATION \
    --no-restore \
    -o /app/publish \
    /p:UseAppHost=false

RUN rm -f /src/nuget.config

FROM base AS final
WORKDIR /app

COPY --from=publish --chown=appuser:appgroup /app/publish .

ARG ASPNETCORE_ENVIRONMENT=Development
ENV ASPNETCORE_ENVIRONMENT=$ASPNETCORE_ENVIRONMENT \
    ASPNETCORE_URLS=http://+:8080 \
    DOTNET_RUNNING_IN_CONTAINER=true

EXPOSE 8080

HEALTHCHECK --interval=30s --timeout=10s --start-period=60s --retries=3 \
    CMD curl -f http://localhost:8080/health || exit 1

USER appuser:appgroup
ENTRYPOINT ["dotnet", "Edcom.Portal.Api.dll"]
