-- Migration 123

-- Up
CREATE TABLE table_123 (
  id UUID PRIMARY KEY,
  name VARCHAR(255),
  created_at TIMESTAMP
);

-- Down
DROP TABLE table_123;
