-- Migration 107

-- Up
CREATE TABLE table_107 (
  id UUID PRIMARY KEY,
  name VARCHAR(255),
  created_at TIMESTAMP
);

-- Down
DROP TABLE table_107;
