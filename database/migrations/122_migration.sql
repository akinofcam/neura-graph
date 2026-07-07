-- Migration 122

-- Up
CREATE TABLE table_122 (
  id UUID PRIMARY KEY,
  name VARCHAR(255),
  created_at TIMESTAMP
);

-- Down
DROP TABLE table_122;
