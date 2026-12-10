INSERT INTO
    addresstypes (addresstypename)
VALUES ('Besöksadress'),
    ('Fakturaadress'),
    ('Leveransadress')
ON CONFLICT (addresstypename) DO NOTHING;

INSERT INTO
    cities (name)
SELECT v.name
FROM (
        VALUES ('Stockholm'), ('Göteborg'), ('Malmö'), ('Uppsala')
    ) AS v (name)
WHERE
    NOT EXISTS (
        SELECT 1
        FROM cities c
        WHERE
            c.name = v.name
    );

INSERT INTO
    postalcodes (code, city_id)
SELECT v.code, c.id
FROM (
        VALUES ('111 22', 'Stockholm'), ('413 04', 'Göteborg'), ('211 43', 'Malmö'), ('753 20', 'Uppsala')
    ) AS v (code, city_name)
    JOIN cities c ON c.name = v.city_name
WHERE
    NOT EXISTS (
        SELECT 1
        FROM postalcodes p
        WHERE
            p.code = v.code
            AND p.city_id = c.id
    );

INSERT INTO
    manufacturers (manufacturername)
VALUES ('Volvo'),
    ('Toyota'),
    ('Volkswagen'),
    ('BMW')
ON CONFLICT (manufacturername) DO NOTHING;

INSERT INTO
    customers (
        firstname,
        lastname,
        email,
        phone
    )
SELECT v.firstname, v.lastname, v.email, v.phone
FROM (
        VALUES (
                'Anna', 'Andersson', 'anna.andersson@example.com', '0701234567'
            ), (
                'Erik', 'Johansson', 'erik.johansson@example.com', '0702345678'
            ), (
                'Sara', 'Nilsson', 'sara.nilsson@example.com', '0703456789'
            ), (
                'Johan', 'Berg', 'johan.berg@example.com', '0704567890'
            )
    ) AS v (
        firstname, lastname, email, phone
    )
WHERE
    NOT EXISTS (
        SELECT 1
        FROM customers c
        WHERE
            c.email = v.email
    );

INSERT INTO
    cars (
        model,
        modelyear,
        registrationnumber,
        color,
        doors,
        purchaseprice,
        sellingprice,
        haswintertires,
        hassummertires,
        numberofkeys,
        hasallkeys,
        manufacturer_id
    )
SELECT v.model, v.modelyear, v.registrationnumber, v.color, v.doors, v.purchaseprice, v.sellingprice, v.haswintertires, v.hassummertires, v.numberofkeys, v.hasallkeys, m.id
FROM (
        VALUES (
                'V60', 2021, 'ABC12D', 'Grå', 5, 185000.00, 219900.00, TRUE, TRUE, 2, TRUE, 'Volvo'
            ), (
                'Corolla', 2020, 'DEF34G', 'Vit', 5, 145000.00, 174900.00, TRUE, TRUE, 2, TRUE, 'Toyota'
            ), (
                'Golf', 2019, 'GHI56J', 'Svart', 5, 110000.00, 139900.00, TRUE, FALSE, 1, FALSE, 'Volkswagen'
            ), (
                '320d', 2022, 'JKL78M', 'Blå', 4, 240000.00, 279900.00, FALSE, TRUE, 2, TRUE, 'BMW'
            )
    ) AS v (
        model, modelyear, registrationnumber, color, doors, purchaseprice, sellingprice, haswintertires, hassummertires, numberofkeys, hasallkeys, manufacturername
    )
    JOIN manufacturers m ON m.manufacturername = v.manufacturername
ON CONFLICT (registrationnumber) DO NOTHING;

