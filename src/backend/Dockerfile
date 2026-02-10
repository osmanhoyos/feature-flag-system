# ====================
# Backend Dockerfile - .NET 8 API
# ====================

# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and project files
COPY ["FeatureFlagSystem.Api/UnoSquare.FeatureFlagSystem.Api.csproj", "FeatureFlagSystem.Api/"]
COPY ["FeatureFlagSystem.Application/UnoSquare.FeatureFlagSystem.Application.csproj", "FeatureFlagSystem.Application/"]
COPY ["FeatureFlagSystem.Domain/UnoSquare.FeatureFlagSystem.Domain.csproj", "FeatureFlagSystem.Domain/"]
COPY ["FeatureFlagSystem.Infrastructure/UnoSquare.FeatureFlagSystem.Infrastructure.csproj", "FeatureFlagSystem.Infrastructure/"]

# Restore dependencies
RUN dotnet restore "FeatureFlagSystem.Api/UnoSquare.FeatureFlagSystem.Api.csproj"

# Copy source code
COPY . .

# Build project
WORKDIR "/src/FeatureFlagSystem.Api"
RUN dotnet build "UnoSquare.FeatureFlagSystem.Api.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "UnoSquare.FeatureFlagSystem.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# Install curl for healthcheck
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

EXPOSE 80
EXPOSE 443

COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "UnoSquare.FeatureFlagSystem.Api.dll"]
