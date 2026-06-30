# PRN232.Lab3.IdentityService.API/Dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["PRN232.Lab3.IdentityService.API/PRN232.Lab3.IdentityService.API.csproj", "PRN232.Lab3.IdentityService.API/"]
COPY ["PRN232.Lab3.IdentityService.Services/PRN232.Lab3.IdentityService.Services.csproj", "PRN232.Lab3.IdentityService.Services/"]
COPY ["PRN232.Lab3.IdentityService.Repositories/PRN232.Lab3.IdentityService.Repositories.csproj", "PRN232.Lab3.IdentityService.Repositories/"]
COPY ["PRN232.Lab3.Common/PRN232.Lab3.Common.csproj", "PRN232.Lab3.Common/"]
RUN dotnet restore "PRN232.Lab3.IdentityService.API/PRN232.Lab3.IdentityService.API.csproj"
COPY . .
WORKDIR "/src/PRN232.Lab3.IdentityService.API"
RUN dotnet build "PRN232.Lab3.IdentityService.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "PRN232.Lab3.IdentityService.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "PRN232.Lab3.IdentityService.API.dll"]
