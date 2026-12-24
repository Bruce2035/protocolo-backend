# Protocolo V2 — backend

O Protocolo é o sistema interno da escola em que professores enviam documentos (provas,
apostilas, comunicados) para revisão de texto, conferência, formatação e, depois,
impressão ou publicação. A V2 reescreve o sistema atual (PHP + MySQL) com API .NET 10
(minimal API), PostgreSQL, arquivos no Azure Blob e login por SSO. Nesta etapa a V2
apenas espelha o que o sistema atual faz.

**Estado atual:** só a estrutura. Há o esqueleto em módulos, o banco inicial e o pipeline,
com dois endpoints: `GET /health` (anônimo) e `GET /api/access/me` (autenticado). Ainda
não existem servidor de banco, SSO nem ambiente de produção, e o acesso ao Azure Blob
ainda não foi implementado.

## Pré-requisitos

- SDK do .NET 10
- Docker com Docker Compose (para o Postgres local)

## Como rodar

```bash
dotnet run --project src/Protocolo.Api
```

A API sobe em `http://localhost:5080`, em `Development`, com Swagger em `/swagger` e o
usuário simulado ligado:

```bash
curl http://localhost:5080/api/access/me
```

Os dois endpoints atuais funcionam sem banco.

Para chamar a API a partir do frontend local, informe a origem dele (o valor versionado é
fictício):

```bash
dotnet user-secrets set "Cors:FrontendOrigin" "http://localhost:5173" --project src/Protocolo.Api
```

### Testes

```bash
dotnet test Protocolo.slnx
```

Sem banco, os testes de restrições do banco aparecem como ignorados e os demais rodam. Para
incluí-los, suba o Postgres local e defina `PROTOCOLO_TEST_DATABASE`; eles criam um banco
temporário, aplicam as migrations e o apagam no fim:

```bash
PROTOCOLO_TEST_DATABASE="Host=localhost;Port=5432;Database=protocolo;Username=protocolo;Password=<SENHA>" dotnet test Protocolo.slnx
```

## Estrutura e regras de dependência

```
src/Protocolo.Api/
  Program.cs
  Shared/                Result<T>, tratador de exceções
    Authentication/      JWT (SSO) e usuário simulado
    Domain/              tipos usados por mais de um módulo
    Persistence/         DbContext, configurações e migrations
  Modules/<Módulo>/
    Domain/
    Application/
    Endpoints/
    <Módulo>Module.cs    Add<Módulo>Module / Map<Módulo>Module
tests/Protocolo.Api.Tests/
```

| Módulo                 | Rota base                      | Responsabilidade                                          |
|------------------------|--------------------------------|-----------------------------------------------------------|
| Access                 | `/api/access`                  | usuários, perfis, usuário atual                           |
| Catalog                | `/api/catalog`                 | unidades, segmentos, séries, disciplinas, tipos de documento |
| Requests               | `/api/requests`                | pedidos                                                   |
| Files                  | `/api/files`                   | versões de arquivo                                        |
| Workflow               | `/api/workflow`                | mudanças de status                                        |
| DeadlinesNotifications | `/api/deadlines-notifications` | prazos, feriados, e-mails                                 |
| Reports                | `/api/reports`                 | relatórios                                                |
| Review                 | `/api/review`                  | revisão                                                   |

Regras, verificadas em `ArchitectureTests`:

- um módulo nunca referencia `Domain`, `Application` ou `Endpoints` de outro módulo;
- `Review` não depende de nenhum outro módulo;
- todo módulo tem as três camadas, cada uma com ao menos um tipo.

Entidades ficam no `Domain` do módulo dono e se referenciam só por id. Relacionamentos são
declarados em `Shared/Persistence/Configurations`.

Falhas esperadas retornam `Result<T>`; exceções não tratadas viram `ProblemDetails` 500
sem detalhes internos. Código, rotas, configuração e banco são em inglês; textos para o
usuário final, dados de cadastro e este README, em português.

## Banco de dados local

```bash
docker compose up -d --wait
```

Sobe um `postgres:17-alpine` com banco e usuário `protocolo`. Senha e porta podem ser
trocadas pelas variáveis `POSTGRES_PASSWORD` (padrão `protocolo_dev`) e `POSTGRES_PORT`
(padrão `5432`). A porta só é publicada em `127.0.0.1`. É só para desenvolvimento. `docker compose down -v` apaga os dados.

## Connection string

A chave é `ConnectionStrings:Protocolo`, definida por user-secrets ou pela variável de
ambiente `ConnectionStrings__Protocolo`. **Nunca** a coloque em `appsettings*.json` nem em
outro arquivo versionado.

```bash
dotnet user-secrets set "ConnectionStrings:Protocolo" "Host=localhost;Port=5432;Database=protocolo;Username=protocolo;Password=<SENHA>" --project src/Protocolo.Api
```

## Migrations

A API **não** aplica migrations ao subir. Restaure o `dotnet-ef` (versão fixada em
`dotnet-tools.json`):

```bash
dotnet tool restore
```

Aplicar:

```bash
dotnet ef database update --project src/Protocolo.Api
```

Criar:

```bash
dotnet ef migrations add <Name> --project src/Protocolo.Api --output-dir Shared/Persistence/Migrations
```

Conferir se há mudança no modelo sem migration:

```bash
dotnet ef migrations has-pending-model-changes --project src/Protocolo.Api
```

O histórico fica na tabela `__ef_migrations_history`. A carga inicial (unidades, segmentos
e perfis) vai dentro da migration; os ids de 1 a 99 de `units` e `segments` são reservados
para ela. Os demais cadastros virão da migração dos dados do sistema atual.

## Configuração

| Chave                            | Descrição                                               | Valor versionado                  |
|----------------------------------|---------------------------------------------------------|-----------------------------------|
| `ConnectionStrings:Protocolo`    | Conexão com o PostgreSQL                                | nenhum (user-secrets ou ambiente) |
| `Authentication:Authority`       | Emissor dos tokens (SSO)                                | `https://sso.protocolo.invalid`   |
| `Authentication:Audience`        | Audiência esperada no token                             | `protocolo-api`                   |
| `Authentication:Mock:Enabled`    | Liga o usuário simulado; só tem efeito em `Development` | `true` só em `Development`        |
| `Authentication:Mock:User:Name`  | Nome do usuário simulado                                | `Development User`                |
| `Authentication:Mock:User:Email` | E-mail do usuário simulado                              | `developer@protocolo.invalid`     |
| `Authentication:Mock:User:Role`  | Perfil do usuário simulado                              | `Administrator`                   |
| `Cors:FrontendOrigin`            | Única origem liberada no CORS                           | `https://app.protocolo.invalid`   |

Em variáveis de ambiente, troque `:` por `__`. O token JWT precisa trazer as claims
`name`, `email` e `role`.

## Pipeline

`.github/workflows/ci.yml` roda em pull requests e em push na `master`:

1. restore e build, com avisos tratados como erro;
2. testes, incluindo os de restrições do banco (no CI eles não são ignorados);
3. `has-pending-model-changes`;
4. `database update` em um Postgres vazio (service container, com senha descartável).

O **deploy em produção está comentado** no mesmo arquivo e não roda. Os pontos `TODO`
(destino na Azure, nomes dos secrets e forma de aplicar a migration) precisam ser
definidos antes de ativá-lo.
