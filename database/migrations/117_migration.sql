-- Migration 117

-- Up
CREATE TABLE table_117 (
  id UUID PRIMARY KEY,
  name VARCHAR(255),
  created_at TIMESTAMP
);

-- Down
DROP TABLE table_117;
