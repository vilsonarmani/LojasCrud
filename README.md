# LojasCrud

Solução desktop em C# com Windows Forms, arquitetura em camadas e persistência em Microsoft SQL Server.

## Arquitetura

- `Lojas.Domain`: entidades e restrições centrais do domínio.
- `Lojas.Contracts`: contratos, DTOs, requests, enums e exceções de validação.
- `Lojas.Application`: casos de uso, validações reutilizáveis e orquestração do CRUD.
- `Lojas.Infrastructure.SqlServer`: ADO.NET, criação automática da base/esquema e repositório SQL Server.
- `Lojas.WinForms`: interface gráfica e composição da aplicação.

## Estrutura

```text
LojasCrud.sln
Lojas.Domain
Lojas.Contracts
Lojas.Application
Lojas.Infrastructure.SqlServer
Lojas.WinForms
Lojas.Tests
```

## Como abrir no Visual Studio 2022

1. Abra o ficheiro `LojasCrud.sln`.
2. Selecione a configuração `Debug` ou `Release`.
3. Selecione a plataforma `x86`.
4. Defina `Lojas.WinForms` como projeto de arranque, se necessário.

## Como compilar

1. Abra a solução no Visual Studio 2022.
2. Execute `Build > Rebuild Solution`.

Também é possível compilar com MSBuild:

```powershell
C:\Windows\Microsoft.NET\Framework\v4.0.30319\MSBuild.exe LojasCrud.sln /t:Build /p:Configuration=Release /p:Platform=x86
```

## Como executar os testes

1. Compile a solução.
2. Execute `Lojas.Tests\bin\Debug\Lojas.Tests.exe` ou `Lojas.Tests\bin\Release\Lojas.Tests.exe`.
3. O processo devolve código `0` quando todos os testes passam.

## Como executar

1. Ajuste a connection string em `Lojas.WinForms\App.config`, se necessário.
2. Execute `F5` ou `Ctrl+F5` no Visual Studio.
3. No arranque, a aplicação tenta criar a base e a tabela automaticamente.

## Como gerar o EXE

1. Compile em `Release|x86`.
2. O executável será gerado em `Lojas.WinForms\bin\Release\Lojas.WinForms.exe`.

## Connection string

A connection string fica centralizada em `Lojas.WinForms\App.config`.

Exemplo padrão:

```xml
<add
  name="LojasCrudDb"
  connectionString="Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=LojasCrudDb;Integrated Security=True;MultipleActiveResultSets=False"
  providerName="System.Data.SqlClient" />
```

## Como trocar LocalDB por outra instância SQL Server

Altere apenas o valor de `Data Source` na connection string.

Exemplos:

- SQL Server Express: `Data Source=.\SQLEXPRESS;Initial Catalog=LojasCrudDb;Integrated Security=True`
- Instância local padrão: `Data Source=.;Initial Catalog=LojasCrudDb;Integrated Security=True`
- Servidor remoto: `Data Source=SERVIDOR\INSTANCIA;Initial Catalog=LojasCrudDb;User ID=usuario;Password=senha`

## Criação automática da base

No arranque da aplicação:

1. a camada de aplicação chama o inicializador de base;
2. a infraestrutura liga-se a `master`;
3. cria a base `LojasCrudDb` se não existir;
4. liga-se à base criada;
5. cria a tabela `dbo.Lojas` se não existir;
6. cria o índice único `UX_Lojas_CodigoLoja` se não existir.

Os scripts SQL estão em:

- `Lojas.Infrastructure.SqlServer\Scripts\CreateDatabase.sql`
- `Lojas.Infrastructure.SqlServer\Scripts\CreateSchema.sql`

## Reutilização futura

O núcleo reutilizável está isolado fora do Windows Forms:

- uma futura aplicação ASPX ou ASP.NET Web Forms pode reutilizar `Domain`, `Contracts` e `Application`;
- uma API pode reutilizar `Domain`, `Contracts` e `Application`;
- uma app mobile pode reutilizar `Contracts` e `Application`, adaptando a infraestrutura conforme necessário;
- a camada `Infrastructure.SqlServer` pode ser substituída por outra implementação sem alterar a UI.

## Dependências

Não há pacotes externos obrigatórios nesta versão. A solução usa:

- .NET Framework 4.0
- Windows Forms
- ADO.NET com `System.Data.SqlClient`

## Observação

O `App.config` está preparado com `LocalDB` por padrão para o cenário pedido. Se a máquina não tiver o recurso `LocalDB` instalado, basta trocar o `Data Source` para uma instância SQL Server disponível.

O runtime 4.8 está presente em muitas máquinas com Visual Studio 2022, mas esta validação local foi mantida em `.NET Framework 4.0` porque o targeting pack 4.8 não está instalado neste ambiente específico. A solução está organizada para um retarget simples quando esse pacote estiver disponível.
