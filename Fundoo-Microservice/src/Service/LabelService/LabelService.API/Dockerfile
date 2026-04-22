FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["src/Service/LabelService/LabelService.API/LabelService.API.csproj", "src/Service/LabelService/LabelService.API/"]
COPY ["src/Service/LabelService/LabelService.Application/LabelService.Application.csproj", "src/Service/LabelService/LabelService.Application/"]
COPY ["src/Service/LabelService/LabelService.Domain/LabelService.Domain.csproj", "src/Service/LabelService/LabelService.Domain/"]
COPY ["src/Service/LabelService/LabelService.Infrastructure/LabelService.Infrastructure.csproj", "src/Service/LabelService/LabelService.Infrastructure/"]

RUN dotnet restore "src/Service/LabelService/LabelService.API/LabelService.API.csproj"

COPY . .

RUN dotnet publish "src/Service/LabelService/LabelService.API/LabelService.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "LabelService.API.dll"]