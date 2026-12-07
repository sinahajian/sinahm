# Build context: the repository root (see docker-compose.yml).

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

# Restore first, so this layer is cached until a project file changes.
COPY Domain/Domain.csproj Domain/
COPY Contracts/Contracts.csproj Contracts/
COPY Application/Application.csproj Application/
COPY Infrastructure/Infrastructure.csproj Infrastructure/
COPY Data/Data.csproj Data/
COPY Presentation.Api/Presentation.Api.csproj Presentation.Api/
RUN dotnet restore Presentation.Api/Presentation.Api.csproj

COPY Domain/ Domain/
COPY Contracts/ Contracts/
COPY Application/ Application/
COPY Infrastructure/ Infrastructure/
COPY Data/ Data/
COPY Presentation.Api/ Presentation.Api/
RUN dotnet publish Presentation.Api/Presentation.Api.csproj -c Release -o /app/publish --no-restore /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

# Listens on 8080 and runs as the image's non-root "app" user.
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
USER app

ENTRYPOINT ["dotnet", "Presentation.Api.dll"]
