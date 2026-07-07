#!/bin/bash

# Modern NeuraGraph Setup Script for Cross-Platform Development

set -e

echo "🚀 NeuraGraph Multi-Platform Development Setup"
echo "=============================================="
echo ""

# Check prerequisites
echo "📋 Checking prerequisites..."

check_command() {
    if ! command -v $1 &> /dev/null; then
        echo "❌ $1 is not installed"
        echo "   Please install $1 and try again"
        exit 1
    fi
    echo "✅ $1 found"
}

check_command "node"
check_command "npm"
check_command "docker"
check_command "git"

echo ""
echo "🔧 Installing dependencies..."
npm install

echo ""
echo "🐳 Starting Docker services..."
docker-compose up -d --wait

echo ""
echo "📦 Building packages..."
npm run build --workspaces

echo ""
echo "✅ Setup complete!"
echo ""
echo "🚀 To start development:"
echo ""
echo "   All platforms:     npm run dev"
echo "   Web only:          npm run dev:web      (http://localhost:3000)"
echo "   Desktop (Tauri):   npm run dev:desktop"
echo "   Mobile (RN):       npm run dev:mobile"
echo ""
echo "📚 Backend development:"
echo "   cd src/Backend/Api && dotnet run"
echo ""
echo "🔗 Services:"
echo "   Frontend:   http://localhost:3000"
echo "   Backend:    http://localhost:5000"
echo "   Swagger:    http://localhost:5000/swagger"
echo "   Neo4j:      http://localhost:7474"
echo "   MinIO:      http://localhost:9001 (admin/admin)"
echo "   PostgreSQL: localhost:5432"
echo ""
echo "Happy coding! 🎉"
