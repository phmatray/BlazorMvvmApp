#:package Isotope.DotNet
// CI runs `dotnet run build.cs -- test`; run the same command locally.
using Isotope;

return await new RepoBuild(args).Run();

partial class RepoBuild(string[] args) : IsotopeBuild(args)
{
    string Configuration => Option("Release");   // --configuration

    [Target]
    Cmd Restore() => DotNet.Restore();

    [Target, After(nameof(Restore))]
    Cmd Compile() => DotNet.Build(configuration: Configuration, noRestore: true);

    [Target, After(nameof(Compile))]
    Cmd Test() => DotNet.Test(configuration: Configuration, noBuild: true);
}
