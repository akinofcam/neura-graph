# NeuraGraph - Getting Started

## Project Structure

- **src/Backend/** - ASP.NET Core 9 backend with modular architecture
- **src/Frontend/** - React + TypeScript frontend with Vite
- **database/** - Database schemas and migrations
- **docker/** - Docker configurations
- **scripts/** - Utility scripts
- **tests/** - Test suites
- **docs/** - Documentation

## Prerequisites

- Docker & Docker Compose
- Node.js 20+
- .NET 9 SDK
- PostgreSQL 16+ (or use Docker)

## Quick Start

### 1. Set up environment variables
```bash
cp .env.example .env
```

### 2. Start infrastructure
```bash
docker-compose up -d
```

This will start:
- PostgreSQL with pgvector
- Neo4j Graph Database
- Redis
- MinIO (object storage)

### 3. Backend Setup

```bash
cd src/Backend/Api
dotnet restore
dotnet build
dotnet run
```

Backend will be available at: http://localhost:5000

### 4. Frontend Setup

```bash
npm install
npm run dev
```

Frontend will be available at: http://localhost:3000

## Architecture

### Backend Stack
- ASP.NET Core 9
- Entity Framework Core
- SignalR for real-time communication
- MediatR for CQRS
- Semantic Kernel for AI
- Hangfire for background jobs

### Frontend Stack
- React 18
- TypeScript
- Vite
- TailwindCSS
- React Query
- Zustand (state management)
- Cytoscape.js (graph visualization)

## Database

### PostgreSQL (Primary)
- Stores memory nodes, metadata
- Uses pgvector for embeddings
- Entity Framework Core ORM

### Neo4j (Graph)
- Stores relationships between memories
- Optimized graph queries
- Real-time relationship analysis

### Redis
- Caching layer
- Session management
- Real-time updates

## Documentation

See [vision.md](./vision.md) for the complete architecture and design specifications.

## Next Steps

1. Set up authentication system
2. Create API endpoints
3. Build memory models
4. Implement graph engine
5. Set up search functionality
6. Build UI components
