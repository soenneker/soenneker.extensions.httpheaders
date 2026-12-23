using System;
using Headers = System.Net.Http.Headers.HttpHeaders;

namespace Soenneker.Extensions.HttpHeaders;

/// <summary>
/// Extensions for copying HTTP headers safely
/// </summary>
public static class HttpHeadersExtension
{
    /// <summary>Copies raw header values, skipping values containing CR, LF or NUL.</summary>
    public static void CopyToSafe(this Headers source, Headers destination)
    {
        foreach (var header in source.NonValidated)
        {
            foreach (string value in header.Value)
            {
                // Raw header enumeration can include invalid values skipped by the parsed view.
                if (!value.AsSpan().ContainsAny('\r', '\n', '\0'))
                    destination.TryAddWithoutValidation(header.Key, value);
            }
        }
    }
}
