CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
    "MigrationId" TEXT NOT NULL CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY,
    "ProductVersion" TEXT NOT NULL
);

BEGIN TRANSACTION;

CREATE TABLE "Pedidos" (
    "Id" TEXT NOT NULL CONSTRAINT "PK_Pedidos" PRIMARY KEY,
    "ClienteNome" TEXT NOT NULL,
    "DataCriacao" TEXT NOT NULL,
    "Status" TEXT NOT NULL,
    "ValorTotal" TEXT NOT NULL
);

CREATE TABLE "ItensPedido" (
    "Id" TEXT NOT NULL CONSTRAINT "PK_ItensPedido" PRIMARY KEY,
    "PedidoId" TEXT NOT NULL,
    "ProdutoNome" TEXT NOT NULL,
    "Quantidade" INTEGER NOT NULL,
    "PrecoUnitario" TEXT NOT NULL,
    CONSTRAINT "CK_ItensPedido_PrecoUnitario_Positive" CHECK (PrecoUnitario > 0),
    CONSTRAINT "CK_ItensPedido_Quantidade_Positive" CHECK (Quantidade > 0),
    CONSTRAINT "FK_ItensPedido_Pedidos_PedidoId" FOREIGN KEY ("PedidoId") REFERENCES "Pedidos" ("Id") ON DELETE CASCADE
);

CREATE INDEX "IX_ItensPedido_PedidoId" ON "ItensPedido" ("PedidoId");

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20260528120026_InitialCreate', '8.0.8');

INSERT INTO "Pedidos" ("Id", "ClienteNome", "DataCriacao", "Status", "ValorTotal")
VALUES ('11111111-1111-1111-1111-111111111111', 'Cliente Base', '2026-05-28T12:00:00Z', 'Novo', 60.00);

INSERT INTO "Pedidos" ("Id", "ClienteNome", "DataCriacao", "Status", "ValorTotal")
VALUES ('22222222-2222-2222-2222-222222222222', 'Cliente Base 2', '2026-05-28T12:10:00Z', 'Pago', 59.90);

INSERT INTO "ItensPedido" ("Id", "PedidoId", "ProdutoNome", "Quantidade", "PrecoUnitario")
VALUES ('aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa1', '11111111-1111-1111-1111-111111111111', 'Produto A', 2, 10.00);

INSERT INTO "ItensPedido" ("Id", "PedidoId", "ProdutoNome", "Quantidade", "PrecoUnitario")
VALUES ('aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa2', '11111111-1111-1111-1111-111111111111', 'Produto B', 1, 25.00);

INSERT INTO "ItensPedido" ("Id", "PedidoId", "ProdutoNome", "Quantidade", "PrecoUnitario")
VALUES ('aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa3', '11111111-1111-1111-1111-111111111111', 'Produto C', 3, 5.00);

INSERT INTO "ItensPedido" ("Id", "PedidoId", "ProdutoNome", "Quantidade", "PrecoUnitario")
VALUES ('bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb1', '22222222-2222-2222-2222-222222222222', 'Produto D', 4, 12.50);

INSERT INTO "ItensPedido" ("Id", "PedidoId", "ProdutoNome", "Quantidade", "PrecoUnitario")
VALUES ('bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb2', '22222222-2222-2222-2222-222222222222', 'Produto E', 1, 9.90);

COMMIT;

