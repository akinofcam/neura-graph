-- Migration 112

-- Up
CREATE TABLE table_112 (
  id UUID PRIMARY KEY,
  name VARCHAR(255),
  created_at TIMESTAMP
);

-- Down
DROP TABLE table_112;
