# Build context is the repository root (see docker-compose.yaml)
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# project files first, so the restore layer is cached until dependencies change
COPY Directory.Build.props Directory.Packages.props ./
COPY expense/EEMS.Expense.API/EEMS.Expense.API.csproj expense/EEMS.Expense.API/
COPY expense/EEMS.Expense.Application/EEMS.Expense.Application.csproj expense/EEMS.Expense.Application/
COPY expense/EEMS.Expense.Domain/EEMS.Expense.Domain.csproj expense/EEMS.Expense.Domain/
COPY common/EEMS.Common.Contracts/EEMS.Common.Contracts.csproj common/EEMS.Common.Contracts/
COPY expense/EEMS.Expense.Infrastructure/EEMS.Expense.Infrastructure.csproj expense/EEMS.Expense.Infrastructure/
RUN dotnet restore expense/EEMS.Expense.API/EEMS.Expense.API.csproj

COPY common/ common/
COPY expense/ expense/
RUN dotnet publish expense/EEMS.Expense.API/EEMS.Expense.API.csproj -c Release -o /app/publish --no-restore /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "EEMS.Expense.API.dll"]
