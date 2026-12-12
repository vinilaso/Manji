# syntax=docker/dockerfile:1

# Build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG TAILWIND_VERSION=v4.3.1
ARG ESBUILD_VERSION=0.26.0

ADD --chmod=755 https://github.com/tailwindlabs/tailwindcss/releases/download/${TAILWIND_VERSION}/tailwindcss-linux-x64 /usr/local/bin/tailwindcss
RUN curl -fsSL https://registry.npmjs.org/@esbuild/linux-x64/-/linux-x64-${ESBUILD_VERSION}.tgz | tar -xz -C /tmp \
    && mv /tmp/package/bin/esbuild /usr/local/bin/esbuild

WORKDIR /src

COPY ["Manji.Domain/Manji.Domain.csproj", "Manji.Domain/"]
COPY ["Manji.Application/Manji.Application.csproj", "Manji.Application/"]
COPY ["Manji.Infrastructure/Manji.Infrastructure.csproj", "Manji.Infrastructure/"]
COPY ["Manji.WebApp/Manji.WebApp.csproj", "Manji.WebApp/"]
RUN dotnet restore "Manji.WebApp/Manji.WebApp.csproj"

COPY . .
RUN dotnet publish "Manji.WebApp/Manji.WebApp.csproj" -c Release -o /app/publish --no-restore /p:UseAppHost=false

# Migrations bundle
FROM build AS migrations-build
ARG DOTNET_EF_VERSION=10.0.16
RUN dotnet tool install --global dotnet-ef --version ${DOTNET_EF_VERSION}
ENV PATH="$PATH:/root/.dotnet/tools"
RUN dotnet ef migrations bundle \
        --project Manji.Infrastructure \
        --startup-project Manji.WebApp \
        --configuration Release \
        --target-runtime linux-x64 \
        --self-contained \
        --output /out/efbundle \
        --force

# Migrator
FROM mcr.microsoft.com/dotnet/runtime-deps:10.0 AS migrator
WORKDIR /app
COPY --from=migrations-build /out/efbundle .
ENV DOTNET_BUNDLE_EXTRACT_BASE_DIR=/tmp
USER $APP_UID
ENTRYPOINT ["sh", "-c", "./efbundle --connection \"$ConnectionStrings__ManjiMigrator\""]

# Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "Manji.WebApp.dll"]
