using System.Text;
using System.Threading.RateLimiting;
using Asp.Versioning;
using CatalogApi.Common.Options;
using CatalogApi.Configuration.Filters;
using CatalogApi.Context;
using CatalogApi.Entities;
using CatalogApi.Repositories;
using CatalogApi.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

namespace CatalogApi.Configuration.Extensions;

public static class ServiceCollectionExtensions
{

	public static void AddDatabase(this IServiceCollection services, IConfiguration configuration)
	{
		var connectionString = configuration.GetConnectionString("DefaultConnection");
		services.AddDbContext<AppDbContext>(options => options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));
	}

	public static void AddRepositories(this IServiceCollection services)
	{
		services.AddScoped<ICategoryRepository, CategoryRepository>();
		services.AddScoped<IProductRepository, ProductRepository>();
		services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
		services.AddScoped<IUnitOfWork, UnitOfWork>();
	}

	public static void AddCustomFilters(this IServiceCollection services)
	{
		services.AddScoped<IncomingRequestsLoggingFilter>();
	}

	public static void AddCustomServices(this IServiceCollection services)
	{
		services.AddScoped<ITokenService, TokenService>();
		services.AddScoped<IAuthService, AuthService>();
		services.AddScoped<ICategoryService, CategoryService>();
	}

	public static void AddCaching(this IServiceCollection services)
	{
		services.AddMemoryCache();
		services.AddScoped<ICacheService, CacheService>();
	}

	public static void AddCustomOptions(this IServiceCollection services, IConfiguration configuration)
	{
		services.Configure<RateLimiterOptions>(configuration.GetSection(nameof(RateLimiterOptions)));
		services.Configure<JwtOptions>(configuration.GetSection(nameof(JwtOptions)));
	}

	public static void AddIdentity(this IServiceCollection services)
	{
		services.AddIdentity<ApplicationUser, IdentityRole>()
			.AddEntityFrameworkStores<AppDbContext>()
			.AddDefaultTokenProviders();
	}

	public static void AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
	{
		var jwtOptions = new JwtOptions();
		configuration.GetSection(nameof(JwtOptions)).Bind(jwtOptions);

		string jwtSecretKey = !string.IsNullOrEmpty(jwtOptions.SecretKey) ? jwtOptions.SecretKey : throw new ArgumentException("Error starting the app because required JwtOptions:SecretKey was not provided");
		string jwtValidAudience = !string.IsNullOrEmpty(jwtOptions.ValidAudience) ? jwtOptions.ValidAudience : throw new ArgumentException("Error starting the app because required JwtOptions:ValidAudience was not provided");
		string jwtValidIssuer = !string.IsNullOrEmpty(jwtOptions.ValidIssuer) ? jwtOptions.ValidIssuer : throw new ArgumentException("Error starting the app because required JwtOptions:ValidIssuer was not provided");

		services.AddAuthentication(options =>
		{
			options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
			options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
		}).AddJwtBearer(options =>
		{
			options.SaveToken = true;
			options.RequireHttpsMetadata = false;
			options.TokenValidationParameters = new TokenValidationParameters()
			{
				ValidateIssuer = true,
				ValidateAudience = true,
				ValidateLifetime = true,
				ValidateIssuerSigningKey = true,
				ClockSkew = TimeSpan.Zero,
				ValidAudience = jwtValidAudience,
				ValidIssuer = jwtValidIssuer,
				IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecretKey))
			};
		});
	}

	public static void AddAppAuthorizationPolicies(this IServiceCollection services)
	{
		services.AddAuthorization(options =>
		{
			options.AddPolicy("admin", policy => policy.RequireRole("admin"));
		});
	}

	public static void AddRateLimiterConfiguration(this IServiceCollection services, IConfiguration configuration)
	{
		var myOptions = new RateLimiterOptions();
		configuration.GetSection(nameof(RateLimiterOptions)).Bind(myOptions);

		services.AddRateLimiter(options =>
		{
			options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
			options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
			{
				var partitionKey =
					httpContext.User.Identity?.IsAuthenticated == true
						? $"user:{httpContext.User.Identity.Name}"
						: httpContext.Connection.RemoteIpAddress?.ToString() is string ip
							? $"ip:{ip}"
							: httpContext.Request.Host.Host is string host
								? $"host:{host}"
								: "anonymous";

				return RateLimitPartition.GetFixedWindowLimiter(
					partitionKey: partitionKey,
					factory: partition => new FixedWindowRateLimiterOptions
					{
						AutoReplenishment = true,
						PermitLimit = myOptions.PermitLimit,
						Window = TimeSpan.FromSeconds(myOptions.Window),
					});
			});
		});
	}

	public static void AddCorsConfiguration(this IServiceCollection services)
	{
		services.AddCors(options =>
		{
			options.AddDefaultPolicy(policy =>
			{
				policy.AllowAnyOrigin()
					.AllowAnyMethod()
					.AllowAnyHeader();
			});
		});
	}

	public static void AddApiVersioningConfiguration(this IServiceCollection services)
	{
		services.AddApiVersioning(options =>
		{
			options.DefaultApiVersion = new ApiVersion(1, 0);
			options.AssumeDefaultVersionWhenUnspecified = true;
			options.ReportApiVersions = true;
			options.ApiVersionReader = ApiVersionReader.Combine(new UrlSegmentApiVersionReader());
		});
	}

	public static void AddSwaggerWithAuthentication(this IServiceCollection services)
	{
		services.AddSwaggerGen(c =>
		{
			c.SwaggerDoc("v1", new OpenApiInfo { Title = "CatalogApi", Version = "v1" });
			c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
			{
				Name = "Authorization",
				Type = SecuritySchemeType.ApiKey,
				Scheme = "Bearer",
				BearerFormat = "JWT",
				In = ParameterLocation.Header,
				Description = "Bearer JWT",
			});
			c.AddSecurityRequirement(new OpenApiSecurityRequirement
			{
				{
					new OpenApiSecurityScheme
					{
						Reference = new OpenApiReference
						{
							Type = ReferenceType.SecurityScheme,
							Id = "Bearer"
						}
					},
					[]
				}
			});
		});
	}
}
