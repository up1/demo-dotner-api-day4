using Api.Features.Login;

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

var app = builder.Build();

app.MapLogin();

app.Run();
