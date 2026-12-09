
# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

# Copy the complete solution and its projects
COPY . .

# Restore dependencies and publish the web application
RUN dotnet restore Travel-booking-site.PL/Travel-booking-site.PL.csproj

RUN dotnet publish Travel-booking-site.PL/Travel-booking-site.PL.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish


# Stage 2: Production runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

# Configure ASP.NET Core to listen on port 8080
ENV ASPNETCORE_HTTP_PORTS=8080
ENV ASPNETCORE_ENVIRONMENT=Production

COPY --from=build /app/publish .

EXPOSE 8080

ENTRYPOINT ["dotnet", "Travel-booking-site.PL.dll"]

