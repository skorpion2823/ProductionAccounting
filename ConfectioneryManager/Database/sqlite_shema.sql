DROP TABLE IF EXISTS release_lines;
DROP TABLE IF EXISTS release_date;
DROP TABLE IF EXISTS recipe;
DROP TABLE IF EXISTS products_reference;
DROP TABLE IF EXISTS ingredients_reference;

CREATE TABLE ingredients_reference (
    id_ingredient INTEGER PRIMARY KEY AUTOINCREMENT,
    ingredient TEXT NOT NULL,
    price DECIMAL(10, 2) NOT NULL
);

CREATE TABLE products_reference (
    id_product INTEGER PRIMARY KEY AUTOINCREMENT,
    product TEXT NOT NULL,
    price DECIMAL(10, 2) NOT NULL
);

CREATE TABLE recipe (
    id_product INTEGER NOT NULL,
    id_ingredient INTEGER NOT NULL,
    line_number INTEGER NOT NULL,
    quantity INTEGER NOT NULL,
    PRIMARY KEY (id_product, id_ingredient),
    FOREIGN KEY (id_product) REFERENCES products_reference(id_product) ON DELETE CASCADE,
    FOREIGN KEY (id_ingredient) REFERENCES ingredients_reference(id_ingredient) ON DELETE CASCADE
);

CREATE TABLE release_date (
    id_release INTEGER PRIMARY KEY AUTOINCREMENT,
    release_date TEXT NOT NULL
);

CREATE TABLE release_lines (
    id_release INTEGER NOT NULL,
    id_product INTEGER NOT NULL,
    line_number INTEGER NOT NULL,
    quantity INTEGER NOT NULL,
    PRIMARY KEY (id_release, id_product),
    FOREIGN KEY (id_release) REFERENCES release_date(id_release) ON DELETE CASCADE,
    FOREIGN KEY (id_product) REFERENCES products_reference(id_product) ON DELETE CASCADE
);

INSERT INTO ingredients_reference (ingredient, price) VALUES 
('Мука', 30),
('Яйца', 50),
('Молоко', 100);

INSERT INTO products_reference (product, price) VALUES 
('Наполеон', 900),
('Прага', 1500),
('Муравейник', 1000);

INSERT INTO recipe (id_product, id_ingredient, line_number, quantity) VALUES 
(1, 1, 1, 400),
(1, 2, 2, 50),
(1, 3, 3, 50);

INSERT INTO release_date (release_date) VALUES ('2025-12-03');

INSERT INTO release_lines (id_release, id_product, line_number, quantity) VALUES 
(1, 1, 1, 7),
(1, 2, 2, 8),
(1, 3, 3, 7);