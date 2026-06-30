# PRN232.Lab3.Gateway/Dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["PRN232.Lab3.Gateway/PRN232.Lab3.Gateway.csproj", "PRN232.Lab3.Gateway/"]
RUN dotnet restore "PRN232.Lab3.Gateway/PRN232.Lab3.Gateway.csproj"
COPY . .
WORKDIR "/src/PRN232.Lab3.Gateway"
RUN dotnet build "PRN232.Lab3.Gateway.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "PRN232.Lab3.Gateway.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "PRN232.Lab3.Gateway.dll"]
