# Backend (ASP.NET Core-API) als container.
# Fase 1: bouwen met de SDK.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish MyPortfolioBackend.csproj -c Release -o /out /p:UseAppHost=false

# Fase 2: alleen de runtime en de gepubliceerde bestanden.
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /out .
ENTRYPOINT ["dotnet", "MyPortfolioBackend.dll"]
