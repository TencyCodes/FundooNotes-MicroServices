FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["src/Service/CollaborationService/CollaborationService.API/CollaborationService.API.csproj", "src/Service/CollaborationService/CollaborationService.API/"]
COPY ["src/Service/CollaborationService/CollaborationService.Application/CollaborationService.Application.csproj", "src/Service/CollaborationService/CollaborationService.Application/"]
COPY ["src/Service/CollaborationService/CollaborationService.Domain/CollaborationService.Domain.csproj", "src/Service/CollaborationService/CollaborationService.Domain/"]
COPY ["src/Service/CollaborationService/CollaborationService.Infrastructure/CollaborationService.Infrastructure.csproj", "src/Service/CollaborationService/CollaborationService.Infrastructure/"]
COPY ["SharedLibrary.Infrastructure/SharedLibrary.Infrastructure.csproj", "SharedLibrary.Infrastructure/"]

RUN dotnet restore "src/Service/CollaborationService/CollaborationService.API/CollaborationService.API.csproj"

COPY . .

RUN dotnet publish "src/Service/CollaborationService/CollaborationService.API/CollaborationService.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "CollaborationService.API.dll"]