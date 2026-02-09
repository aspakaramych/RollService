FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["RollService.API/RollService.API/RollService.API.csproj", "RollService.API/RollService.API/"]
COPY ["RollService.API/RollService.Core/RollService.Core.csproj", "RollService.API/RollService.Core/"]
COPY ["RollService.API/RollService.Infrastructure/RollService.Infrastructure.csproj", "RollService.API/RollService.Infrastructure/"]
RUN dotnet restore "RollService.API/RollService.API/RollService.API.csproj"
COPY . .
WORKDIR "/src/RollService.API/RollService.API"
RUN dotnet build "RollService.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "RollService.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "RollService.API.dll"]
