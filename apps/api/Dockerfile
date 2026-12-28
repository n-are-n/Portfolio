# syntax=docker/dockerfile:1

# 🏗️ Build and publish using the .NET SDK.
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

# ⚡ Copy repository-wide build and package configuration first to improve layer caching.
COPY global.json ./
COPY Directory.Build.props Directory.Build.targets Directory.Packages.props nuget.config ./

# 📦 The API project includes the root IIS configuration in its publish output.
COPY web.config ./

# 📦 Copy the project file separately so source changes do not invalidate restore.
COPY apps/api/api.csproj apps/api/

# ⚡ Cache downloaded NuGet packages across builds.
RUN --mount=type=cache,id=portfolio-nuget,target=/root/.nuget/packages,sharing=locked \
    dotnet restore apps/api/api.csproj

# 📂 Copy the remaining source only after restoring dependencies.
COPY . .

# 🚀 Publish without restoring again; omit the platform-specific executable host.
RUN --mount=type=cache,id=portfolio-nuget,target=/root/.nuget/packages,sharing=locked \
    dotnet publish apps/api/api.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish \
    /p:UseAppHost=false

# 🪶 Run the published app using the smaller ASP.NET Core runtime image.
FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final
WORKDIR /app

# 📦 Copy only published application files into the runtime image.
COPY --from=build /app/publish ./

# 🌐 Listen on the port mapped by the Docker Compose configuration.
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080/tcp

# 🔒 Run as the non-root user provided by the official .NET image.
USER $APP_UID

# ▶️ Start the API.
ENTRYPOINT ["dotnet", "api.dll"]
