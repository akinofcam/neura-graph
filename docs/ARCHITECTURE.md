# NeuraGraph - Architecture Documentation

## Overview

NeuraGraph is a modern, cross-platform knowledge management system built with a monorepo architecture. It provides offline-first capabilities, end-to-end encryption, and real-time collaboration across web, desktop, and mobile platforms.

## System Architecture

```
┌─────────────────────────────────────────────────────────┐
│              Multi-Platform Applications                │
├──────────────────┬──────────────────┬──────────────────┤
│   Web (React)    │ Desktop (Tauri)  │  Mobile (RN)     │
│   Vite + TS      │   Tauri + TS     │   RN + TS        │
└────────┬─────────┴────────┬─────────┴────────┬──────────┘
         │                  │                  │
         └──────────────────┴──────────────────┘
                     │
         ┌───────────▼───────────┐
         │   Shared Core Layer   │
         ├───────────────────────┤
         │  @neura-graph/shared  │  Types & interfaces
         │  @neura-graph/ui      │  UI components
         │  @neura-graph/hooks   │  React hooks
         │  @neura-graph/sync    │  Sync engine
         │  @neura-graph/encryption  │  E2E encryption
         └───────────┬───────────┘
                     │
     ┌───────────────┼───────────────┐
     │               │               │
     ▼               ▼               ▼
 ┌────────┐  ┌─────────────┐  ┌──────────┐
 │LocalDB │  │  API Layer  │  │Encryption│
 │IndexDB │  │ ASP.NET 9   │  │TweetNaCl │
 │ SQLite │  │   REST/WS   │  │  Auth    │
 └────────┘  └──────┬──────┘  └──────────┘
                    │
     ┌──────────────┼──────────────┐
     │              │              │
     ▼              ▼              ▼
 ┌──────────┐ ┌──────────┐ ┌──────────┐
 │PostgreSQL│ │  Neo4j   │ │  Redis   │
 │pgvector  │ │ Graphs   │ │ Cache    │
 │ Metadata │ │Relations │ │ Sessions │
 └──────────┘ └──────────┘ └──────────┘
```

## Core Components

### 1. Sync Engine (@neura-graph/sync)

**Offline-First Architecture**
- Local-first data storage
- Automatic background sync
- Operational Transform for conflict resolution
- Vector clock versioning

```typescript
// Usage
const engine = new OfflineFirstSyncEngine()
engine.recordOperation({
  type: 'create',
  resourceId: 'mem-123',
  userId: 'user-456',
})
const conflicts = await engine.merge(remoteOperations)
```

**Key Features:**
- Detects and resolves conflicts automatically
- Exponential backoff for resilience
- WebSocket-based real-time sync
- Batch operations for efficiency

### 2. Encryption Module (@neura-graph/encryption)

**E2E Encryption**
- TweetNaCl (Curve25519, ChaCha20-Poly1305, BLAKE2b)
- Client-side encryption
- Server never sees plaintext
- Per-user keypairs

```typescript
// Usage
const keyPair = generateKeyPair()
const encrypted = encryptData(sensitiveData, keyPair.publicKey, keyPair.secretKey)
// Store encrypted data safely
await store.save(encrypted)
```

### 3. Hooks Layer (@neura-graph/hooks)

**Custom React Hooks**
- `useOfflineSync()` - Offline sync management
- `useMemorySearch()` - Memory queries with caching
- `useCreateMemory()` - Memory mutations
- `useRealtimeUpdates()` - WebSocket subscriptions
- `useGraphAnalytics()` - Graph statistics

### 4. UI Component Library (@neura-graph/ui)

**Reusable Components**
- GraphVisualization - Interactive graph rendering
- MemoryTimeline - Chronological browsing
- AIChatInterface - Chat with streaming
- AdvancedSearch - Filtered search UI
- SyncStatus - Sync indicator

## Data Models

### Memory Node
```typescript
{
  id: string
  title: string
  content: string
  summary?: string
  created: number
  updated: number
  embedding?: number[]        // For semantic search
  importanceScore: number
  sentiment?: 'positive' | 'neutral' | 'negative'
  location?: string
  people?: string[]
  projects?: string[]
  category?: string
  tags: string[]
  confidence: number
  tokenCount: number
  language: string
  encrypted?: boolean
  syncStatus?: 'synced' | 'pending' | 'failed' | 'conflict'
}
```

