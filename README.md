# Pedidos API (.NET 8)

## Objetivo
API REST em ASP.NET Core 8 para gerenciamento de pedidos e itens, com foco em clareza, organizacao e separacao de responsabilidades.

## Arquitetura
Estrutura inspirada em Clean Architecture:

```text
src/
  Pedidos.Api/              # Controllers, middlewares, configuracao HTTP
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
- Pedido ja cancelado retorna erro de negocio (`400 BadRequest`).
- Item so pode ser removido se nao estiver associado a pedido.
- Atualizacao de item associado recalcula o valor total do pedido relacionado.

## Endpoints de pedidos
Base: `/pedidos`

- `POST /pedidos`
- `GET /pedidos/{id}`
- `GET /pedidos?status=Pago&page=1&pageSize=10`
- `PUT /pedidos/{id}/cancelar`

## Endpoints de itens
Base: `/itens`

- `GET /itens`
  - Retorna todos os itens cadastrados.
- `POST /itens`
  - Cria item sem associacao com pedido.
- `GET /itens/{id}`
  - Busca item por id.
- `PUT /itens/{id}`
  - Atualiza dados do item.
  - Se o item estiver associado a um pedido, o valor total do pedido e recalculado.
- `DELETE /itens/{id}`
  - Remove item apenas quando `PedidoId` for nulo.
  - Se existir associacao com pedido, retorna `400 BadRequest`.

Body para `POST /itens` e `PUT /itens/{id}`:

```json
{
  "produtoNome": "Produto A",
  "quantidade": 2,
  "precoUnitario": 10.5
}
```

## Banco de dados e migrations
- Provider: SQLite
- Migrations: `src/Pedidos.Infrastructure/Persistence/Migrations`

## Docker Compose + Visual Studio
Foi adicionada estrutura para suporte ao Docker Compose no Visual Studio:

- `docker-compose.dcproj`
- `docker-compose.yml`
- `docker-compose.override.yml`
- `src/Pedidos.Api/Dockerfile`
- `docker/sql/001_initial.sql`
- `docker/sqlite-init/Dockerfile`

No `compose up`:
1. O servico `sqlite-init` executa `docker/sql/001_initial.sql` e cria o schema SQLite em volume compartilhado.
2. A API sobe em seguida com a connection string apontando para `/data/pedidos.db`.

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
```
