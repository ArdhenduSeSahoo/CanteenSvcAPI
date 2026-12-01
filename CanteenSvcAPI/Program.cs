
using CanteenSvcAPI.CanteenRepository.Contexts;
using CanteenSvcAPI.Models;
using CanteenSvcAPI.Services;
using CanteenSvcAPI.Utility;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Serilog;
using Serilog.Events;
using System.Threading.Channels;


var projectFolder = CustomDataConstants.ProjectFolder;
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    //.WriteTo.File("log.txt",
    //    rollingInterval: RollingInterval.Day,
    //    rollOnFileSizeLimit: true)
    .CreateLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);
    if (builder.Environment.IsProduction())
    {
        projectFolder = builder.Environment.ContentRootPath + "\\CMS_Files";
        CustomDataConstants.ProjectFolder = builder.Environment.ContentRootPath + "\\CMS_Files";
    }

    builder.Host.UseSerilog((context, loggerConfiguration) =>
    {
        loggerConfiguration.WriteTo.Console();

        loggerConfiguration.MinimumLevel.Information()
                            .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
                            .MinimumLevel.Override("System", LogEventLevel.Warning);
        loggerConfiguration.WriteTo.Console(restrictedToMinimumLevel: LogEventLevel.Information);
        loggerConfiguration.WriteTo.File(Path.Combine(projectFolder, "Logs", "log-.txt"),
            rollingInterval: RollingInterval.Day,
            restrictedToMinimumLevel: LogEventLevel.Error
            );
        //loggerConfiguration.ReadFrom.Configuration(context.Configuration);
    });

    AppConfigs appConfigs = new AppConfigs();

    if (!Directory.Exists(projectFolder))
    {
        Directory.CreateDirectory(projectFolder);
    }

    //if (File.Exists(Path.Combine(projectFolder, "AppConfigs.json")))
    {

        var appConfigJson = File.ReadAllText(Path.Combine(projectFolder, "AppConfigs.json"));
        appConfigs = System.Text.Json.JsonSerializer.Deserialize<AppConfigs>(appConfigJson) ?? new AppConfigs();
        builder.Environment.EnvironmentName = appConfigs.getAppEnvironment();
        //var con = appConfigs.getConnectionString();
        //AppConfigs appconff = appConfigs.getEncryptedObject();
        //var appConfigJson2 = System.Text.Json.JsonSerializer.Serialize(appconff);
        //Console.WriteLine(appConfigJson2.ToString());



    }
    //else
    //{
    //    File.WriteAllText(Path.Combine(projectFolder, "AppConfigs.json"), System.Text.Json.JsonSerializer.Serialize(appConfigs));
    //}

    // Add services to the container.

    builder.Services.AddControllers().AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });
    builder.Services.AddOpenApi(options =>
    {
        options.AddDocumentTransformer((document, context, cancellationToken) =>
        {
            document.Components ??= new();
            document.Components.SecuritySchemes ??= new Dictionary<string, Microsoft.OpenApi.Models.OpenApiSecurityScheme>();

            // Add JWT Bearer authentication scheme
            document.Components.SecuritySchemes.Add("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Description = "JWT Authorization header using the Bearer scheme. Enter your JWT token in the text input below.",
                In = Microsoft.OpenApi.Models.ParameterLocation.Header,
                Name = "Authorization"
            });

            // Add security requirement to all operations
            document.SecurityRequirements ??= new List<Microsoft.OpenApi.Models.OpenApiSecurityRequirement>();
            document.SecurityRequirements.Add(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
            {
                {
                    new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                    {
                        Reference = new Microsoft.OpenApi.Models.OpenApiReference
                        {
                            Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    Array.Empty<string>()
                }
            });

            return Task.CompletedTask;
        });
    });

    builder.Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
    }).AddJwtBearer(options =>
    {

        options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = appConfigs.getTokenIssuer(),
            ValidAudience = appConfigs.getTokenAudience(),
            ClockSkew = TimeSpan.Zero,
            IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(appConfigs.getSecretKey()))
        };
        //options.Events = new JwtBearerEvents
        //{
        //    OnAuthenticationFailed = context =>
        //    {
        //        //Console.WriteLine("Authentication failed: " + context.Exception.Message);
        //        if (builder.Environment.IsDevelopment())
        //        {
        //            context.Response.Redirect("/Error");
        //        }
        //        else
        //        {
        //            var logouturl = appConfigs.getLogOutURL();
        //            context.Response.Redirect(logouturl, permanent: true);
        //        }

        //        return Task.CompletedTask;
        //    }
        //};
    });

    builder.Services.AddPooledDbContextFactory<CanteenManageDBContext>(option =>
    {
        //option.UseSqlServer(builder.Configuration.GetConnectionString("CantenSystemDBConnection"));
        option.UseSqlServer(appConfigs.getConnectionString());
        if (builder.Environment.IsDevelopment())
        {
            option.LogTo(Console.WriteLine, LogLevel.Information)
                  .EnableSensitiveDataLogging(true)
                  .UseQueryTrackingBehavior(QueryTrackingBehavior.TrackAll)
                  .EnableDetailedErrors();
        }

    });

    builder.Services.AddHttpClient(CustomDataConstants.PortalAuthValidater, httpClient =>
    {
        httpClient.BaseAddress = new Uri(appConfigs.PortalAuthValidaTorBaseURL);
        httpClient.DefaultRequestHeaders.Clear();

    }).SetHandlerLifetime(TimeSpan.FromHours(1));

    builder.Services.AddSingleton<SessionManager>();
    builder.Services.AddSingleton<AppConfigProvider>();
    builder.Services.AddSingleton<OrderDataCaching>();
    builder.Services.AddSingleton<Channel<OrderConformingChanelRequest>>(_ => Channel.CreateUnbounded<OrderConformingChanelRequest>(new UnboundedChannelOptions
    {
        AllowSynchronousContinuations = false,
    }));

    //builder.Services.AddHostedService<OrderProcessingBackgroundServices>();

    builder.Services.AddScoped<CanteenManageContextFactory>();
    builder.Services.AddScoped(sp => sp.GetRequiredService<CanteenManageContextFactory>().CreateDbContext());
    builder.Services.AddHostedService<OrderProcessingBackgroundServices>();
    builder.Services.AddScoped<UtilityServices>();
    builder.Services.AddTransient<LoginService>();
    builder.Services.AddScoped<FoodListingService>();
    builder.Services.AddScoped<OrderingService>();
    builder.Services.AddScoped<CartService>();

    var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";
    builder.Services.AddCors(options =>
    {
        options.AddPolicy(name: MyAllowSpecificOrigins,
                          policy =>
                          {
                              policy.WithOrigins("*");
                              policy.AllowAnyOrigin();
                              policy.AllowAnyHeader();
                              policy.AllowAnyMethod();

                          });
    });



    var app = builder.Build();
    app.UseCors(MyAllowSpecificOrigins);

    // Configure the HTTP request pipeline.
    //if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
        app.UseSwaggerUI(opt =>
        {
            opt.SwaggerEndpoint("/openapi/v1.json", "v1");
            opt.RoutePrefix = "sw";
        });
    }

    app.UseStaticFiles(
        new StaticFileOptions
        {
            FileProvider = new PhysicalFileProvider(
              Path.Combine(projectFolder, "FoodImages")),
            RequestPath = "/api/FoodImage"
        });
    //app.UseStaticFiles(
    //    new StaticFileOptions
    //    {
    //        FileProvider = new PhysicalFileProvider(
    //           Path.Combine(projectFolder, "images")),
    //        RequestPath = "/images"
    //    });


    //app.UseHttpsRedirection();

    app.UseAuthentication();
    app.UseAuthorization();

    app.MapControllers();

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application start-up failed");
}
finally
{
    Log.CloseAndFlush();
}
