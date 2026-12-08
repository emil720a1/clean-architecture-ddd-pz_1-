CREATE TABLE IF NOT EXISTS products (
    id              uuid PRIMARY KEY,
    name            text NOT NULL,
    price           numeric(12, 2) NOT NULL CHECK (price >= 0),
    is_available    boolean NOT NULL DEFAULT true,
    stock_quantity  integer NOT NULL DEFAULT 0 CHECK (stock_quantity >= 0)
);

INSERT INTO products (id, name, price, is_available, stock_quantity)
VALUES
    ('11111111-1111-1111-1111-111111111111', 'Механічна клавіатура', 2499.00, true, 10),
    ('22222222-2222-2222-2222-222222222222', 'Бездротова миша', 1299.00, true, 10),
    ('33333333-3333-3333-3333-333333333333', 'USB-C хаб', 899.00, true, 10)
    ON CONFLICT (id) DO NOTHING;
