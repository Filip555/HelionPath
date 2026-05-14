using HelionPath.Services.Mammotion;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

LoadDotEnv(builder.Environment.ContentRootPath);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

// Services: controllers and the Mammotion HTTP client
builder.Services.AddControllers();
builder.Services.Configure<MammotionOptions>(options =>
{
    builder.Configuration.GetSection(MammotionOptions.SectionName).Bind(options);

    options.ApiBase = GetConfigValue("MAMMOTION_API_BASE", options.ApiBase) ?? options.ApiBase;
    options.TokenEndpoint = GetConfigValue("MAMMOTION_TOKEN_ENDPOINT", options.TokenEndpoint) ?? options.TokenEndpoint;
    options.GrantType = GetConfigValue("MAMMOTION_GRANT_TYPE", options.GrantType) ?? options.GrantType;
    options.ClientId = GetConfigValue("MAMMOTION_CLIENT_ID", options.ClientId);
    options.ClientSecret = GetConfigValue("MAMMOTION_CLIENT_SECRET", options.ClientSecret);
    options.RefreshToken = GetConfigValue("MAMMOTION_REFRESH_TOKEN", options.RefreshToken);
});
builder.Services.AddHttpClient<IMammotionClient, MammotionClient>((serviceProvider, client) =>
{
    var options = serviceProvider.GetRequiredService<IOptions<MammotionOptions>>().Value;
    client.BaseAddress = new Uri(options.ApiBase);
});
builder.Services.AddHttpClient<IMammotionTokenClient, MammotionTokenClient>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    var xmlFile = $"{typeof(Program).Assembly.GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath);
    }
});

var app = builder.Build();

// Swagger UI
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "HelionPath API v1");
    c.RoutePrefix = "swagger";
});

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();

static void LoadDotEnv(string contentRootPath)
{
    var envPath = Path.Combine(contentRootPath, ".env");
    if (!File.Exists(envPath))
    {
        return;
    }

    foreach (var rawLine in File.ReadAllLines(envPath))
    {
        var line = rawLine.Trim();
        if (line.Length == 0 || line.StartsWith('#'))
        {
            continue;
        }

        var separatorIndex = line.IndexOf('=');
        if (separatorIndex <= 0)
        {
            continue;
        }

        var key = line[..separatorIndex].Trim();
        var value = line[(separatorIndex + 1)..].Trim().Trim('"');

        if (Environment.GetEnvironmentVariable(key) is null)
        {
            Environment.SetEnvironmentVariable(key, value);
        }
    }
}

static string? GetConfigValue(string environmentVariableName, string? fallback)
{
    var value = Environment.GetEnvironmentVariable(environmentVariableName);
    return string.IsNullOrWhiteSpace(value) ? fallback : value.Trim();
}
