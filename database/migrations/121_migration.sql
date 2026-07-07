-- Migration 121

-- Up
CREATE TABLE table_121 (
  id UUID PRIMARY KEY,
  name VARCHAR(255),
  created_at TIMESTAMP
);

-- Down
DROP TABLE table_121;
