namespace Ewallet.Api.Configurations;

public static class SentryScrubber
{
  private static readonly string[] SensitiveHeaders =
      ["Authorization", "Cookie", "X-Api-Key", "X-Refresh-Token"];

  private static readonly string[] SensitiveKeys =
      ["pin", "newPin", "oldPin", "password", "token", "refreshToken", "otp"];

  public static SentryEvent? Scrub(SentryEvent sentryEvent, SentryHint hint)
  {
    // 1. Hapus header sensitif
    if (sentryEvent.Request?.Headers is { } headers)
    {
      foreach (var header in SensitiveHeaders)
      {
        if (headers.ContainsKey(header))
        {
          headers[header] = "[REDACTED]";
        }
      }
    }

    // 2. Hapus cookies mentah
    if (sentryEvent.Request is not null)
    {
      sentryEvent.Request.Cookies = null;
    }

    // 3. Sensor data tambahan (Extra / Contexts) jika mengandung field sensitif
    foreach (var key in sentryEvent.Extra.Keys.ToList())
    {
      if (SensitiveKeys.Any(s => key.Contains(s, StringComparison.OrdinalIgnoreCase)))
      {
        sentryEvent.SetExtra(key, "[REDACTED]");
      }
    }

    return sentryEvent;
  }
}