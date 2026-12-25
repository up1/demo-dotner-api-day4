-- Table and column names follow requirements/api_1_login.md
CREATE TABLE admintrationlevel (
    id   int PRIMARY KEY,
    name varchar(50) NOT NULL
);

INSERT INTO admintrationlevel (id, name) VALUES
    (0, 'all'),
    (1, 'province'),
    (2, 'district');

-- "user" is a reserved word in PostgreSQL, so it must always be quoted
CREATE TABLE "user" (
    id                     int GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    username               varchar(100) NOT NULL UNIQUE,
    password               varchar(64)  NOT NULL, -- SHA256, lowercase hex
    firstname              varchar(100) NOT NULL,
    last_name              varchar(100) NOT NULL,
    province               int,
    district               int,
    admintrationlevel      int NOT NULL REFERENCES admintrationlevel (id),
    area_of_responsibility int,
    -- Province and district users must have an area
    CHECK (admintrationlevel = 0 OR area_of_responsibility IS NOT NULL)
);

-- Demo users
INSERT INTO "user"
    (username, password, firstname, last_name, province, district, admintrationlevel, area_of_responsibility)
VALUES
    ('admin',    encode(sha256('admin123'),    'hex'), 'Admin',    'Demo', 10, 1001, 0, NULL),
    ('province', encode(sha256('province123'), 'hex'), 'Province', 'Demo', 10, 1001, 1, 10),
    ('district', encode(sha256('district123'), 'hex'), 'District', 'Demo', 10, 1001, 2, 1001);