WITH
    address_seed (
        addressline,
        postalcode,
        city,
        addresstype
    ) AS (
        VALUES (
                'Storgatan 12',
                '111 22',
                'Stockholm',
                'Besöksadress'
            ),
            (
                'Linnégatan 8',
                '413 04',
                'Göteborg',
                'Besöksadress'
            ),
            (
                'Södra Förstadsgatan 21',
                '211 43',
                'Malmö',
                'Besöksadress'
            ),
            (
                'Svartbäcksgatan 15',
                '753 20',
                'Uppsala',
                'Besöksadress'
            ),
            (
                'Testgatan 1',
                '413 04',
                'Göteborg',
                'Besöksadress'
            ),
            (
                'Testgatan 2',
                '211 43',
                'Malmö',
                'Besöksadress'
            ),
            (
                'Testgatan 3',
                '111 22',
                'Stockholm',
                'Besöksadress'
            ),
            (
                'Testgatan 4',
                '753 20',
                'Uppsala',
                'Besöksadress'
            )
    )
INSERT INTO
    addresses (
        addressline,
        postalcode_id,
        addresstype_id
    )
SELECT s.addressline, p.id, at.id
FROM
    address_seed s
    JOIN postalcodes p ON p.code = s.postalcode
    JOIN cities c ON c.id = p.city_id
    AND c.name = s.city
    JOIN addresstypes at ON at.addresstypename = s.addresstype
WHERE
    NOT EXISTS (
        SELECT 1
        FROM addresses a
        WHERE
            a.addressline = s.addressline
            AND a.postalcode_id = p.id
            AND a.addresstype_id = at.id
    );

INSERT INTO
    customeraddresses (address_id, customer_id)
SELECT a.id, c.id
FROM (
        VALUES (
                'anna.andersson@example.com',
                'Storgatan 12'
            ),
            (
                'erik.johansson@example.com',
                'Linnégatan 8'
            ),
            (
                'sara.nilsson@example.com',
                'Södra Förstadsgatan 21'
            ),
            (
                'johan.berg@example.com',
                'Svartbäcksgatan 15'
            )
    ) AS v (email, addressline)
    JOIN customers c ON c.email = v.email
    JOIN addresses a ON a.addressline = v.addressline
WHERE
    NOT EXISTS (
        SELECT 1
        FROM customeraddresses ca
        WHERE
            ca.customer_id = c.id
            AND ca.address_id = a.id
    );

INSERT INTO
    manufactureraddresses (address_id, manufacturer_id)
SELECT a.id, m.id
FROM (
        VALUES ('Volvo', 'Testgatan 1'),
            ('Toyota', 'Testgatan 2'),
            ('Volkswagen', 'Testgatan 3'),
            ('BMW', 'Testgatan 4')
    ) AS v (manufacturername, addressline)
    JOIN manufacturers m ON m.manufacturername = v.manufacturername
    JOIN addresses a ON a.addressline = v.addressline
WHERE
    NOT EXISTS (
        SELECT 1
        FROM manufactureraddresses ma
        WHERE
            ma.manufacturer_id = m.id
            AND ma.address_id = a.id
    );
/* // add back volvo after testing delete */
INSERT INTO
    cars (
        model,
        modelyear,
        registrationnumber,
        color,
        doors,
        purchaseprice,
        sellingprice,
        haswintertires,
        hassummertires,
        numberofkeys,
        hasallkeys,
        manufacturer_id
    )
SELECT 'V60', 2021, 'ABC12D', 'Grå', 5, 185000.00, 219900.00, TRUE, TRUE, 2, TRUE, m.id
FROM manufacturers m
WHERE
    m.manufacturername = 'Volvo'
    AND NOT EXISTS (
        SELECT 1
        FROM cars c
        WHERE
            c.registrationnumber = 'ABC12D'
    );
/* // add back johan after testing delete */
INSERT INTO
    customers (
        firstname,
        lastname,
        email,
        phone
    )
SELECT 'Johan', 'Berg', 'johan.berg@example.com', '0704567890'
WHERE
    NOT EXISTS (
        SELECT 1
        FROM customers
        WHERE
            email = 'johan.berg@example.com'
    );