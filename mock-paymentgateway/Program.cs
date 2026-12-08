var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

int attempts = 0;

app.MapGet("/paymentgateway", async Task<IResult> (string? scenario, CancellationToken ct) =>
{
  if (scenario == "down")
  {
    app.Logger.LogWarning("PaymentGateway service mati");
    return Results.Problem(
      title: "Service Unavailable",
      detail: "Payment gateway sedang dalam pemeliharaan atau tidak dapat dijangkau.",
      statusCode: 503
    );
  }

  if (scenario == "transient")
  {
    var currentAttempt = Interlocked.Increment(ref attempts);

    app.Logger.LogInformation("PaymentGateway Attempt {Attempt}", currentAttempt);

    if (currentAttempt <= 2)
    {
      return Results.StatusCode(503);
    }
  }

  if (scenario == "slow")
  {
    await Task.Delay(TimeSpan.FromSeconds(10), ct);
  }

  // Payload response yang relevan untuk Payment Gateway
  return Results.Ok(new
  {
    transactionId = $"TRX-{Guid.NewGuid().ToString("N")[..10].ToUpper()}",
    orderId = "ORD-20261202-001",
    status = "SETTLEMENT",
    paymentMethod = "VIRTUAL_ACCOUNT",
    provider = "BCA",
    virtualAccountNumber = "8801081234567890",
    amount = 150_000,
    currency = "IDR",
    paidAt = DateTime.UtcNow,
    redirectUrl = "https://checkout.paymentgateway.local/receipt/ORD-20261202-001"
  });
});

app.Run();