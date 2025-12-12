CREATE TABLE test_table (
    id SERIAL PRIMARY KEY,
    name TEXT NOT NULL
);

INSERT INTO test_table(name) VALUES ('hello from db');


CREATE TABLE "Products" (
    "Id" SERIAL PRIMARY KEY,
    "Name" TEXT NOT NULL
);

INSERT INTO "Products"("Name") VALUES ('Product 1'), ('Product 2');