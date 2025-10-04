create table brands
(
    id   serial
        constraint brands_pk
            primary key,
    name varchar not null
);

alter table brands
    owner to postgres;

create table categories
(
    id   serial
        constraint categories_pk
            primary key,
    name varchar not null
);

alter table categories
    owner to postgres;

create table product
(
    id               serial
        constraint product_pk
            primary key,
    product_category integer                   not null
        constraint fk_category
            references categories,
    product_brand    integer                   not null
        constraint fk_brand
            references brands,
    name             varchar                   not null,
    price            integer                   not null,
    description      varchar,
    update_date      date,
    create_date      date default CURRENT_DATE not null,
    image_url        varchar
);

alter table product
    owner to postgres;

INSERT INTO "brands" ("id", "name")
VALUES
    (1, 'Samsung'),
    (2, 'Apple'),
    (3, 'LG'),
    (4, 'Asus');

INSERT INTO "categories" ("id", "name")
VALUES
    (1, 'Смартфон'),
    (2, 'Холодильник'),
    (3, 'Ноутбук'),
    (4, 'Телевизор');

INSERT INTO "product" (
    "id", "product_category", "product_brand",
    "create_date", "update_date", "name", "price", "description", "image_url"
)
VALUES
    (1, 1, 2, current_date, NULL,
     'iPhone 15', 600000, 'Флагман Apple', 'https://cdn.evrika.com/storage/products/images/big/iusyemTcqKEuERpQESRSL5Xhl5IEp8ffpdR8R2tA.jpg.webp'),
    (2, 3, 4, current_date, NULL,
     'Asus TUF Gaming F15', 450000, 'Игровой ноутбук Asus', 'https://cdn.evrika.com/storage/products/images/big/YddkyspKdeNvc77XR9OHQrzvaN4YR46DVByQPMTA.jpg.webp'),
    (3, 1, 1, current_date, NULL,
     'Samsung Galaxy S23', 450000, 'Флагман Samsung', 'https://static1.pocketnowimages.com/wordpress/wp-content/uploads/2023/02/pbi-samsung-galaxy-s23-ultra.png');

COMMIT;