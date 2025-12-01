# SistemaPedidos (entrega do curso)

## Requisitos
- .NET 8 SDK
- MySQL rodando localmente (connection string já configurada em appsettings.json)

## Como rodar (passo a passo)

1. Abra um terminal na pasta do projeto.

2. Restaure pacotes:
dotnet restore

3. (Recomendado) Instale a ferramenta EF Core se ainda não tiver:
dotnet tool install --global dotnet-ef

4. Criar migração (gera as migrations localmente):
dotnet ef migrations add Initial --project . --startup-project .

5. Aplicar migração para criar o banco/tabelas:
dotnet ef database update --project . --startup-project .

> Obs: O projeto já chama `db.Database.EnsureCreated()` no startup, então se preferir pode pular migrações — mas para avaliação é bom incluir migrações.

6. Rodar a API:
dotnet run

Swagger: `http://localhost:5100/swagger` (ou a URL mostrada no terminal).

## Endpoints principais

- POST `/api/auth/login` — body: `{ "username":"admin", "password":"123" }` → retorna token
- GET `/api/produto` — listar produtos (Bearer token required)
- POST `/api/produto` — criar produto
- POST `/api/ordem` — criar pedido (validação de estoque + redução)

## Exemplo de criação de produto (curl)

TOKEN=eyJ... # obter via /api/auth/login
curl -X POST http://localhost:5000/api/produto \
-H "Authorization: Bearer $TOKEN" \
-H "Content-Type: application/json" \
-d '{"name":"Caneta","description":"Caneta azul","price":2.5,"stock":100}'