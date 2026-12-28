var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Liveness: ¿el proceso está vivo? No revisa la base de datos.
app.MapGet("/healthz", () => Results.Ok(new { estado = "ok" }));

app.Run();