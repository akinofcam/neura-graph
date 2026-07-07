-- Migration 129

-- Up
CREATE TABLE table_129 (
  id UUID PRIMARY KEY,
  name VARCHAR(255),
  created_at TIMESTAMP
);

-- Down
DROP TABLE table_129;
