# Atlas Modernization Strategy

## Chosen path

Path A - Hybrid compatibility path.

## Why this path

Atlas still needs a safe route that can preserve optional legacy ASPX / ASP.NET Web Forms reuse if that requirement remains real, while also preparing the platform for a future API and mobile front ends.

At the same time, the current delivery environment exposes two hard technical constraints:

- only `.NET Framework v4.0` reference assemblies are installed locally;
- the `dotnet` SDK is not available in this environment.

Because of that, a forced move today to SDK-style projects, `netstandard2.0`, modern WinForms on modern .NET, or ASP.NET Core foundations would be architectural intent without build safety in this machine.

The safest modernization phase is therefore:

1. preserve the clean modular architecture already in place;
2. isolate host-specific concerns more clearly;
3. document the target framework strategy explicitly;
4. keep the current desktop solution compiling;
5. prepare the next migration step for a machine that has the correct targeting packs and SDK installed.

## Target framework matrix

- `Atlas.Domain` -> current: `.NET Framework 4.0`; target modernization: `.NET Standard 2.0`
- `Atlas.Contracts` -> current: `.NET Framework 4.0`; target modernization: `.NET Standard 2.0`
- `Atlas.Application` -> current: `.NET Framework 4.0`; target modernization: `.NET Standard 2.0`
- `Atlas.Infrastructure.SqlServer` -> current: `.NET Framework 4.0`; next safe target: multi-step migration, first `.NET Framework 4.8`, then evaluate split for modern SQL infrastructure if needed
- `Atlas.Desktop.WinForms` -> current: `.NET Framework 4.0`; next safe target: `.NET Framework 4.8`, later optional migration to modern .NET WinForms if Web Forms compatibility is dropped
- `Atlas.Tests` -> current: `.NET Framework 4.0`; target modernization: align with shared core target after the core migrates
- `Atlas.Api` -> not added yet; planned target when environment is ready: modern .NET / ASP.NET Core
- `Atlas.Mobile` -> not added yet; planned target when environment is ready: modern .NET shared core + future .NET MAUI host

## Safe phase implemented now

- Desktop startup and host configuration were isolated from `Program.cs`.
- `App.config` lookup is no longer hardcoded directly in the entry point.
- The host composition for the `Stores` desktop module is now concentrated in a dedicated bootstrapper.
- The current `Stores` CRUD behavior remains unchanged.

## Next migration phase when toolchain is available

When the machine has:

- `.NET Framework 4.8` targeting pack
- `dotnet` SDK

the next recommended step is:

1. retarget `Atlas.Desktop.WinForms` to `.NET Framework 4.8`;
2. migrate `Atlas.Domain`, `Atlas.Contracts`, and `Atlas.Application` to `.NET Standard 2.0`;
3. revalidate the SQL infrastructure against the new shared-core boundary;
4. add a minimal `Atlas.Api` host on ASP.NET Core;
5. keep `Stores` as the first module and repeat the pattern for future modules.
