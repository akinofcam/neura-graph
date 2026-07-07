-- Migration 104

-- Up
CREATE TABLE table_104 (
  id UUID PRIMARY KEY,
  name VARCHAR(255),
  created_at TIMESTAMP
);

-- Down
DROP TABLE table_104;
