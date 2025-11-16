# C# MVC Application

An ASP.NET Core 8.0 MVC web application featuring clan leaderboards with intelligent API response caching.

## Overview

This application is built using the **Model-View-Controller (MVC)** pattern with ASP.NET Core 8.0. It fetches data from the Wise Old Man API and displays clan leaderboards and statistics.

## Features

- **MVC Architecture**: Clean separation of concerns using controllers, views, and models
- **API Integration**: Fetches clan and player data from Wise Old Man API
- **In-Memory Caching**: Reduces API calls with a 10-minute TTL (Time To Live) cache
- **Docker Support**: Fully containerized for easy deployment and development

## Caching

The application implements **in-memory caching** with a **10-minute TTL** for all API responses:

- Player stats are cached for 10 minutes per player
- Group/clan details are cached for 10 minutes per group
- Group records (gains) are cached for 10 minutes per period/metric combination

This significantly reduces load on the external API and improves response times for frequently accessed data.

**Implementation**: See [WiseOldManService.cs:13](Services/WiseOldManService.cs#L13) for the cache configuration.

## Getting Started

### Prerequisites

- [Docker](https://www.docker.com/get-started) installed on your machine
- Docker Compose (included with Docker Desktop)

### Running Locally with Docker

1. **Clone the repository** (if applicable):
   ```bash
   git clone <repository-url>
   cd csharp
   ```

2. **Build and run the application**:
   ```bash
   docker-compose up --build
   ```

3. **Access the application**:
   Open your browser and navigate to:
   ```
   http://localhost:5000
   ```

4. **Stop the application**:
   Press `Ctrl+C` in the terminal, then run:
   ```bash
   docker-compose down
   ```

### Development Workflow

The Docker setup uses a multi-stage build process:
- **Build stage**: Restores NuGet packages and compiles the application
- **Publish stage**: Creates the optimized release build
- **Runtime stage**: Runs the application on a lightweight ASP.NET runtime image

Any changes to the code will require rebuilding the Docker image:
```bash
docker-compose up --build
```

## Project Structure

```
.
├── Controllers/        # MVC Controllers
├── Models/            # Data models
├── Services/          # Business logic and API services
├── Views/             # Razor views
├── Dockerfile         # Docker build instructions
├── docker-compose.yml # Docker Compose configuration
└── Program.cs         # Application entry point
```

## Technology Stack

- **Framework**: ASP.NET Core 8.0
- **Pattern**: MVC (Model-View-Controller)
- **Caching**: IMemoryCache (built-in)
- **HTTP Client**: HttpClient with Dependency Injection
- **Containerization**: Docker

## Configuration

The application is configured to run in Development mode when using Docker Compose. The environment is set in [docker-compose.yml:10](docker-compose.yml#L10).

Port mappings:
- Host: `5000`
- Container: `8080`

## License

This project is for learning purposes.
