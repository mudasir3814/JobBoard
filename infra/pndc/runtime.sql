\getenv runtime_password P3_RUNTIME
CREATE ROLE pndc_runtime LOGIN PASSWORD :'runtime_password';
GRANT USAGE ON SCHEMA public TO pndc_runtime;
GRANT SELECT, INSERT, UPDATE, DELETE ON ALL TABLES IN SCHEMA public TO pndc_runtime;
GRANT USAGE ON ALL SEQUENCES IN SCHEMA public TO pndc_runtime;
