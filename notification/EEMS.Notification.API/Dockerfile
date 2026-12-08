# Build context is the repository root (see docker-compose.yaml)
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# project files first, so the restore layer is cached until dependencies change
COPY Directory.Build.props Directory.Packages.props ./
COPY notification/EEMS.Notification.API/EEMS.Notification.API.csproj notification/EEMS.Notification.API/
COPY notification/EEMS.Notification.Application/EEMS.Notification.Application.csproj notification/EEMS.Notification.Application/
COPY notification/EEMS.Notification.Domain/EEMS.Notification.Domain.csproj notification/EEMS.Notification.Domain/
COPY common/EEMS.Common.Contracts/EEMS.Common.Contracts.csproj common/EEMS.Common.Contracts/
COPY notification/EEMS.Notification.Infrastructure/EEMS.Notification.Infrastructure.csproj notification/EEMS.Notification.Infrastructure/
RUN dotnet restore notification/EEMS.Notification.API/EEMS.Notification.API.csproj

COPY common/ common/
COPY notification/ notification/
RUN dotnet publish notification/EEMS.Notification.API/EEMS.Notification.API.csproj -c Release -o /app/publish --no-restore /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "EEMS.Notification.API.dll"]
