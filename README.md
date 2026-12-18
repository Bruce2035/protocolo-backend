# Protocolo — Backend

API .NET 10 (minimal API) do novo sistema Protocolo. Esqueleto sem regra de negócio: estrutura de módulos, autenticação preparada para SSO e endpoints de saúde e usuário atual.

## Pré-requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/download) (ver `global.json`)

## Rodar a API

```bash
dotnet run --project src/Protocolo.Api
```

A API sobe em `http://localhost:5080` (perfil `http` em `launchSettings.json`, ambiente `Development`).

- `GET /health` — anônimo
- `GET /api/acesso/eu` — autenticado; devolve `nome`, `email` e `perfil`
- Swagger UI (somente Development): `http://localhost:5080/swagger`

## Rodar os testes

```bash
dotnet build
dotnet test
```

O build trata avisos como erros (`TreatWarningsAsErrors`).

## Estrutura

```
src/Protocolo.Api/
  Compartilhado/        Result<T>, tratador global de exceções (ProblemDetails), autenticação
  Modulos/
    <Modulo>/
      Dominio/
      Aplicacao/
      Endpoints/
      Modulo<Modulo>.cs  Add<Modulo>/Map<Modulo> (registra serviços e rotas)
tests/Protocolo.Api.Tests/
```

Módulos: `Acesso`, `Cadastros`, `Solicitacoes`, `Arquivos`, `Fluxo`, `PrazosNotificacoes`, `Relatorios`, `Revisao`.
Rotas sob `/api/<modulo>` em minúsculas (ex.: `/api/acesso`, `/api/prazosnotificacoes`, `/api/revisao`).

### Regras de dependência entre módulos

- Um módulo só acessa outro por interface pública (namespace raiz do módulo); nunca por `Dominio`, `Aplicacao` ou `Endpoints` de outro.
- `Revisao` não referencia nenhum outro módulo.
- As duas regras são verificadas por testes de arquitetura (NetArchTest) em `ArquiteturaModulosTests`.

## Configuração

| Chave | Descrição |
| --- | --- |
| `Autenticacao:Authority` | Authority (emissor) do SSO para validar o JWT Bearer |
| `Autenticacao:Audience` | Audience esperada no token |
| `Autenticacao:Simulada:Ativo` | Ativa o usuário simulado. **Só tem efeito em `Development`** |
| `Autenticacao:Simulada:Usuario:{Nome,Email,Perfil}` | Dados do usuário simulado |
| `Cors:OrigemFront` | Única origem liberada no CORS (URL do front) |

`appsettings.json` e `appsettings.Development.json` contêm apenas valores fictícios. Nunca commite segredos, senhas ou connection strings; em outros ambientes use variáveis de ambiente (ex.: `Autenticacao__Authority`).

Em Development o usuário simulado vem ativado (`appsettings.Development.json`). Para testar o JWT real localmente, defina `Autenticacao__Simulada__Ativo=false`.
