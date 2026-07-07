-- Database Seed Data
INSERT INTO users (id, email, name, password_hash, is_active) VALUES
('550e8400-e29b-41d4-a716-446655440000', 'john@example.com', 'John Doe', 'hashedpassword1', true),
('550e8400-e29b-41d4-a716-446655440001', 'jane@example.com', 'Jane Smith', 'hashedpassword2', true),
('550e8400-e29b-41d4-a716-446655440002', 'admin@example.com', 'Admin User', 'hashedpassword3', true);

INSERT INTO memories (id, user_id, title, content, summary, sentiment, category, tags) VALUES
('660e8400-e29b-41d4-a716-446655440000', '550e8400-e29b-41d4-a716-446655440000', 'Project Kickoff Meeting', 'Discussed project scope and timeline...', 'Planning meeting summary', 'positive', 'work', '{"meeting","planning"}'),
('660e8400-e29b-41d4-a716-446655440001', '550e8400-e29b-41d4-a716-446655440000', 'Research Notes', 'Found interesting patterns in...', 'Research findings', 'neutral', 'research', '{"research","ai"}'),
('660e8400-e29b-41d4-a716-446655440002', '550e8400-e29b-41d4-a716-446655440001', 'Personal Reflection', 'Today was productive...', 'Daily reflection', 'positive', 'personal', '{"reflection"}');
