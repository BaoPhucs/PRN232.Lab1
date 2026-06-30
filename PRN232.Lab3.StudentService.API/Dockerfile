# PRN232.Lab3.StudentService.API/Dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["PRN232.Lab3.StudentService.API/PRN232.Lab3.StudentService.API.csproj", "PRN232.Lab3.StudentService.API/"]
COPY ["PRN232.Lab3.StudentService.Services/PRN232.Lab3.StudentService.Services.csproj", "PRN232.Lab3.StudentService.Services/"]
COPY ["PRN232.Lab3.StudentService.Repositories/PRN232.Lab3.StudentService.Repositories.csproj", "PRN232.Lab3.StudentService.Repositories/"]
COPY ["PRN232.Lab3.Common/PRN232.Lab3.Common.csproj", "PRN232.Lab3.Common/"]
COPY ["Protos/student.proto", "Protos/"]
RUN dotnet restore "PRN232.Lab3.StudentService.API/PRN232.Lab3.StudentService.API.csproj"
COPY . .
WORKDIR "/src/PRN232.Lab3.StudentService.API"
RUN dotnet build "PRN232.Lab3.StudentService.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "PRN232.Lab3.StudentService.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "PRN232.Lab3.StudentService.API.dll"]
