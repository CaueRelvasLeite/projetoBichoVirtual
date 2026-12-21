# 🐾 Bicho Virtual — projeto final do curso de C#

Jogo de cuidar de um bichinho virtual, construído como uma solução .NET 8 profissional. Detalhes completos dos requisitos, da arquitetura e das decisões de design no [Módulo 16](../modulos/16-projeto-final-bicho-virtual.md).

## Projetos

| Projeto | Responsabilidade |
|---|---|
| `BichoVirtual.Dominio` | Regras do jogo (entidade `Bichinho`, enums, records, serviço). Sem dependências externas. |
| `BichoVirtual.Infraestrutura` | Persistência: JSON, memória e EF Core + SQLite. |
| `BichoVirtual.Console` | Jogo no terminal (salva em `dados/bichinhos.json`). |
| `BichoVirtual.Api` | API REST com Minimal APIs, Swagger e SQLite. |
| `BichoVirtual.Testes` | 30 testes: domínio, serviço com relógio falso, repositório JSON e API ponta a ponta. |

## Comandos

```bash
dotnet test
```

```bash
dotnet run --project src/BichoVirtual.Console
```

```bash
dotnet run --project src/BichoVirtual.Api
```

```bash
docker build -t bicho-virtual-api . && docker run -p 8080:8080 -e ASPNETCORE_ENVIRONMENT=Development bicho-virtual-api
```

## Endpoints

| Método | Rota | Descrição |
|---|---|---|
| `GET` | `/bichinhos` | Lista todos (com o tempo atualizado) |
| `GET` | `/bichinhos/{id}` | Obtém um |
| `POST` | `/bichinhos` | Adota (`{ "nome": "Rex", "especie": "Cachorro" }`) |
| `POST` | `/bichinhos/{id}/acoes/{acao}` | `Alimentar`, `Petiscar`, `Brincar`, `DarBanho`, `Dormir`, `Acordar`, `Medicar` — 200 ou 422 |
| `DELETE` | `/bichinhos/{id}` | Remove |
