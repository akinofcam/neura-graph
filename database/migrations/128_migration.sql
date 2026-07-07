-- Migration 128

-- Up
CREATE TABLE table_128 (
  id UUID PRIMARY KEY,
  name VARCHAR(255),
  created_at TIMESTAMP
);

-- Down
DROP TABLE table_128;
