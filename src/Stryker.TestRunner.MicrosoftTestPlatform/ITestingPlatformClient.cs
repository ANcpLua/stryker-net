using Stryker.TestRunner.MicrosoftTestPlatform.Models;

namespace Stryker.TestRunner.MicrosoftTestPlatform;

/// <summary>
/// Abstracts the TestingPlatformClient for testability of AssemblyTestServer.
/// </summary>
public interface ITestingPlatformClient : IDisposable
{
    /// <summary>
    /// True when the initialized peer is a test host controller: it only pushes attachments over its connection
    /// and never answers a discovery or run request, because the tests are in a child process it starts.
    /// </summary>
    bool IsTestHostController { get; }

    Task InitializeAsync(CancellationToken cancellationToken = default);
    Task ExitAsync(bool gracefully = true);
    Task<int> WaitServerProcessExitAsync();
    Task DiscoverTestsAsync(Func<TestNodeUpdate[], Task> action, CancellationToken cancellationToken = default);
    Task RunTestsAsync(Func<TestNodeUpdate[], Task> action, TestNode[]? testNodes = null, CancellationToken cancellationToken = default);
}
