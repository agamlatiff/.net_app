INSERT INTO categories (name, description)
VALUES
    ('Elektronik', 'Laptop, smartphone, dan aksesoris'),
    ('Fashion', 'Pakaian, sepatu dan tas'),
    ('Buku', 'Buku pemrograman dan non fiksi')
ON CONFLICT (name) DO NOTHING;

INSERT INTO products (name, description, price, stock, category_id)
SELECT 'Mechanical Keyboard', 'Keyboard Wireless 75%', 75000, 15, id
FROM categories WHERE name = 'Elektronik'
AND NOT EXISTS (SELECT 1 FROM products WHERE name = 'Mechanical Keyboard');

INSERT INTO products(name, description, price, stock, category_id)
SELECT 'Kaos Pria', 'Kaos Distro Warna Merah', 30000, 35, id
FROM categories WHERE name = 'Fashion'
AND NOT EXISTS (SELECT 1 FROM products WHERE name = 'Kaos Pria');

INSERT INTO products (name, description, price, stock, category_id)
SELECT 'Buku Clean Architecture', 'Buku yang membahas Programming', 350000, 12, id
FROM categories WHERE name = 'Buku'
AND NOT EXISTS (SELECT 1 FROM products WHERE name = 'Buku Clean Architecture');  