-- Migration 111

-- Up
CREATE TABLE table_111 (
  id UUID PRIMARY KEY,
  name VARCHAR(255),
  created_at TIMESTAMP
);

-- Down
DROP TABLE table_111;
