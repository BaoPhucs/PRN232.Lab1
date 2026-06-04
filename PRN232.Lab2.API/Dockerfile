# PRN232.Lab2.API/Dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["PRN232.Lab2.API/PRN232.Lab2.API.csproj", "PRN232.Lab2.API/"]
COPY ["PRN232.Lab2.Services/PRN232.Lab2.Services.csproj", "PRN232.Lab2.Services/"]
COPY ["PRN232.Lab2.Repositories/PRN232.Lab2.Repositories.csproj", "PRN232.Lab2.Repositories/"]
RUN dotnet restore "PRN232.Lab2.API/PRN232.Lab2.API.csproj"
COPY . .
WORKDIR "/src/PRN232.Lab2.API"
RUN dotnet build "PRN232.Lab2.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "PRN232.Lab2.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "PRN232.Lab2.API.dll"]