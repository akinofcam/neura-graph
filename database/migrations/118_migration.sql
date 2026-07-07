-- Migration 118

-- Up
CREATE TABLE table_118 (
  id UUID PRIMARY KEY,
  name VARCHAR(255),
  created_at TIMESTAMP
);

-- Down
DROP TABLE table_118;
