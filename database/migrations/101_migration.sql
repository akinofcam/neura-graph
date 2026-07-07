-- Migration 101

-- Up
CREATE TABLE table_101 (
  id UUID PRIMARY KEY,
  name VARCHAR(255),
  created_at TIMESTAMP
);

-- Down
DROP TABLE table_101;
