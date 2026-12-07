-- Учебная модель части схемы ПК-конфигуратора. Не применять к рабочей MySQL.
-- Запуск через psql в новой пустой PostgreSQL БД pc_lab.
\set ON_ERROR_STOP on
BEGIN;
CREATE ROLE pc_runtime NOLOGIN;
CREATE ROLE pc_catalog NOLOGIN;
CREATE ROLE pc_auditor NOLOGIN;

REVOKE ALL ON DATABASE pc_lab FROM PUBLIC;
REVOKE ALL ON SCHEMA public FROM PUBLIC;
GRANT CONNECT ON DATABASE pc_lab TO pc_runtime, pc_catalog, pc_auditor;
GRANT USAGE ON SCHEMA public TO pc_runtime, pc_catalog, pc_auditor;

CREATE TABLE users (
    login varchar(100) PRIMARY KEY,
    password varchar(255) NOT NULL,
    role varchar(10) NOT NULL CHECK (role IN ('user', 'admin'))
);
CREATE TABLE cpus (
    id integer PRIMARY KEY,
    name varchar(100) NOT NULL
);
CREATE TABLE configs (
    id integer PRIMARY KEY,
    user_login varchar(100) NOT NULL REFERENCES users(login) ON DELETE RESTRICT,
    name varchar(100) NOT NULL CHECK (length(trim(name)) > 0),
    cpu_id integer NOT NULL REFERENCES cpus(id) ON DELETE RESTRICT
);
CREATE TABLE audit_log (
    id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    actor text NOT NULL,
    action text NOT NULL,
    object_name text NOT NULL,
    event_time timestamptz NOT NULL DEFAULT clock_timestamp()
);

CREATE FUNCTION public.record_change() RETURNS trigger
LANGUAGE plpgsql SECURITY DEFINER SET search_path = pg_catalog AS $$
BEGIN
    INSERT INTO public.audit_log (actor, action, object_name)
    VALUES (session_user, TG_OP, TG_TABLE_NAME);
    RETURN NULL;
END;
$$;
REVOKE ALL ON FUNCTION public.record_change() FROM PUBLIC;

CREATE TRIGGER audit_users AFTER INSERT OR UPDATE OR DELETE ON users
FOR EACH ROW EXECUTE FUNCTION public.record_change();
CREATE TRIGGER audit_cpus AFTER INSERT OR UPDATE OR DELETE ON cpus
FOR EACH ROW EXECUTE FUNCTION public.record_change();
CREATE TRIGGER audit_configs AFTER INSERT OR UPDATE OR DELETE ON configs
FOR EACH ROW EXECUTE FUNCTION public.record_change();

GRANT SELECT ON cpus TO pc_runtime, pc_catalog;
GRANT SELECT, INSERT, UPDATE, DELETE ON configs TO pc_runtime;
GRANT INSERT, UPDATE, DELETE ON cpus TO pc_catalog;
GRANT SELECT ON audit_log TO pc_auditor;

-- Поле password заполняется bcrypt-хэшем при создании учебной записи.
-- Приложение с этой схемой не связано. pc_runtime — роль доверенного сервиса.
COMMIT;
