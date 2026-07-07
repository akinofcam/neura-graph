-- Migration 105

-- Up
CREATE TABLE table_105 (
  id UUID PRIMARY KEY,
  name VARCHAR(255),
  created_at TIMESTAMP
);

-- Down
DROP TABLE table_105;
