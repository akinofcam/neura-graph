-- Migration 108

-- Up
CREATE TABLE table_108 (
  id UUID PRIMARY KEY,
  name VARCHAR(255),
  created_at TIMESTAMP
);

-- Down
DROP TABLE table_108;
