using System;
using System.IO;
using System.Threading.Tasks;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.Utils.LogPath.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class LogPathUtilTests : HostedUnitTest
{
    public LogPathUtilTests(Host host) : base(host)
    {
    }

    [Test]
    public async Task OverrideIsReadOnEachCallWithoutCreatingDirectories()
    {
        string? previous = Environment.GetEnvironmentVariable("LOG_PATH");
        string root = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        try
        {
            foreach (string dir in new[] { root, Path.Combine(root, "nested") })
            {
                Environment.SetEnvironmentVariable("LOG_PATH", dir);
                string result = await LogPathUtil.Get("app.log");
                if (result != Path.Combine(dir, "app.log") || Directory.Exists(dir))
                    throw new InvalidOperationException("Unexpected log directory override behavior.");
            }
        }
        finally
        {
            Environment.SetEnvironmentVariable("LOG_PATH", previous);
        }
    }
}
