CREATE ROLE readonly_group NOLOGIN;
GRANT CONNECT ON DATABASE lab3_supplier_db TO readonly_group;
GRANT USAGE ON SCHEMA public TO readonly_group;
GRANT SELECT ON ALL TABLES IN SCHEMA TO readonly_group;

CREATE ROLE maxim_shilnikov LOGIN PASSWORD 123;
GRANT maxim_shilnikov TO readonly_group;