### Relationships
```typescript
{
  id: string
  sourceId: string
  targetId: string
  type: 'CONNECTED_TO' | 'RELATED_TO' | 'REFERENCES' | 'CONTRADICTS' | 'EXTENDS'
  strength: number
  metadata?: Record<string, any>
}
```

## Backend Architecture

### ASP.NET Core 9 API
- **Authentication**: JWT + Multi-factor
- **AI Engine**: Semantic Kernel + OpenAI
- **Graph Engine**: Neo4j driver
- **Search**: Full-text + Semantic (pgvector)
- **Real-time**: SignalR WebSockets
- **Jobs**: Hangfire background processing
- **Validation**: FluentValidation
- **CQRS**: MediatR pattern

### Database Schema

**PostgreSQL (Primary Storage)**
- Memory nodes with embeddings
- User accounts & sessions
- Audit logs
- Search indices

**Neo4j (Graph Storage)**
- Node relationships
- Graph queries
- Path analysis
- Clustering

**Redis (Caching)**
- Session cache
- Query results cache
- Real-time updates

## Security Architecture

### Authentication Flow
1. User registers/logs in
2. JWT token issued (short-lived)
3. Refresh token stored securely (long-lived)
4. All requests include Authorization header
5. MFA optional for sensitive operations

### Encryption Flow
1. User generates keypair (client-side)
2. Public key stored on server
3. Data encrypted before sending to server
4. Server stores encrypted data
5. User decrypts data client-side

### Network Security
- HTTPS only in production
- CORS restrictions
- Rate limiting per user
- Audit logging of all operations
- SQL injection prevention

## Performance Optimization

### Frontend
- Code splitting by platform
- Lazy loading routes
- IndexedDB for local caching
- Service Workers for offline support
- Virtual scrolling for large lists

### Backend
- Database query optimization
- Redis caching layer
- Connection pooling
- Batch API endpoints
- Compression (gzip)

### Mobile
- Native modules where needed
- Image optimization
- Memory management
- Battery optimization

## Deployment Architecture

### Web
```
GitHub → Actions → Docker → Registry
  ↓
  → AWS S3 (static) + CloudFront
  → ECS (API)
  → RDS (PostgreSQL)
  → ElastiCache (Redis)
```

### Desktop
```
GitHub Releases
  → .dmg (macOS)
  → .exe (Windows)
  → .AppImage (Linux)
  → Auto-update via Tauri
```

### Mobile
```
App Store (iOS)
Play Store (Android)
  → Over-the-air updates via CodePush
```

## Scalability Patterns

### Horizontal Scaling
- Stateless API servers
- Distributed cache (Redis)
- Database replication
- Read replicas for queries

### Caching Strategy
- L1: Browser cache (Service Worker)
- L2: Browser storage (IndexedDB)
- L3: Server cache (Redis)
- L4: Database query cache

### Queue System
- Background jobs via Hangfire
- Memory embedding processing
- Graph analysis jobs
- Report generation

## Monitoring & Observability

### Metrics
- API response times
- Database query performance
- Sync success rates
- Error rates by type
- User engagement metrics

### Logging
- Structured logging (JSON)
- Log levels: DEBUG, INFO, WARN, ERROR
- Centralized logging (ELK stack)
- Audit trail for compliance

### Tracing
- Distributed tracing (OpenTelemetry)
- Trace propagation across services
- Performance bottleneck identification

## Future Roadmap

### Phase 2
- [ ] Real-time collaboration cursors
- [ ] More AI models (local + cloud)
- [ ] Plugin marketplace
- [ ] Team workspaces
- [ ] Advanced reporting

### Phase 3
- [ ] Browser extension
- [ ] Voice input
- [ ] AR visualization
- [ ] Custom AI training
- [ ] Enterprise SSO

## References

- [Operational Transform](https://en.wikipedia.org/wiki/Operational_transformation)
- [End-to-End Encryption](https://en.wikipedia.org/wiki/End-to-end_encryption)
- [Offline-First Architecture](https://offlinefirst.org/)
- [CRDT: Conflict-free Replicated Data Types](https://crdt.tech/)
