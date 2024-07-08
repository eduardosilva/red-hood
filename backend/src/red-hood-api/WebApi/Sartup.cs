using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using RedHood.Infrastructure.Configuration;
using RedHood.Infrastructure.Databases;
using RedHood.WebApi.Middlewares;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerUI;
using System.Reflection;

namespace RedHood.WebApi;

/// <summary>
/// Represents the startup class for the application.
/// </summary>
public class Startup
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Startup"/> class.
    /// </summary>
    /// <param name="configuration">The application configuration.</param>
    public Startup(IConfiguration configuration)
    {
        Configuration = configuration;
    }

    /// <summary>
    /// Gets the application configuration.
    /// </summary>
    /// <remarks>
    /// The application configuration contains key-value pairs of settings
    /// used throughout the application. It is typically populated from various
    /// sources such as appsettings.json, environment variables, command-line arguments, etc.
    /// </remarks>
    public IConfiguration Configuration { get; }

    /// <summary>
    /// Configures the application services.
    /// </summary>
    /// <param name="services">The service collection to configure.</param>
    /// <remarks>
    /// This method is used to configure the application services. It is called during the application startup,
    /// and here you can register various services, dependencies, and options with the dependency injection container.
    /// </remarks>
    public void ConfigureServices(IServiceCollection services)
    {
        services.AddControllers();
        services.AddEndpointsApiExplorer();
        services.AddHealthChecks();
        services.AddAuthorization();
        services.AddRouting(options => options.LowercaseUrls = true);

        services.AddCors(options =>
        {
            options.AddPolicy("AllowRedHoodFrontEnd", builder =>
            {
                builder.WithOrigins("http://localhost:3000/")  // Replace with your React app URL
                       .AllowAnyHeader()
                       .AllowAnyMethod();
            });
        });

        ConfigureSettings(services);
        ConfigureDatabaseContext(services);
        ConfigureSecurity(services);
        ConfigureSwagger(services);
    }

    /// <summary>
    /// Configures the application settings.
    /// </summary>
    /// <param name="services">The service collection to configure.</param>
    /// <remarks>
    /// This method is used to configure the application settings.
    /// </remarks>
    private void ConfigureSettings(IServiceCollection services)
    {
        services.Configure<ConnectionStrings>(options =>
        {
            options.DefaultConnection = Environment.GetEnvironmentVariable("CONNECTION_STRING");
        });

        services.Configure<KeycloakSettings>(options =>
        {
            options.Url = Environment.GetEnvironmentVariable("RED_HOOD_KEYCLOAK_URL");
            options.Token = Environment.GetEnvironmentVariable("RED_HOOD_ACCESS_TOKEN");
            options.ClientId = Environment.GetEnvironmentVariable("RED_HOOD_KEYCLOAK_CLIENT_ID");
        });

        services.Configure<TenantSettings>(options =>
        {
            options.Schema = Environment.GetEnvironmentVariable("RED_HOOD_TENANT_SCHEMA");
        });
    }

    /// <summary>
    /// Configures the application security.
    /// </summary>
    /// <param name="services">The service collection to configure.</param>
    /// <remarks>
    /// This method is used to configure the application security.
    /// </remarks>
    private void ConfigureSecurity(IServiceCollection services)
    {
        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            var serviceProvider = services.BuildServiceProvider();
            var keycloakSettings = serviceProvider.GetRequiredService<IOptions<KeycloakSettings>>();

            options.Authority = keycloakSettings.Value.Url;
            options.Audience = "account";
            options.RequireHttpsMetadata = false;
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = keycloakSettings.Value.Url,
                ValidateAudience = true,
                ValidAudience = "account",
                ValidateLifetime = true
            };
        });
    }


    /// <summary>
    /// Configures the application pipeline.
    /// </summary>
    /// <param name="app">The application builder.</param>
    /// <param name="env">The web host environment.</param>
    /// <remarks>
    /// This method is used to configure the application request pipeline. It is called during the application startup,
    /// and here you can specify how the application should handle incoming HTTP requests and responses.
    /// </remarks>
    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        // Use developer exception page if running in development environment.
        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
            app.UseSwagger();
            app.UseSwaggerUI(_ =>
            {
                _.SwaggerEndpoint("/swagger/v1/swagger.json", "Codex API v1");
                _.DocExpansion(DocExpansion.List);
                _.EnableDeepLinking();

                _.OAuthClientId("codex");
                _.OAuthAppName("Swagger");
            });
        }

        // Use routing middleware.
        app.UseRequestLoggingMiddleware();
        app.UseTenantMiddleware();
        app.UseRouting();

        app.UseAuthentication();
        app.UseAuthorization();

        app.UseCors("AllowReactApp");

        app.UseHealthChecks("/healthcheck");

        // Use endpoint middleware to handle incoming requests.
        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllers();
        });
    }

    private void ConfigureDatabaseContext(IServiceCollection services)
    {
        // Register the DataContext with Npgsql as the PostgreSQL provider.
        services.AddDbContext<DataContext>((serviceProvider, options) =>
        {
            var tenantSettings = serviceProvider.GetRequiredService<IOptions<TenantSettings>>();
            var connectionStrings = serviceProvider.GetRequiredService<IOptions<ConnectionStrings>>();
            var schema = tenantSettings.Value.Schema;

            options.UseNpgsql(connectionStrings.Value.DefaultConnection,
                o => o.MigrationsHistoryTable("__EFMigrationsHistory", schema))
                .UseSnakeCaseNamingConvention()
                .EnableSensitiveDataLogging();
        });
    }

   private void ConfigureSwagger(IServiceCollection services)
    {
        services.AddSwaggerGen(_ =>
        {
            var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            _.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));

            _.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                In = ParameterLocation.Header,
                Description = "Enter 'Bearer {token}' here",
                Name = "Authorization",
                Type = SecuritySchemeType.ApiKey,
                Scheme = "Bearer",
                BearerFormat = "JWT",
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                },

            });
            // Include the SecurityRequirement for Bearer authentication
            _.AddSecurityRequirement(new OpenApiSecurityRequirement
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
                    new string[] { } // Add your scopes here if needed
                }
            });
        });
    }

}