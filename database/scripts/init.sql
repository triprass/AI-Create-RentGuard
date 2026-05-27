-- ═══════════════════════════════════════════════════════════════════════════
-- RentGuard Finance — PostgreSQL Initialization Script
-- Runs once on first container startup
-- ═══════════════════════════════════════════════════════════════════════════

-- Enable UUID extension
CREATE EXTENSION IF NOT EXISTS "uuid-ossp";

-- Enable pg_trgm for full-text search
CREATE EXTENSION IF NOT EXISTS "pg_trgm";

-- Enable citext for case-insensitive text
CREATE EXTENSION IF NOT EXISTS "citext";

-- Set timezone
SET timezone = 'Asia/Jakarta';

-- Create application schema
CREATE SCHEMA IF NOT EXISTS rentguard;

-- Grant privileges
GRANT ALL PRIVILEGES ON SCHEMA rentguard TO rentguard_user;
GRANT ALL PRIVILEGES ON ALL TABLES IN SCHEMA rentguard TO rentguard_user;
GRANT ALL PRIVILEGES ON ALL SEQUENCES IN SCHEMA rentguard TO rentguard_user;

-- ── Audit Log Table (shared infrastructure) ──────────────────────────────────
-- EF Core migrations will create domain tables.
-- This table is for raw audit logging outside EF scope.

CREATE TABLE IF NOT EXISTS rentguard.audit_logs (
    id          UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    table_name  VARCHAR(100) NOT NULL,
    record_id   UUID NOT NULL,
    action      VARCHAR(20) NOT NULL CHECK (action IN ('INSERT', 'UPDATE', 'DELETE')),
    old_values  JSONB,
    new_values  JSONB,
    changed_by  VARCHAR(255),
    changed_at  TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE INDEX IF NOT EXISTS idx_audit_logs_table_record
    ON rentguard.audit_logs (table_name, record_id);

CREATE INDEX IF NOT EXISTS idx_audit_logs_changed_at
    ON rentguard.audit_logs (changed_at DESC);

-- ── Comments ─────────────────────────────────────────────────────────────────
COMMENT ON SCHEMA rentguard IS 'RentGuard Finance application schema';
COMMENT ON TABLE rentguard.audit_logs IS 'Raw audit trail for all data changes';
