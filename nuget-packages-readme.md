# NuGet Package maintenance

Some NuGet packages have been added directly to work around vulnerable dependencies in other packages.

- `System.Security.Cryptography.Xml` was added to `AppServices.Core` to avoid a vulnerable version referenced in
  `Microsoft.Identity.Web`.

- `System.Security.Cryptography.Xml` was added to `EfRepositoryTests` to avoid a vulnerable version referenced in
  `EfCore.TestSupport`.

- `SQLitePCLRaw.lib.e_sqlite3` was added to `EfRepositoryTests` and pinned to version 2.x to avoid a vulnerable version
  referenced in `EfCore.TestSupport` (via `Microsoft.EntityFrameworkCore.Sqlite`).

- `System.Security.Cryptography.Pkcs` was added to `EfRepository` to avoid a vulnerable version referenced in
  `Microsoft.Data.SqlClient`.

- `Npgsql.EntityFrameworkCore.PostgreSQL` was added to `EfRepositoryTests` to avoid a vulnerable version referenced in
  `EfCore.TestSupport`.

- `Microsoft.Testing.Platform` was added to the test projects
  until [version 6.4.0](https://github.com/nunit/nunit3-vs-adapter/releases/tag/V6.4.0) of `NUnit3TestAdapter` is
  released.
