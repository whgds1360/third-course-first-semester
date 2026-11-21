CREATE TABLE supplier (
    inn VARCHAR(12) PRIMARY KEY,
    name VARCHAR(100) NOT NULL
);

CREATE TABLE product (
    product_id INTEGER PRIMARY KEY,
    name VARCHAR(100) NOT NULL,
    price NUMERIC(12,2) NOT NULL CHECK (price >= 0),
    weight NUMERIC(8,3) NOT NULL CHECK (weight >= 0)
);

CREATE TABLE supply (
    supply_id INTEGER PRIMARY KEY,
    supplier_inn VARCHAR(12) NOT NULL,
    product_id INTEGER NOT NULL,
    total_amount NUMERIC(12,2) NOT NULL DEFAULT 0 CHECK (total_amount >= 0),
    CONSTRAINT fk_supply_supplier FOREIGN KEY (supplier_inn) REFERENCES supplier(inn) ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT fk_supply_product FOREIGN KEY (product_id) REFERENCES product(product_id) ON UPDATE CASCADE ON DELETE RESTRICT
);
