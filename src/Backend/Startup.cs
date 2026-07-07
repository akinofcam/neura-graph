// Startup Configuration
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using NeuraGraph.Data;
using NeuraGraph.Services;
using NeuraGraph.Repositories;
using NeuraGraph.Middleware;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace NeuraGraph
{
    public class Startup
    {
        public IConfiguration Configuration { get; }

        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public void ConfigureServices(IServiceCollection services)
        {
            // Database
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseNpgsql(Configuration.GetConnectionString("DefaultConnection"),
                    opt => opt.UseNodaTime())
            );

            // Services
            services.AddScoped<IMemoryService, MemoryService>();
            services.AddScoped<IGraphService, GraphService>();
            services.AddScoped<ISearchService, SearchService>();
            services.AddScoped<IAuthenticationService, AuthenticationService>();
            services.AddScoped<IAIService, AIService>();
            services.AddScoped<IEncryptionService, EncryptionService>();

            // Repositories
            services.AddScoped<IMemoryRepository, MemoryRepository>();
            services.AddScoped<IRelationshipRepository, RelationshipRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<ISearchRepository, SearchRepository>();
            services.AddScoped<ICollaborationRepository, CollaborationRepository>();
            services.AddScoped<IAuditLogRepository, AuditLogRepository>();
            services.AddScoped<ISyncLogRepository, SyncLogRepository>();

            // Authentication
            var jwtSettings = Configuration.GetSection("Jwt");
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(jwtSettings["SecretKey"])),
                        ValidateIssuer = true,
                        ValidIssuer = jwtSettings["Issuer"],
                        ValidateAudience = true,
                        ValidAudience = jwtSettings["Audience"],
                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.Zero
                    };
                });

            // CORS
            services.AddCors(options =>
            {
                options.AddPolicy("AllowFrontend", builder =>
                {
                    builder.WithOrigins(Configuration["Cors:AllowedOrigins"].Split(';'))
                        .AllowAnyMethod()
                        .AllowAnyHeader()
                        .AllowCredentials();
                });
            });

            // API Documentation
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "NeuraGraph API",
                    Version = "v1",
                    Description = "AI-powered memory graph API"
                });

                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Description = "JWT Authorization header using the Bearer scheme",
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer"
                });
            });

            // Controllers
            services.AddControllers();

            // Logging
            services.AddLogging();

            // Health Checks
            services.AddHealthChecks()
                .AddDbContextCheck<ApplicationDbContext>();
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseSwagger();
                app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "NeuraGraph API v1"));
            }

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseCors("AllowFrontend");

            app.UseMiddleware<ErrorHandlingMiddleware>();
            app.UseMiddleware<LoggingMiddleware>();

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
                endpoints.MapHealthChecks("/health");
            });
        }
    }
}
