Development Plan for NeuraGraph

┌─────────────────────────────────────────────────────┐
│                   TypeScript Frontend               │
│                                                     │
│ React + Vite + Tailwind + Cytoscape.js              │
│                                                     │
│ Dashboard                                           │
│ Memory Graph                                        │
│ AI Chat                                              │	
│ Timeline                                             │
│ Search                                               │
│ Projects                                             │
└──────────────────────────────┬──────────────────────┘
                              │
                  SignalR WebSockets
                              │
──────────────────────── REST API ───────────────────────
                              │
┌──────────────────────────────▼────────────────────────┐
│                 ASP.NET Core 9 Backend               │
│                                                      │
│ Authentication                                       │
│ AI Engine                                            │
│ Graph Engine                                         │
│ Search Engine                                        │
│ Memory Engine                                        │
│ Embedding Engine                                     │
│ Scheduler                                            │
│ Plugins                                               │
└───────────────┬──────────────────────────────────────┘
               │
     PostgreSQL + pgvector
               │
     Neo4j Graph Database
               │
     Redis Cache
               │
Blob Storage (Images / Files)

Technology Stack
Backend
ASP.NET Core 9

C#

Entity Framework Core

SignalR

Background Services

MassTransit

FluentValidation

MediatR

Hangfire

Semantic Kernel

OpenAI API

Redis

Neo4j

PostgreSQL

pgvector

MinIO

Frontend
React

TypeScript

Vite

TailwindCSS

TanStack Query

React Router

Zustand

Framer Motion

Cytoscape.js

Monaco Editor

TipTap

Floating UI

React Flow

Folder Structure
MemoryAI/

src/

   Backend/

       Api/

       AI/

       Graph/

       Search/

       Memory/

       Scheduler/

       Authentication/

       Shared/

   Frontend/

       components/

       pages/

       graph/

       chat/

       timeline/

       ai/

       settings/

       hooks/

       stores/

       services/

       types/

database/

docker/

scripts/

tests/

docs/

Database Design
Memory Node
Id

Title

Content

Summary

Created

Updated

Embedding

ImportanceScore

Sentiment

Location

People

Projects

Category

Tags

Confidence

TokenCount

Language

Relationships
CONNECTED_TO

RELATED_TO

REFERENCES

CHILD_OF

PARENT_OF

LOCATED_IN

MENTIONS

CREATED_AFTER

SIMILAR

DUPLICATE

BELONGS_TO

INSPIRED_BY

CONFLICTS_WITH

Example
Vacation

│

├── Japan

│      ├── Tokyo

│      ├── Osaka

│      │      ├── Ramen

│      │      ├── Budget

│      │      └── Hotel

│      └── Flights

│

└── Photos
Every node exists independently.
The AI continuously builds edges.

AI Pipeline
When a user types
Going to Osaka next April.

Budget is around $5000.

Need good ramen places.

Flying with Qantas.
Pipeline
↓

Summarize

↓

Extract entities

↓

Generate embeddings

↓

Find similar nodes

↓

Detect duplicates

↓

Create graph edges

↓

Store embeddings

↓

Update timeline

↓

Update graph

AI Agents
Memory Agent
Creates nodes.

Relationship Agent
Creates graph edges.
Example
Osaka

↓

CONNECTED_TO

↓

Japan

Context Agent
Every question retrieves
Relevant memories

Recent memories

Connected memories

Semantic matches

Timeline

Importance
before asking the LLM.

Reflection Agent
Runs every night.
Looks for

Duplicate ideas

Forgotten projects

Broken relationships

Unfinished tasks

Goals

Dead links

Suggestion Agent
Every morning
You mentioned Japan six months ago.

Flights are now cheaper.

Continue planning?

Graph Engine
Neo4j handles
Shortest path

Relationship scoring

Central nodes

Clusters

Recommendations

Similarity

Search Engine
Three searches happen simultaneously.
1
Keyword
ramen Osaka

2
Semantic
Embedding similarity

3
Graph traversal
Vacation

↓

Japan

↓

Osaka

↓

Budget

↓

Restaurant
Results merged.

AI Chat
Instead of
Search notes
The prompt becomes
Question

+

Relevant memories

+

Related memories

+

Timeline

+

Connected graph

+

Embeddings
Then
GPT

↓

Answer

Frontend Pages
Dashboard
Today's memories

Suggestions

Recent activity

AI insights

Graph health

Graph
Interactive
Zoom

Expand

Collapse

Search

Drag

Pin

Highlight

Relationship editing

Timeline
2023

↓

Vacation

↓

Japan

↓

Budget

↓

Photos

↓

Restaurants

Chat
What was the ramen place connected to Osaka budget?
AI
Ichiran

Budget

$25

Connected because

Vacation

↓

Japan

↓

Osaka

↓

Restaurant

↓

Expense

Projects
Programming

Business

Travel

Ideas

Research
Everything links together.

Backend Modules
MemoryService

GraphService

EmbeddingService

RelationshipService

NodeService

ChatService

AIService

SearchService

TimelineService

NotificationService

AnalyticsService

C# Services
IMemoryRepository

IGraphRepository

IAIProvider

IEmbeddingService

IRelationshipEngine

INodeScorer

ISemanticSearch

IReflectionEngine

IContextAssembler

API Endpoints
POST

/api/memory

GET

/api/memory/{id}

POST

/api/chat

POST

/api/search

GET

/api/graph

POST

/api/graph/connect

POST

/api/graph/suggest

POST

/api/embedding

POST

/api/reflection

GET

/api/timeline

POST

/api/files

Future Features
✅ Voice memories
✅ OCR
✅ PDF ingestion
✅ Email ingestion
✅ Calendar sync
✅ Browser extension
✅ Mobile app
✅ AI-generated summaries
✅ Memory importance ranking
✅ Automatic duplicate detection
✅ Daily reflection
✅ Weekly review
✅ Relationship confidence scores
✅ Multi-user collaboration
✅ Offline mode with sync

Scalability
Frontend

↓

API Gateway

↓

Memory Service

↓

Graph Service

↓

AI Service

↓

Embedding Service

↓

Search Service

↓

Notification Service

↓

Redis

↓

Neo4j

↓

PostgreSQL

↓

Blob Storage
Every service can scale independently using containers (Docker) and orchestration platforms like Kubernetes.
Overall Architecture Maturity
This design is closer to an enterprise-grade "second brain" platform than a conventional note-taking app. By combining:
ASP.NET Core (C#) for a high-performance backend
React + TypeScript for a responsive frontend
Neo4j for relationship-first storage
PostgreSQL + pgvector for structured data and semantic search
Redis for caching
SignalR for real-time updates
AI agents for relationship discovery, reflection, and contextual retrieval


