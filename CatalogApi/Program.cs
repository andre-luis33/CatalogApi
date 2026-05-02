using System.Text.Json.Serialization;
using CatalogApi.Configuration.Extensions;
using CatalogApi.Configuration.Filters;
using CatalogApi.Configuration.Logging;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCustomFilters();
builder.Services.AddControllers(options =>
{
	options.Filters.Add<IncomingRequestsLoggingFilter>();
	options.Filters.Add<ApiExceptionFilter>();
})
.AddJsonOptions(options =>
{
	options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
});

builder.Services.AddRouting(options =>
{
	options.LowercaseUrls = true;
	options.LowercaseQueryStrings = true;
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerWithAuthentication();

builder.Services.AddDatabase(builder.Configuration);
builder.Services.AddIdentity();
builder.Services.AddRepositories();

builder.Services.AddCustomOptions(builder.Configuration);
builder.Services.AddCustomServices();
builder.Services.AddCaching();

builder.Services.AddRateLimiterConfiguration(builder.Configuration);
builder.Services.AddCorsConfiguration();
builder.Services.AddApiVersioningConfiguration();

builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddAppAuthorizationPolicies();

builder.Logging.AddProvider(new CustomLoggerProvider(new CustomLoggerProviderConfiguration
{
	LogLevel = LogLevel.Information
}));

var app = builder.Build();
var isDevelopment = app.Environment.IsDevelopment();

if (isDevelopment)
{
	app.UseSwagger();
	app.UseSwaggerUI();
	Console.WriteLine("Swagger at http://localhost:5233/swagger/index.html");
}

app.UseGlobalExceptionHandler(isDevelopment);

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.UseRateLimiter();
app.UseCors();

app.Run();
