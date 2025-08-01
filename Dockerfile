# Use the appropriate base image for your ASP.NET Core application
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 5001

# Set the URL for the ASP.NET Core application
ENV ASPNETCORE_URLS=http://+:5001

# Set the ASP.NET Core environment to 'Development'
ENV ASPNETCORE_ENVIRONMENT=Development

# Build and publish your ASP.NET Core application
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY . ./api.logger

WORKDIR /src/api.logger

FROM build AS publish
RUN dotnet publish "api.logger/api.logger.csproj" -c Release -o /app/publish

# Finalize and run your ASP.NET Core application
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "api.logger.dll"]
