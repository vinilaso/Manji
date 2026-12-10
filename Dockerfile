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

# Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "Manji.WebApp.dll"]