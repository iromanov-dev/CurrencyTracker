# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081


# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Directory.Build.props", "."]
COPY ["src/Database/Database.Entities/Database.Entities.csproj", "src/Database/Database.Entities/"]
COPY ["src/Database/Database.EfCore/Database.EfCore.csproj", "src/Database/Database.EfCore/"]
COPY ["src/BuildingBlocks/BuildingBlocks.Application/BuildingBlocks.Application.csproj", "src/BuildingBlocks/BuildingBlocks.Application/"]
COPY ["src/BuildingBlocks/BuildingBlocks.Api/BuildingBlocks.Api.csproj", "src/BuildingBlocks/BuildingBlocks.Api/"]
COPY ["src/Finance/Finance.Api/Finance.Api.csproj", "src/Finance/Finance.Api/"]
COPY ["src/Finance/Finance.Application/Finance.Application.csproj", "src/Finance/Finance.Application/"]
COPY ["src/Finance/Finance.Domain/Finance.Domain.csproj", "src/Finance/Finance.Domain/"]
COPY ["src/Finance/Finance.Infrastructure/Finance.Infrastructure.csproj", "src/Finance/Finance.Infrastructure/"]
RUN dotnet restore "./src/Finance/Finance.Api/Finance.Api.csproj"
COPY . .
WORKDIR "/src/src/Finance/Finance.Api"
RUN dotnet build "./Finance.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Finance.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Finance.Api.dll"]