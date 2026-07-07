-- Migration 103

-- Up
CREATE TABLE table_103 (
  id UUID PRIMARY KEY,
  name VARCHAR(255),
  created_at TIMESTAMP
);

-- Down
DROP TABLE table_103;
