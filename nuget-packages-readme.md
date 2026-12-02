# NuGet Package maintenance

Some NuGet packages have been added directly to work around vulnerable dependencies in other packages.

- `Microsoft.Testing.Platform` was added to the test projects
  until [version 6.4.0](https://github.com/nunit/nunit3-vs-adapter/releases/tag/V6.4.0) of `NUnit3TestAdapter` is
  released.
