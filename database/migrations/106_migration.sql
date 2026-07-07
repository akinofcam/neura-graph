-- Migration 106

-- Up
CREATE TABLE table_106 (
  id UUID PRIMARY KEY,
  name VARCHAR(255),
  created_at TIMESTAMP
);

-- Down
DROP TABLE table_106;
