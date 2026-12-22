FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY global.json ./
COPY Directory.Build.props Directory.Build.targets Directory.Packages.props nuget.config ./
COPY web.config ./
COPY apps/api/api.csproj apps/api/
RUN dotnet restore apps/api/api.csproj

COPY . .
RUN dotnet publish apps/api/api.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
USER $APP_UID

ENTRYPOINT ["dotnet", "api.dll"]
