using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog for detailed logging
builder.Host.UseSerilog((context, configuration) =>
    configuration
        .MinimumLevel.Information()
        .WriteTo.Console(outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz}] [{Level:u3}] {Message:lj}{NewLine}{Exception}")
);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:3000", "http://frontend:3000")
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Fullstack Demo API", Version = "v1", Description = "API with weather integration" });
});
builder.Services.AddHttpClient();

var app = builder.Build();

app.UseSerilogRequestLogging();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Fullstack Demo API v1");
        c.RoutePrefix = "swagger";
    });
}

app.UseHttpsRedirection();
app.UseCors("AllowFrontend");
app.MapControllers();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/api/weather", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        {
            Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            TemperatureC = Random.Shared.Next(-20, 55),
            Summary = summaries[Random.Shared.Next(summaries.Length)]
        })
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

app.MapGet("/api/weather/current", async (double latitude, double longitude, IHttpClientFactory httpClientFactory, ILogger<Program> logger) =>
{
    logger.LogInformation("Weather endpoint called with lat={Latitude}, lon={Longitude}", latitude, longitude);
    
    var apiKey = builder.Configuration["OpenWeatherMap:ApiKey"];
    if (string.IsNullOrEmpty(apiKey))
    {
        logger.LogError("OpenWeatherMap API key not configured");
        return Results.BadRequest(new { error = "OpenWeatherMap API key not configured" });
    }

    try
    {
        var client = httpClientFactory.CreateClient();
        var url = $"https://api.openweathermap.org/data/2.5/weather?lat={latitude}&lon={longitude}&appid={apiKey}&units=metric";
        logger.LogInformation("Calling OpenWeatherMap API: {Url}", url.Replace(apiKey, "***"));
        
        var response = await client.GetAsync(url);

        if (!response.IsSuccessStatusCode)
        {
            logger.LogError("OpenWeatherMap API returned {StatusCode}: {Content}", response.StatusCode, await response.Content.ReadAsStringAsync());
            return Results.StatusCode((int)response.StatusCode);
        }

        var content = await response.Content.ReadAsStringAsync();
        logger.LogInformation("OpenWeatherMap API returned successful response");
        return Results.Ok(System.Text.Json.JsonDocument.Parse(content).RootElement);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Exception calling weather endpoint");
        return Results.StatusCode(500);
    }
})
.WithName("GetCurrentWeather")
.Produces(200)
.Produces(400)
.Produces(500);

app.MapGet("/api/health", () => new { status = "healthy", timestamp = DateTime.UtcNow })
    .WithName("GetHealth")
    .Produces(200);

app.Run();

public class WeatherForecast
{
    public DateOnly Date { get; set; }
    public int TemperatureC { get; set; }
    public string? Summary { get; set; }
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
