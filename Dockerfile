# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj and restore dependencies (layer caching)
COPY ["csharp.csproj", "./"]
RUN dotnet restore "csharp.csproj"

# Copy everything else and build
COPY . .
RUN dotnet build "csharp.csproj" -c Release -o /app/build

# Stage 2: Publish
FROM build AS publish
RUN dotnet publish "csharp.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 3: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Copy published output from publish stage
COPY --from=publish /app/publish .

# Expose port (ASP.NET Core 8+ defaults to 8080)
EXPOSE 8080

# Run the application
ENTRYPOINT ["dotnet", "csharp.dll"]