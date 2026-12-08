using System.Security.Claims;

namespace Ewallet.Api.Middlewares;

public class SentryUserContextMiddleware(RequestDelegate next)
{
  public async Task InvokeAsync(HttpContext context)
  {
    if (context.User.Identity?.IsAuthenticated == true)
    {
      var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier)
                   ?? context.User.FindFirstValue("sub");

      if (!string.IsNullOrWhiteSpace(userId))
      {
        SentrySdk.ConfigureScope(scope =>
        {
          // Hanya kirim ID internal, kosongkan Email & Username
          scope.User = new SentryUser { Id = userId };
        });
      }
    }

    await next(context);
  }
}