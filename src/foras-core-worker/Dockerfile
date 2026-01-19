FROM mcr.microsoft.com/dotnet/runtime:9.0 AS base
USER $APP_UID
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/foras-core-worker/foras-core-worker.csproj", "src/foras-core-worker/"]
RUN dotnet restore "src/foras-core-worker/foras-core-worker.csproj"
COPY . .
WORKDIR "/src/src/foras-core-worker"
RUN dotnet build "./foras-core-worker.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./foras-core-worker.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "foras-core-worker.dll"]
