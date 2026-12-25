using Api.Features.Login;
using Api.Features.SearchParcel;
using Api.Metrics;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("ConnectionStrings:Default is not configured.");

builder.Services.AddNpgsqlDataSource(connectionString);
builder.Services.AddOptions<JwtOptions>()
    .BindConfiguration(JwtOptions.Section)
    .ValidateDataAnnotations()
    .ValidateOnStart();
builder.Services.AddSingleton<UserRepository>();
builder.Services.AddSingleton<TokenService>();
builder.Services.AddJwtAuthentication();
builder.Services.AddSingleton<ParcelRepository>();

var app = builder.Build();

app.UseApiMetrics();
app.UseAuthentication();
app.UseAuthorization();

app.MapLogin();
app.MapSearchParcel();
app.MapApiMetrics();

app.Run();
