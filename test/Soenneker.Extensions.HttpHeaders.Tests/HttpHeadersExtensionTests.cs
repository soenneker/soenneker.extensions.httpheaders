using Soenneker.Tests.Unit;

namespace Soenneker.Extensions.HttpHeaders.Tests;

public sealed class HttpHeadersExtensionTests : UnitTest
{
    [Test]
    public async System.Threading.Tasks.Task Copies_only_safe_values()
    {
        using var source = new System.Net.Http.HttpRequestMessage();
        using var target = new System.Net.Http.HttpRequestMessage();
        source.Headers.TryAddWithoutValidation("X-Test", new[] { "ok", "bad\rvalue", "bad\nvalue", "bad\0value", "last" });
        source.Headers.CopyToSafe(target.Headers);
        await Assert.That(string.Join("|", target.Headers.GetValues("X-Test"))).IsEqualTo("ok|last");
    }
}
