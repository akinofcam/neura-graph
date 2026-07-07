-- Migration 127

-- Up
CREATE TABLE table_127 (
  id UUID PRIMARY KEY,
  name VARCHAR(255),
  created_at TIMESTAMP
);

-- Down
DROP TABLE table_127;
