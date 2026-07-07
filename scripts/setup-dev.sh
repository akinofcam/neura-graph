#!/bin/bash

# NeuraGraph Development Setup Script

echo "🚀 NeuraGraph Development Environment Setup"
echo "==========================================="

# Check prerequisites
echo "Checking prerequisites..."

if ! command -v docker &> /dev/null; then
    echo "❌ Docker is not installed"
    exit 1
fi

if ! command -v node &> /dev/null; then
    echo "❌ Node.js is not installed"
    exit 1
fi

if ! command -v dotnet &> /dev/null; then
    echo "❌ .NET SDK is not installed"
    exit 1
fi

echo "✅ All prerequisites are installed"

# Start Docker Compose
echo ""
echo "Starting infrastructure..."
docker-compose up -d

# Wait for services
echo "Waiting for services to be healthy..."
sleep 10

# Install frontend dependencies
echo ""
echo "Installing frontend dependencies..."
npm install

# Build information
echo ""
echo "✅ Setup complete!"
echo ""
echo "To start development:"
echo "  Backend:  cd src/Backend/Api && dotnet run"
echo "  Frontend: npm run dev"
echo ""
echo "URLs:"
echo "  Frontend:   http://localhost:3000"
echo "  Backend:    http://localhost:5000"
echo "  Swagger:    http://localhost:5000/swagger"
echo "  Neo4j:      http://localhost:7474"
echo "  MinIO:      http://localhost:9001"
