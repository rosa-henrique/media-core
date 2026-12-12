# Migrations do banco de dados

Os contextos e mapeamentos estão em Infrastructure, mas as migrations pertencem
ao projeto `MediaCore.DatabaseMigrator`. Execute os comandos abaixo a partir da
pasta `backend`.

- `ContentDbContext`: notícias, vídeos e categorias no banco `mediacore_content`;
  mapeamentos em `Persistence/Configurations/Content`.
- `ManagementDbContext`: usuários e clientes no banco `mediacore_management`.
  Seus mapeamentos devem usar o namespace
  `MediaCore.Infrastructure.Persistence.Configurations.Management`.

## Pré-requisitos

- SDK .NET compatível com o projeto.
- Ferramenta `dotnet-ef` compatível com a versão de `Microsoft.EntityFrameworkCore.Design`
  definida em `Directory.Packages.props`. Confira com `dotnet ef --version`.
- As connection strings `ConnectionStrings__contentdb` e
  `ConnectionStrings__managementdb`. Para apenas gerar uma migration, podem ser
  strings de desenvolvimento válidas, sem conexão ativa. Para aplicar migrations
  manualmente, use as conexões reais com SQL Server; não salve credenciais no
  repositório.

Exemplo para gerar migrations no macOS/Linux, sem acessar o banco:

```sh
export ConnectionStrings__contentdb='Server=localhost;Database=mediacore_content;Integrated Security=true;TrustServerCertificate=True'
export ConnectionStrings__managementdb='Server=localhost;Database=mediacore_management;Integrated Security=true;TrustServerCertificate=True'
```

## Criar uma migration

```sh
dotnet ef migrations add InitialContent \
  --project src/MediaCore.DatabaseMigrator \
  --startup-project src/MediaCore.DatabaseMigrator \
  --context ContentDbContext \
  --output-dir Migrations/Content
```

Crie também a primeira migration do banco gerencial:

```sh
dotnet ef migrations add InitialManagement \
  --project src/MediaCore.DatabaseMigrator \
  --startup-project src/MediaCore.DatabaseMigrator \
  --context ManagementDbContext \
  --output-dir Migrations/Management
```

Use um nome que descreva cada alteração e o contexto correspondente. Revise os
arquivos gerados e inclua as migrations e os snapshots no controle de versão.
Não use `--no-build` após alterar o modelo: isso pode gerar uma migration a partir
de assemblies desatualizados.

## Aplicar

Ao iniciar o AppHost, o migrador aguarda os bancos de conteúdo, gerenciamento e
analytics, aplica as migrations existentes de cada contexto SQL Server e cria a
tabela `content_access_events` no ClickHouse. As APIs e o worker aguardam sua
conclusão. Fora do AppHost, o migrador também exige a connection string
`ConnectionStrings__mediacore-analytics` para o ClickHouse.
É necessária uma migration inicial para **cada contexto**: sem ela o EF
interrompe o migrador e os serviços dependentes não iniciam.

O `CREATE TABLE IF NOT EXISTS` não altera uma tabela que já exista. Mudanças
futuras de esquema no ClickHouse precisam de uma migração explícita.

Para aplicar manualmente ao banco de conteúdo configurado em
`ConnectionStrings__contentdb`:

```sh
dotnet ef database update \
  --project src/MediaCore.DatabaseMigrator \
  --startup-project src/MediaCore.DatabaseMigrator \
  --context ContentDbContext
```

Para o banco gerencial, use o mesmo comando com `--context ManagementDbContext`
e a conexão `ConnectionStrings__managementdb`.

Confira o banco de destino e revise as alterações antes de aplicá-las,
especialmente em ambientes com dados existentes.
