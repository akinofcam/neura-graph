# NeuraGraph API Reference

## Base URL
```
http://localhost:5000/api
```

## Authentication
All endpoints require a JWT token in the Authorization header:
```
Authorization: Bearer {token}
```

## Memory Endpoints

### List Memories
```http
GET /memories
```
Query parameters:
- `limit`: Number of results (default: 20)
- `offset`: Number to skip (default: 0)
- `category`: Filter by category
- `tags`: Comma-separated tags
- `sortBy`: 'created', 'updated', 'importance'

Response:
```json
{
  "data": [
    {
      "id": "mem-123",
      "title": "Meeting Notes",
      "content": "...",
      "created": 1688169600000,
      "updated": 1688169600000,
      "tags": ["meeting", "project"],
      "importanceScore": 0.8
    }
  ],
  "total": 100,
  "hasMore": true
}
```

### Create Memory
```http
POST /memories
Content-Type: application/json

{
  "title": "New Memory",
  "content": "Content here",
  "category": "work",
  "tags": ["tag1", "tag2"]
}
```

Response:
```json
{
  "id": "mem-456",
  "title": "New Memory",
  "content": "Content here",
  "created": 1688169600000,
  "updated": 1688169600000,
  "tags": ["tag1", "tag2"],
  "importanceScore": 0.5,
  "syncStatus": "synced"
}
```

### Get Memory
```http
GET /memories/{id}
```

### Update Memory
```http
PATCH /memories/{id}
Content-Type: application/json

{
  "title": "Updated Title",
  "content": "Updated content",
  "tags": ["new-tag"]
}
```

### Delete Memory
```http
DELETE /memories/{id}
```

## Search Endpoints

### Full-Text Search
```http
GET /search/full-text?q={query}&limit={limit}
```

Response:
```json
{
  "results": [
    {
      "node": { ... },
      "score": 0.95,
      "highlights": ["matching text"]
    }
  ]
}
```

### Semantic Search
```http
POST /search/semantic
Content-Type: application/json

{
  "query": "What did I learn?",
  "limit": 10
}
```

Response:
```json
{
  "results": [
    {
      "node": { ... },
      "score": 0.87
    }
  ]
}
```

### Advanced Search
```http
POST /search/advanced
Content-Type: application/json

{
  "filters": {
    "category": "work",
    "tags": ["important"],
    "dateFrom": 1688169600000,
    "dateTo": 1688256000000,
    "people": ["John"],
    "location": "NYC"
  },
  "limit": 20
}
```

## Graph Endpoints

### Get Connected Memories
```http
GET /graph/memories/{id}/connected
```

Query parameters:
- `depth`: Depth of traversal (default: 1)

### Get Relationships
```http
GET /graph/relationships?source={sourceId}&target={targetId}
```

### Create Relationship
```http
POST /graph/relationships
Content-Type: application/json

{
  "sourceId": "mem-123",
  "targetId": "mem-456",
  "type": "RELATED_TO",
  "strength": 0.8
}
```

### Graph Analytics
```http
GET /graph/analytics
```

Response:
```json
{
  "nodeCount": 1500,
  "relationshipCount": 3200,
  "averageDegree": 4.3,
  "densityScore": 0.12,
  "clusteringCoefficient": 0.45,
  "averagePathLength": 3.2
}
```

## AI Endpoints

### Generate Embedding
```http
POST /ai/embedding
Content-Type: application/json

{
  "text": "This is a sample text to embed"
}
```

Response:
```json
{
  "embedding": [0.123, -0.456, 0.789, ...]
}
```

### Summarize Content
```http
POST /ai/summarize
Content-Type: application/json

{
  "content": "Long content to summarize..."
}
```

Response:
```json
{
  "summary": "Short summary of the content"
}
```

### Extract Keywords
```http
POST /ai/keywords
Content-Type: application/json

{
  "text": "Text to extract keywords from"
}
```

Response:
```json
{
  "keywords": ["keyword1", "keyword2", "keyword3"]
}
```

## Sync Endpoints

### Get Sync Status
```http
GET /sync/status
```

Response:
```json
{
  "version": 1234,
  "lastSyncTime": 1688169600000,
  "pendingChanges": 5,
  "conflicts": 0,
  "isSyncing": false
}
```

### Sync Operations
```http
POST /sync/operations
Content-Type: application/json

{
  "operations": [
    {
      "id": "op-123",
      "type": "create",
      "resourceId": "mem-456",
      "timestamp": 1688169600000,
      "data": { ... }
    }
  ]
}
```

## WebSocket Connections

### Real-Time Updates
```
ws://localhost:5000/hub/memory/{memoryId}
```

Listen for updates:
```json
{
  "type": "update",
  "data": {
    "id": "mem-123",
    "updated": 1688169600000
  }
}
```

### Sync Events
```
ws://localhost:5000/hub/sync
```

Receive sync status updates:
```json
{
  "type": "sync-complete",
  "operationIds": ["op-123", "op-124"]
}
```

## Error Responses

### 400 Bad Request
```json
{
  "error": "INVALID_INPUT",
  "message": "Field 'title' is required",
  "details": {
    "field": "title",
    "code": "REQUIRED"
  }
}
```

### 401 Unauthorized
```json
{
  "error": "UNAUTHORIZED",
  "message": "Invalid or missing authentication token"
}
```

### 404 Not Found
```json
{
  "error": "NOT_FOUND",
  "message": "Memory with id 'mem-999' not found"
}
```

### 429 Too Many Requests
```json
{
  "error": "RATE_LIMITED",
  "message": "Too many requests. Retry after 60 seconds"
}
```

### 500 Internal Server Error
```json
{
  "error": "INTERNAL_ERROR",
  "message": "An unexpected error occurred"
}
```

## Rate Limiting

- 100 requests per minute for authenticated users
- 1000 requests per hour for bulk operations
- 10 requests per second for real-time updates

Headers in response:
```
X-RateLimit-Limit: 100
X-RateLimit-Remaining: 87
X-RateLimit-Reset: 1688169660
```

## Pagination

All list endpoints support pagination:
- `limit`: Maximum results (1-100, default: 20)
- `offset`: Number to skip (default: 0)

Response includes:
```json
{
  "data": [...],
  "total": 1000,
  "limit": 20,
  "offset": 0,
  "hasMore": true
}
```
