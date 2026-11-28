using System.Diagnostics;

namespace Battlefield6Cheat.Loader;

internal static class Attach
{
    private const string Process = "battlefield";

    internal static bool Probe() => Process.GetProcessesByName(Process).Length > 0;
    internal static void Hold() { /* overlay host loop lives here */ }
}
