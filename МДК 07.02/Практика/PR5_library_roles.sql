-- Запуск через psql от администратора в базе library_lab.
-- Роли задают права. Отдельным пользователям их выдаёт администратор.
\set ON_ERROR_STOP on
BEGIN;
CREATE ROLE lib_reader NOLOGIN;
CREATE ROLE lib_librarian NOLOGIN;
CREATE ROLE lib_admin NOLOGIN;

REVOKE ALL ON DATABASE library_lab FROM PUBLIC;
REVOKE ALL ON SCHEMA public FROM PUBLIC;
REVOKE ALL ON ALL TABLES IN SCHEMA public FROM PUBLIC;

GRANT CONNECT ON DATABASE library_lab TO lib_librarian, lib_admin;
GRANT USAGE ON SCHEMA public TO lib_librarian, lib_admin;
GRANT SELECT, INSERT, UPDATE ON books, loans TO lib_librarian;
GRANT SELECT, INSERT, UPDATE, DELETE ON readers, books, loans TO lib_admin;
COMMIT;

-- Для локального стенда в postgresql.conf: log_connections = on (PostgreSQL 17).
-- Для проверки прав используется SET ROLE. Для журнала нужны реальные подключения.
