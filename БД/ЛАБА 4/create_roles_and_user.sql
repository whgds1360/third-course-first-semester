CREATE ROLE readonly_group NOLOGIN;
GRANT CONNECT ON DATABASE lab3_supplier_db TO readonly_group;
GRANT USAGE ON SCHEMA public TO readonly_group;
GRANT SELECT ON ALL TABLES IN SCHEMA public TO readonly_group;

ALTER DEFAULT PRIVILEGES IN SCHEMA public
GRANT SELECT ON TABLES TO readonly_group;

CREATE ROLE maxim_shilnikov LOGIN PASSWORD '123';
GRANT readonly_group TO maxim_shilnikov;
