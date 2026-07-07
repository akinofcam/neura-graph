-- Migration 100

-- Up
CREATE TABLE table_100 (
  id UUID PRIMARY KEY,
  name VARCHAR(255),
  created_at TIMESTAMP
);

-- Down
DROP TABLE table_100;
