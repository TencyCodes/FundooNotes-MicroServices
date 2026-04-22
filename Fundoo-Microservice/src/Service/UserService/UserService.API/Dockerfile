FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["src/Service/UserService/UserService.API/UserService.API.csproj", "src/Service/UserService/UserService.API/"]
COPY ["src/Service/UserService/UserService.Application/UserService.Application.csproj", "src/Service/UserService/UserService.Application/"]
COPY ["src/Service/UserService/UserService.Domain/UserService.Domain.csproj", "src/Service/UserService/UserService.Domain/"]
COPY ["src/Service/UserService/UserService.Infrastructure/UserService.Infrastructure.csproj", "src/Service/UserService/UserService.Infrastructure/"]

RUN dotnet restore "src/Service/UserService/UserService.API/UserService.API.csproj"

COPY . .

RUN dotnet publish "src/Service/UserService/UserService.API/UserService.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "UserService.API.dll"]