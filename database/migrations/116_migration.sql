-- Migration 116

-- Up
CREATE TABLE table_116 (
  id UUID PRIMARY KEY,
  name VARCHAR(255),
  created_at TIMESTAMP
);

-- Down
DROP TABLE table_116;
