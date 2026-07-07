-- Migration 119

-- Up
CREATE TABLE table_119 (
  id UUID PRIMARY KEY,
  name VARCHAR(255),
  created_at TIMESTAMP
);

-- Down
DROP TABLE table_119;
