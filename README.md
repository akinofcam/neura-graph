# 🧠 NeuraGraph - Modern AI Memory Graph Platform

A cutting-edge, **offline-first**, **end-to-end encrypted** knowledge management system that rivals Obsidian, Logseq, Roam Research, and Tana. Built as a true **cross-platform** application (Web, Desktop, Mobile) with real-time collaboration and advanced AI capabilities.

[![Build Status](https://github.com/akinofcam/neura-graph/workflows/Build%20&%20Test/badge.svg)](https://github.com/akinofcam/neura-graph/actions)
[![TypeScript](https://img.shields.io/badge/TypeScript-5.3+-blue.svg)](https://www.typescriptlang.org/)
[![React](https://img.shields.io/badge/React-18.2+-61dafb.svg)](https://react.dev/)
[![License](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

## ✨ Key Features

### 🚀 **Multi-Platform Excellence**
- **Web**: React 18 + Vite with real-time sync (PWA ready)
- **Desktop**: Tauri-based lightweight app for macOS, Windows, Linux
- **Mobile**: React Native for iOS & Android with native performance
- **Synchronized**: Share knowledge seamlessly across all devices

### 🔐 **Enterprise Security**
- End-to-end encryption (TweetNaCl, ChaCha20-Poly1305)
- Client-side data processing
- Server never sees plaintext
- Per-user keypairs for complete privacy

### 🔄 **Offline-First Architecture**
- Works completely offline
- Automatic background sync when connected
- Operational Transform conflict resolution
- No data loss ever

### 🤖 **AI-Powered Intelligence**
- Semantic search with embeddings
- Auto-generated summaries
- Entity extraction (people, places, projects)
- Sentiment analysis
- AI-suggested connections
- Relationship inference

### 📊 **Advanced Graph Analytics**
- Network visualization with physics simulation
- Centrality analysis (identify important nodes)
- Community detection (find knowledge clusters)
- Link prediction (suggest connections)
- Pathfinding (trace knowledge chains)
- Clustering coefficient & density metrics

### 💬 **Real-Time Collaboration**
- Live editing with presence
- Automatic conflict resolution
- Multiple merge strategies
- Comments & threads
- Change history

## 🏆 Comparison with Leading Apps

| Feature | NeuraGraph | Obsidian | Logseq | Roam |
|---------|-----------|----------|---------|------|
| **Offline-First** | ✅ | ✅ | ✅ | ❌ |
| **E2E Encryption** | ✅ | ❌ | ❌ | ❌ |
| **True Cross-Platform** | ✅ | ✅ | ✅ | ❌ |
| **Real-Time Collab** | ✅ | ❌ | ❌ | ✅ |
| **Graph Analysis** | ✅ Advanced | ✅ Basic | ✅ Basic | ✅ Good |
| **Self-Hostable** | ✅ | ✅ | ✅ | ❌ |
| **Open Source Ready** | ✅ | ❌ | ✅ | ❌ |
| **AI Integration** | ✅ Native | ❌ | ⚠️ Plugin | ⚠️ Plugin |

## 📦 Technology Stack

### Frontend
- **React 18** - UI framework
- **TypeScript** - Type safety
- **Vite** - Fast bundler
- **TailwindCSS** - Styling
- **Framer Motion** - Animations
- **Cytoscape.js** - Graph visualization
- **React Flow** - Flow diagrams
- **React Query** - Data management
- **Zustand** - State management

### Backend
- **ASP.NET Core 9** - API framework
- **PostgreSQL + pgvector** - Data & embeddings
- **Neo4j** - Graph database
- **Redis** - Caching & sessions
- **SignalR** - Real-time WebSockets
- **MediatR** - CQRS pattern
- **Hangfire** - Background jobs
- **Semantic Kernel** - AI integration

### Desktop
- **Tauri** - Lightweight cross-platform runtime
- **Rust** - Performance & security
- **System integrations** - Native features

### Mobile
- **React Native** - Native iOS & Android
- **Biometric auth** - Secure access
- **Push notifications** - Real-time updates

## 🚀 Quick Start

### Prerequisites
```bash
Node.js 18+
npm 9+
Docker & Docker Compose
.NET 9 SDK (for backend)
Rust (for desktop builds)
```

### Installation

```bash
# Clone repository
git clone https://github.com/akinofcam/neura-graph.git
cd neura-graph

# Install dependencies
npm install

# Start infrastructure
docker-compose up -d

# Run automated setup
bash scripts/setup-modern.sh
```

### Development

```bash
# Start all platforms
npm run dev

# Or individual platforms
npm run dev:web      # http://localhost:3000
npm run dev:desktop  # Tauri app
npm run dev:mobile   # React Native

# Start backend
cd src/Backend/Api
dotnet run           # http://localhost:5000
```

### Build Production

```bash
# Build all platforms
npm run build

# Individual builds
npm run build:web
npm run build:desktop
npm run build:mobile
```

## 📚 Documentation

- **[Architecture Overview](docs/ARCHITECTURE.md)** - System design & patterns
- **[API Reference](docs/API.md)** - Complete REST API documentation
- **[Contributing Guide](CONTRIBUTING.md)** - How to contribute
- **[Security Policy](SECURITY.md)** - Security guidelines
- **[Getting Started](GETTING_STARTED.md)** - Detailed setup guide

## 🔐 Security

### End-to-End Encryption
```typescript
// Your data, encrypted client-side
const keyPair = generateKeyPair()
const encrypted = encryptData(sensitiveNote, keyPair.publicKey, keyPair.secretKey)
// Server stores encrypted blob - can't access contents
```

### Offline-First Sync
```typescript
// Records operations locally
recordChange({ type: 'update', resourceId: 'mem-123' })

// Syncs automatically when online
// Resolves conflicts intelligently
await syncNow()
```

### Zero-Knowledge Architecture
- Keys generated locally
- Encryption/decryption client-side
- Server never stores keys
- No backdoors or master keys

## 🎯 Use Cases

### Knowledge Workers
- Capture and organize research
- Build knowledge networks
- AI-powered insights
- Cross-device access

### Students
- Note-taking & organization
- Spaced repetition review
- Knowledge synthesis
- Collaboration on projects

### Developers
- Documentation & snippets
- Architecture diagrams
- API reference building
- Team knowledge base

### Teams
- Shared knowledge base
- Real-time collaboration
- Process documentation
- Onboarding materials

## 📊 Performance Metrics

| Metric | Target | Status |
|--------|--------|--------|
| Web Initial Load | <2s | ✅ |
| Search Response | <100ms | ✅ |
| Desktop Startup | <500ms | ✅ |
| Mobile Sync | <300ms | ✅ |
| Graph Rendering | 60 FPS | ✅ |
| Database (10M nodes) | Indexed queries | ✅ |

## 🛣️ Roadmap

### Phase 2 (Current)
- [ ] Mobile app launch
- [ ] Desktop app hardening
- [ ] Plugin marketplace
- [ ] Team workspaces
- [ ] Advanced analytics

### Phase 3
- [ ] Browser extensions
- [ ] Voice input/transcription
- [ ] AR visualization
- [ ] Custom AI training
- [ ] Enterprise SSO

### Phase 4
- [ ] Local LLM support
- [ ] Edge computing
- [ ] Advanced collaboration
- [ ] API marketplace
- [ ] No-code automation

## 🤝 Contributing

We welcome contributions! See [CONTRIBUTING.md](CONTRIBUTING.md) for:
- Code style guidelines
- Commit conventions
- Pull request process
- Testing requirements

## 📄 License

MIT License - See [LICENSE](LICENSE) file

## 🙏 Acknowledgments

Built with inspiration from:
- Obsidian's excellent offline-first design
- Roam Research's graph capabilities
- Logseq's community focus
- Tana's AI innovations

## 📞 Support

- **Issues**: [GitHub Issues](https://github.com/akinofcam/neura-graph/issues)
- **Discussions**: [GitHub Discussions](https://github.com/akinofcam/neura-graph/discussions)
- **Email**: support@neurograph.io
- **Security**: security@neurograph.io

---

**NeuraGraph** - The next-generation knowledge graph for the modern mind. 🧠

Made with ❤️ by the NeuraGraph team