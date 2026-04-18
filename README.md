# Atlas

English | [Português](README.pt-BR.md)

Atlas is a Windows Forms desktop solution for the `Stores` module of the **ATLAS** platform, built with a layered architecture, SQL Server access through ADO.NET, and automatic database creation on first startup.

## Architecture

The solution is organized by platform and by module:

- `Atlas.Domain`
- `Atlas.Contracts`
- `Atlas.Application`
- `Atlas.Infrastructure.SqlServer`
- `Atlas.Desktop.WinForms`
- `Atlas.WebForms`
- `Atlas.Tests`

The name `Atlas` represents the platform. The initial `Stores` module is organized inside each layer through folders and namespaces, keeping the solution ready for future modules such as `Users`, `Products`, `Inventory`, and `Orders`.

## Module structure

- `Atlas.Domain\Stores`: entity and validation constants for the module.
- `Atlas.Contracts\Stores`: DTOs, requests, enums, repository contracts, and service contracts.
- `Atlas.Application\Stores`: validation, mapping, and CRUD orchestration.
- `Atlas.Infrastructure.SqlServer\Stores`: SQL Server repository implementation for the module.
- `Atlas.Desktop.WinForms\Features\Stores`: forms and visual components for the module.
- `Atlas.WebForms\Stores`: ASP.NET Web Forms pages and web presentation components for the module.
- `Atlas.Tests\Stores`: simple tests using an in-memory repository.

## How to open in Visual Studio 2022

1. Open `Atlas.sln` in Visual Studio 2022.
2. Select `Debug|x86` or `Release|x86`.
3. Set `Atlas.Desktop.WinForms` as the startup project.
4. Build the solution.

You can also build it through MSBuild from the .NET Framework:

```powershell
C:\Windows\Microsoft.NET\Framework\v4.0.30319\MSBuild.exe Atlas.sln /t:Build /p:Configuration=Debug /p:Platform=x86
```

## How to run

1. Build the solution.
2. Run `Atlas.Desktop.WinForms`, or start `Atlas.WebForms` from Visual Studio / IIS Express.
3. During startup, the initialization process attempts to create the `AtlasDb` database and the `dbo.Stores` table automatically.

## Web Forms host

`Atlas.WebForms` adds a second presentation host for the same `Stores` module.

- ASP.NET Web Forms on `.NET Framework 4.0`
- Bootstrap 5 through CDN
- `Site.Master` with shared navigation
- `Default.aspx` redirecting to `Stores/List.aspx`
- `Stores/List.aspx` for listing, search/filter, edit, and delete
- `Stores/Edit.aspx` for create and update

The Web Forms host reuses the same:

- `Atlas.Application`
- `Atlas.Contracts`
- `Atlas.Domain`
- `Atlas.Infrastructure.SqlServer`

## How to generate the EXE

1. Build the solution in `Release|x86`.
2. The executable will be generated at:

```text
Atlas.Desktop.WinForms\bin\Release\Atlas.Desktop.WinForms.exe
```

## Connection string

The main configuration is located in `Atlas.Desktop.WinForms\App.config`.

Default example:

```xml
<add
  name="AtlasDb"
  connectionString="Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=AtlasDb;Integrated Security=True;MultipleActiveResultSets=False"
  providerName="System.Data.SqlClient" />
```

## How to switch from LocalDB to another SQL Server instance

Just update the connection string in `App.config`.

Examples:

- SQL Server Express: `Data Source=.\SQLEXPRESS;Initial Catalog=AtlasDb;Integrated Security=True`
- Full local instance: `Data Source=SERVER;Initial Catalog=AtlasDb;Integrated Security=True`
- Remote server: `Data Source=SERVER\INSTANCE;Initial Catalog=AtlasDb;User ID=username;Password=password`

## Automatic database creation

When the application starts:

1. the application layer calls the database initializer;
2. the infrastructure connects to `master`;
3. it creates the `AtlasDb` database if it does not exist;
4. it connects to the created database;
5. it creates the `dbo.Stores` table if it does not exist;
6. it creates the unique index `UX_Stores_CodigoLoja` if it does not exist.

The SQL scripts are available at:

- `Atlas.Infrastructure.SqlServer\Scripts\CreateDatabase.sql`
- `Atlas.Infrastructure.SqlServer\Scripts\CreateSchema.sql`

## Future reuse

The reusable core is kept in the following layers, without any dependency on Windows Forms:

- `Atlas.Domain`
- `Atlas.Contracts`
- `Atlas.Application`

This allows future reuse in:

- ASPX / ASP.NET Web Forms
- APIs
- mobile applications
- other desktop or web front ends

The SQL Server infrastructure is also isolated and can be replaced later with minimal impact on the application and UI.

Atlas now demonstrates this reuse concretely with two hosts:

- `Atlas.Desktop.WinForms`
- `Atlas.WebForms`

## Tests

The `Atlas.Tests` project covers basic validations and a simple in-memory CRUD flow.

Direct execution:

```powershell
Atlas.Tests\bin\Debug\Atlas.Tests.exe
```

## Dependencies

There are no required external packages. The solution uses only .NET Framework libraries and ADO.NET (`System.Data.SqlClient`).

## Framework note

In this delivery environment, the solution was kept on `.NET Framework 4.0` to ensure immediate compilation with the references available on the machine. The layered structure and `Atlas` / `Stores` modular organization already prepare the solution well for a future migration to `4.8` and more modern shared layers.

## Local SQL validation note

The automatic database and table creation logic is implemented and compiled, but real validation against `LocalDB` depends on the machine having `MSSQLLocalDB` installed and accessible. In the delivery environment, the `sqllocaldb` command was not available.

## Modernization strategy

Atlas now includes a documented modernization strategy in [MODERNIZATION.md](MODERNIZATION.md).

Current direction:

- keep `Atlas` as the platform name and `Stores` as a module;
- preserve the layered architecture;
- follow the hybrid compatibility path first;
- keep the desktop solution stable while preparing the shared core for future migration to `.NET Standard 2.0` and future hosts such as API and mobile.
