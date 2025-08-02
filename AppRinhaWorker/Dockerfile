FROM mcr.microsoft.com/dotnet/runtime:8.0 AS base
WORKDIR /app
USER $APP_UID

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

ARG BUILD_CONFIGURATION=Release  # <--- Aqui precisa estar
WORKDIR /src

COPY AppRinhaWorker/AppRinhaWorker.csproj AppRinhaWorker/
RUN dotnet restore "AppRinhaWorker/AppRinhaWorker.csproj"

COPY . .
WORKDIR /src/AppRinhaWorker

RUN echo "BUILD_CONFIGURATION = $BUILD_CONFIGURATION"
RUN dotnet build "AppRinhaWorker.csproj" -c Release -o /app/build

FROM build AS publish

ARG BUILD_CONFIGURATION=Release  # <--- Repetir aqui também
RUN dotnet publish "AppRinhaWorker.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "AppRinhaWorker.dll"]
