FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["src/ApiGateway/OcelotGateway/OcelotGateway.csproj", "src/ApiGateway/OcelotGateway/"]

RUN dotnet restore "src/ApiGateway/OcelotGateway/OcelotGateway.csproj"

COPY . .

RUN dotnet publish "src/ApiGateway/OcelotGateway/OcelotGateway.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "OcelotGateway.dll"]