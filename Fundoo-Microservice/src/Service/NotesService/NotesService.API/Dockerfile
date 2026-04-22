FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["src/Service/NotesService/NotesService.API/NotesService.API.csproj", "src/Service/NotesService/NotesService.API/"]
COPY ["src/Service/NotesService/NotesService.Application/NotesService.Application.csproj", "src/Service/NotesService/NotesService.Application/"]
COPY ["src/Service/NotesService/NotesService.Domain/NotesService.Domain.csproj", "src/Service/NotesService/NotesService.Domain/"]
COPY ["src/Service/NotesService/NotesService.Infrastructure/NotesService.Infrastructure.csproj", "src/Service/NotesService/NotesService.Infrastructure/"]
COPY ["SharedLibrary.Infrastructure/SharedLibrary.Infrastructure.csproj", "SharedLibrary.Infrastructure/"]

RUN dotnet restore "src/Service/NotesService/NotesService.API/NotesService.API.csproj"

COPY . .

RUN dotnet publish "src/Service/NotesService/NotesService.API/NotesService.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "NotesService.API.dll"]