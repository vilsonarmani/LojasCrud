# Atlas

[English](README.md) | Portugues

O **Atlas** e uma solucao desktop em Windows Forms para o modulo `Stores` da plataforma **ATLAS**, construida com arquitetura em camadas, acesso a SQL Server com ADO.NET e criacao automatica da base de dados no primeiro arranque.

## Arquitetura

A solucao esta organizada por plataforma e por modulo:

- `Atlas.Domain`
- `Atlas.Contracts`
- `Atlas.Application`
- `Atlas.Infrastructure.SqlServer`
- `Atlas.Desktop.WinForms`
- `Atlas.WebForms`
- `Atlas.Tests`

O nome `Atlas` representa a plataforma. O modulo inicial `Stores` fica organizado dentro das camadas por pastas e namespaces, deixando o caminho preparado para futuros modulos como `Users`, `Products`, `Inventory` e `Orders`.

## Estrutura por modulo

- `Atlas.Domain\Stores`: entidade e constantes de validacao do modulo.
- `Atlas.Contracts\Stores`: DTOs, requests, enums, contratos de repositorio e contratos de servico.
- `Atlas.Application\Stores`: validacao, mapeamento e orquestracao do CRUD.
- `Atlas.Infrastructure.SqlServer\Stores`: implementacao do repositorio SQL Server do modulo.
- `Atlas.Desktop.WinForms\Features\Stores`: formularios e componentes visuais do modulo.
- `Atlas.WebForms\Stores`: paginas ASP.NET Web Forms e componentes web do modulo.
- `Atlas.Tests\Stores`: testes simples com repositorio em memoria.

## Como abrir no Visual Studio 2022

1. Abra `Atlas.sln` no Visual Studio 2022.
2. Selecione `Debug|x86` ou `Release|x86`.
3. Defina `Atlas.Desktop.WinForms` como projeto de arranque.
4. Compile a solucao.

Tambem e possivel compilar via MSBuild do .NET Framework:

```powershell
C:\Windows\Microsoft.NET\Framework\v4.0.30319\MSBuild.exe Atlas.sln /t:Build /p:Configuration=Debug /p:Platform=x86
```

## Como executar

1. Compile a solucao.
2. Execute `Atlas.Desktop.WinForms` ou inicie `Atlas.WebForms` no Visual Studio / IIS Express.
3. No arranque, o processo de inicializacao tenta criar automaticamente a base `AtlasDb` e a tabela `dbo.Stores`.

## Host Web Forms

`Atlas.WebForms` adiciona um segundo host de apresentacao para o mesmo modulo `Stores`.

- ASP.NET Web Forms em `.NET Framework 4.0`
- Bootstrap 5 via CDN
- `Site.Master` com navegacao compartilhada
- `Default.aspx` redirecionando para `Stores/List.aspx`
- `Stores/List.aspx` para listagem, pesquisa/filtro, editar e eliminar
- `Stores/Edit.aspx` para inclusao e edicao

O host Web Forms reutiliza as mesmas camadas:

- `Atlas.Application`
- `Atlas.Contracts`
- `Atlas.Domain`
- `Atlas.Infrastructure.SqlServer`

## Como gerar o EXE

1. Compile a solucao em `Release|x86`.
2. O executavel sera gerado em:

```text
Atlas.Desktop.WinForms\bin\Release\Atlas.Desktop.WinForms.exe
```

## Connection string

A configuracao principal esta em `Atlas.Desktop.WinForms\App.config`.

Exemplo padrao:

```xml
<add
  name="AtlasDb"
  connectionString="Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=AtlasDb;Integrated Security=True;MultipleActiveResultSets=False"
  providerName="System.Data.SqlClient" />
```

## Como trocar o LocalDB por outra instancia SQL Server

Basta alterar a connection string no `App.config`.

Exemplos:

- SQL Server Express: `Data Source=.\SQLEXPRESS;Initial Catalog=AtlasDb;Integrated Security=True`
- Instancia local completa: `Data Source=SERVIDOR;Initial Catalog=AtlasDb;Integrated Security=True`
- Servidor remoto: `Data Source=SERVIDOR\INSTANCIA;Initial Catalog=AtlasDb;User ID=usuario;Password=senha`

## Criacao automatica da base

No arranque da aplicacao:

1. a camada de aplicacao chama o inicializador da base;
2. a infraestrutura liga-se a base `master`;
3. cria a base `AtlasDb` caso ainda nao exista;
4. liga-se a base criada;
5. cria a tabela `dbo.Stores` caso ainda nao exista;
6. cria o indice unico `UX_Stores_CodigoLoja` caso ainda nao exista.

Os scripts SQL ficam visiveis em:

- `Atlas.Infrastructure.SqlServer\Scripts\CreateDatabase.sql`
- `Atlas.Infrastructure.SqlServer\Scripts\CreateSchema.sql`

## Reutilizacao futura

O nucleo reutilizavel fica nas camadas abaixo, sem dependencia de Windows Forms:

- `Atlas.Domain`
- `Atlas.Contracts`
- `Atlas.Application`

Isso permite reaproveitamento futuro em:

- ASPX / ASP.NET Web Forms
- APIs
- aplicacoes moveis
- outros front ends desktop ou web

A infraestrutura SQL Server tambem fica isolada e pode ser substituida depois com impacto minimo na aplicacao e na UI.

O Atlas agora comprova essa reutilizacao com dois hosts:

- `Atlas.Desktop.WinForms`
- `Atlas.WebForms`

## Testes

O projeto `Atlas.Tests` cobre validacoes basicas e um fluxo CRUD simples em memoria.

Execucao direta:

```powershell
Atlas.Tests\bin\Debug\Atlas.Tests.exe
```

## Dependencias

Nao ha pacotes externos obrigatorios. A solucao usa apenas bibliotecas do .NET Framework e ADO.NET (`System.Data.SqlClient`).

## Observacao sobre framework

Neste ambiente de entrega, a solucao foi mantida em `.NET Framework 4.0` para garantir compilacao imediata com as referencias instaladas na maquina. A estrutura em camadas e a modularizacao por `Atlas` / `Stores` ja deixam bem encaminhada uma futura migracao para `4.8` e para camadas compartilhaveis mais modernas.

## Observacao sobre validacao SQL local

A logica de criacao automatica da base e da tabela esta implementada e compilada, mas a validacao real contra `LocalDB` depende de a maquina ter o `MSSQLLocalDB` instalado e acessivel. No ambiente de entrega, o comando `sqllocaldb` nao estava disponivel.

## Estrategia de modernizacao

Atlas agora inclui uma estrategia de modernizacao documentada em [MODERNIZATION.md](MODERNIZATION.md).

Direcao atual:

- manter `Atlas` como nome da plataforma e `Stores` como modulo;
- preservar a arquitetura em camadas;
- seguir primeiro o caminho hibrido de compatibilidade;
- manter o desktop estavel enquanto prepara o nucleo compartilhavel para uma futura migracao para `.NET Standard 2.0` e para novos hosts como API e mobile.
