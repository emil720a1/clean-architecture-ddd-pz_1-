CREATE TABLE IF NOT EXISTS orders (
    id          uuid PRIMARY KEY,
    customer_id uuid NOT NULL,
    status      text NOT NULL
        CHECK (status IN ('Draft', 'Confirmed', 'Cancelled'))
);

CREATE TABLE IF NOT EXISTS order_items (
    order_id     uuid NOT NULL
        REFERENCES orders(id) ON DELETE CASCADE,
    line_number  integer NOT NULL CHECK (line_number > 0),
    product_id   uuid NOT NULL,
    product_name text NOT NULL,
    unit_price   numeric(12, 2) NOT NULL CHECK (unit_price >= 0),
    quantity     integer NOT NULL CHECK (quantity > 0),

    PRIMARY KEY (order_id, line_number)
);
