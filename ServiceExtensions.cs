using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using ProfixApi.Data;
using ProfixApi.Middlewares;
using ProfixApi.Models;
using ProfixApi.Services.CustomerService;
using ProfixApi.Services.FileService;
using ProfixApi.Services.RatingService;
using ProfixApi.Services.ServiceRequestService;
using ProfixApi.Services.TechnicianMatchingService;
using ProfixApi.Services.TechnicianService;
using ProfixApi.Services.TechnicianTypeService;
using System.Text;

namespace ProfixApi;

public static class ServiceExtensions
{
    public static void ConfigureServices(this IServiceCollection Services, IConfiguration configuration)
    {
        Services.AddControllers();
        Services.AddOpenApi();
        Services.AddAuthorization();
        Services.AddEndpointsApiExplorer();
        Services.AddSwaggerGen();

        Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("defaultConnection"),
                b => b.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName)));


        Services.AddIdentity<AppUser, IdentityRole>((options =>
        {

        })).AddDefaultTokenProviders().AddEntityFrameworkStores<AppDbContext>();


        Services.AddCors(options =>
        {
            options.AddPolicy("MyPolicy", policyBuilder =>
            {
                policyBuilder.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
                // Uncomment if you need to specify an origin
                // policyBuilder.WithOrigins("https://team-protifolio-vsdj.vercel.app").AllowAnyHeader().AllowAnyMethod();
            });
        });

        Services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.SaveToken = true;
            options.RequireHttpsMetadata = false;
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = false,
                ValidIssuer = configuration["JWT:ValidIssuer"],
                ValidateAudience = false,
                ValidateLifetime = false,
                ValidateIssuerSigningKey = false,
                ValidAudience = configuration["JWT:ValidAudience"],
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JWT:Secret"]))
            };
        });
        Services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Profix API",
                Version = "v1"
            });


            c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Enter: Bearer YOUR_TOKEN"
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
            Array.Empty<string>()
        }
    });
        });
        Services.AddHttpContextAccessor();
        Services.AddScoped<IAuthService, AuthService>();
        Services.AddScoped<ICustomerService, CustomerService>();
        Services.AddScoped<IFileService, FileService>();
        Services.AddScoped<IRatingService, RatingService>();
        Services.AddScoped<ITechnicianService, TechnicianService>();
        Services.AddScoped<ITechnicianTypeService, TechnicianTypeService>();
        Services.AddScoped<ITechnicianMatchingService, TechnicianMatchingService>();
        Services.AddScoped<IServiceRequestService, ServiceRequestService>();
        //Services.AddScoped<IChatBotService, ChatBotService>();
        //Services.AddSingleton<IBackgroundTaskQueue, BackgroundTaskQueue>();
        //Services.AddScoped<KernalFunctions>();
        //Services.AddScoped<ChatLogWriter>();
        //Services.AddHostedService<QueuedHostedService>();
    }




    public static async Task<WebApplication> BuildServices(this WebApplication app)
    {
        using (var scope = app.Services.CreateScope())
        {
            var services = scope.ServiceProvider;

            var db = services.GetRequiredService<AppDbContext>();
            await db.Database.MigrateAsync();

            await DbSeeder.SeedAsync(scope.ServiceProvider);
        }

        app.UseMiddleware<ExceptionHandlingMiddleware>();

        app.MapOpenApi();
        app.UseSwagger();
        app.UseSwaggerUI();


        app.UseHttpsRedirection();
        app.UseStaticFiles();

        app.UseRouting();
        app.UseCors("MyPolicy");

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapGet("/", context =>
        {
            context.Response.Redirect("/swagger");
            return Task.CompletedTask;
        });

        app.MapControllers();

        return app;

    }
}