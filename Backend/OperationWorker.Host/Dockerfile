FROM mcr.microsoft.com/dotnet/runtime:8.0 AS base
USER root
RUN mkdir -p /app/temp_uploads && chown -R $APP_UID:$APP_UID /app/temp_uploads
USER $APP_UID
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Backend/OperationWorker.Host/OperationWorker.Host.csproj", "Backend/OperationWorker.Host/"]
COPY ["Backend/OperationWorker.Tracks/OperationWorker.Tracks.csproj", "Backend/OperationWorker.Tracks/"]
COPY ["Backend/MusicJam.Shared/MusicJam.Shared.csproj", "Backend/MusicJam.Shared/"]
RUN dotnet restore "Backend/OperationWorker.Host/OperationWorker.Host.csproj"
COPY . .
WORKDIR "/src/Backend/OperationWorker.Host"
RUN dotnet build "./OperationWorker.Host.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./OperationWorker.Host.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "OperationWorker.Host.dll"]