using StrukPaymentGateway.API.Data;
using StrukPaymentGateway.API.Middleware;
using StrukPaymentGateway.Application.MockProviders;
using StrukPaymentGateway.Application.Services;
using Microsoft.EntityFrameworkCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("logs/payment-gateway-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddRazorPages();
builder.Services.AddEndpointsApiExplorer();

// Configure Swagger with enhanced documentation
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new() 
    { 
        Title = "StrukPaymentGateway API", 
        Version = "v1",
        Description = "A simplified payment processing platform with mock payment provider"
    });
    
    // Include XML comments for better documentation
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Add DbContext with SQLite
builder.Services.AddDbContext<PaymentDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register DbContext as DbContext (for services that depend on DbContext)
builder.Services.AddScoped<DbContext>(provider => 
    provider.GetRequiredService<PaymentDbContext>());

// Register MockPaymentProvider with configuration
builder.Services.AddSingleton(provider =>
{
    var config = provider.GetRequiredService<IConfiguration>();
    return new MockPaymentProvider(
        simulateDelay: config.GetValue<bool>("MockProvider:SimulateDelay", true),
        minDelayMs: config.GetValue<int>("MockProvider:MinDelayMs", 500),
        maxDelayMs: config.GetValue<int>("MockProvider:MaxDelayMs", 1500),
        failureRate: config.GetValue<double>("MockProvider:FailureRate", 0.1)
    );
});

// Register HttpClient for WebhookService
builder.Services.AddHttpClient<IWebhookService, WebhookService>();

// Register Application Services
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<IWebhookService, WebhookService>();

// Configure Kestrel to use ports 7222 (API) and 7223 (Admin)
// Use 0.0.0.0 to allow external connections (needed for Kubernetes)
builder.WebHost.UseUrls("http://0.0.0.0:7222", "http://0.0.0.0:7223");

var app = builder.Build();

// Apply migrations automatically
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<PaymentDbContext>();
    dbContext.Database.Migrate();
    Log.Information("Database migrations applied successfully");
}

// Configure middleware pipeline
app.UseMiddleware<GlobalErrorHandlingMiddleware>();

// Enable Swagger in all environments for MVP
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "StrukPaymentGateway API v1");
    options.RoutePrefix = "swagger";
    options.DocumentTitle = "StrukPaymentGateway API Documentation";
});

app.UseCors("AllowAll");

// Enable static files (for config.js)
app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();
app.MapControllers();
app.MapRazorPages();

// Root endpoint
app.MapGet("/", () => new
{
    name = "StrukPaymentGateway API",
    version = "1.0.0",
    status = "running",
    endpoints = new
    {
        swagger = "/swagger",
        payments = "/api/payments"
    }
});

// Health check endpoint
app.MapGet("/health", () => new
{
    status = "healthy",
    timestamp = DateTime.UtcNow
});

Log.Information("StrukPaymentGateway API starting on port 7222");
app.Run();
Log.Information("StrukPaymentGateway API stopped");
