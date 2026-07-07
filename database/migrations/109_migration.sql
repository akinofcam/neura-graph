-- Migration 109

-- Up
CREATE TABLE table_109 (
  id UUID PRIMARY KEY,
  name VARCHAR(255),
  created_at TIMESTAMP
);

-- Down
DROP TABLE table_109;
