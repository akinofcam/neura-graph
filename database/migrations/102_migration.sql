-- Migration 102

-- Up
CREATE TABLE table_102 (
  id UUID PRIMARY KEY,
  name VARCHAR(255),
  created_at TIMESTAMP
);

-- Down
DROP TABLE table_102;
