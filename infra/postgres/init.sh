#!/bin/sh
set -eu
psql -X -v ON_ERROR_STOP=1 --username "$POSTGRES_USER" --dbname postgres <<'SQL'
\getenv dev DEV_DB_USER
\getenv test TEST_DB_USER
\getenv devpw DEV_DB_PASSWORD
\getenv testpw TEST_DB_PASSWORD
CREATE ROLE :"dev" LOGIN PASSWORD :'devpw';
CREATE ROLE :"test" LOGIN PASSWORD :'testpw';
CREATE DATABASE jobboard_dev;
CREATE DATABASE jobboard_test;
REVOKE ALL ON DATABASE jobboard_dev, jobboard_test FROM PUBLIC;
GRANT CONNECT ON DATABASE jobboard_dev TO :"dev";
GRANT CONNECT ON DATABASE jobboard_test TO :"test";
\connect jobboard_dev
REVOKE ALL ON SCHEMA public FROM PUBLIC;
GRANT USAGE, CREATE ON SCHEMA public TO :"dev";
CREATE EXTENSION pg_trgm;
\connect jobboard_test
REVOKE ALL ON SCHEMA public FROM PUBLIC;
GRANT USAGE, CREATE ON SCHEMA public TO :"test";
CREATE EXTENSION pg_trgm;
CREATE SCHEMA guard;
CREATE TABLE guard.test_target (marker boolean PRIMARY KEY);
INSERT INTO guard.test_target VALUES(true);
GRANT USAGE ON SCHEMA guard TO :"test";
GRANT SELECT ON guard.test_target TO :"test";
SQL
