# Pedidos API (.NET 8)

## Objetivo
API REST em ASP.NET Core 8 para gerenciamento de pedidos.

`ItemPedido` nao e recurso independente: ele existe somente dentro de `Pedido`.

## Arquitetura

```text
src/
  Pedidos.Api/              # Controllers, middlewares e configuracao HTTP
  Pedidos.Application/      # Use cases (MediatR), DTOs, interfaces, mappings, validators
  Pedidos.Domain/           # Entidades, enums e regras de negocio
  Pedidos.Infrastructure/   # EF Core, DbContext, configuracoes e repositorios

tests/
  Pedidos.Tests/            # Testes unitarios (NUnit)
```

## Stack
- .NET 8
- ASP.NET Core Web API (Controllers)
- Entity Framework Core
- SQLite
- AutoMapper
- FluentValidation
- MediatR
- Microsoft.Extensions.Logging
- NUnit

## Regras de negocio principais
- Pedido sem itens nao e permitido.
- Valor total do pedido e calculado automaticamente.
- Item com quantidade <= 0 nao e permitido.
- Item com preco unitario <= 0 nao e permitido.
- Pedido pago nao pode ser cancelado.
- Pedido cancelado nao pode ser pago.
- Pedido ja cancelado retorna `400 BadRequest`.
- ItemPedido sempre pertence a um Pedido (sem itens orfaos).
- Atualizacao e remocao de item recalculam o valor total do pedido.

## Endpoints de pedidos
Base: `/pedidos`

- `POST /pedidos`
  - Cria pedido com itens.
- `GET /pedidos/{id}`
  - Busca pedido por id.
- `GET /pedidos?status=Pago&page=1&pageSize=10`
  - Lista paginada com filtro opcional por status.
- `PUT /pedidos/{id}/cancelar`
  - Cancela pedido (nao permite se pago; retorna 400 se ja cancelado).
- `PUT /pedidos/{id}/pagar`
  - Marca pedido como pago.

## Endpoints de itens
Base: `/itens`

- `GET /itens`
  - Retorna todos os itens (sempre associados a um pedido).
- `GET /itens/{id}`
  - Busca item por id.
- `PUT /itens/{id}`
  - Atualiza item e recalcula o pedido dono.
- `DELETE /itens/{id}`
  - Remove item do pedido e recalcula valor total.
  - Se a operacao violar regra de negocio (por exemplo, deixar pedido sem itens), retorna 400.

Body para `PUT /itens/{id}`:

```json
{
  "produtoNome": "Produto Atualizado",
  "quantidade": 2,
  "precoUnitario": 15.0
}
```

## Banco de dados e migrations
- Provider: SQLite
- Migrations: `src/Pedidos.Infrastructure/Persistence/Migrations`

## Docker Compose + Visual Studio
Arquivos adicionados:

- `docker-compose.dcproj`
- `docker-compose.yml`
- `docker-compose.override.yml`
- `src/Pedidos.Api/Dockerfile`
- `docker/sql/001_initial.sql`
- `docker/sqlite-init/Dockerfile`

No `docker-compose up --build`:
1. O servico `sqlite-init` executa `docker/sql/001_initial.sql` e cria o banco SQLite no volume compartilhado.
2. A API sobe em seguida usando o banco inicializado.

O seed inicial inclui 2 pedidos e 5 itens, todos associados a pedidos (sendo 1 pedido com 3 itens).

## Comandos locais
Na raiz:

```bash
dotnet restore Pedidos.sln
dotnet build
dotnet test
dotnet ef database update --project src/Pedidos.Infrastructure/Pedidos.Infrastructure.csproj --startup-project src/Pedidos.Api/Pedidos.Api.csproj
dotnet run --project src/Pedidos.Api
```

## Comandos docker-compose

```bash
docker-compose up --build
docker-compose ps
docker-compose down
```
