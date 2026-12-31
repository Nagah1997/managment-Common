using _4EPlatform.PermissionsGroupingChecker;
using _4EPlatform_API_Common.MiddleWares;
using _4EPlatform_Common_API.Extention;
using _4EPlatform_Common_API.GrpClientsConfig;
using _4EPlatform_Common_API.MiddleWares;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Options;
using Shared.RateLimit;
using UploadHelper.Helpers;



try
{
    var builder = WebApplication.CreateBuilder(args);
    Upload.Initialize(builder.Configuration);

    builder.Services.AddUnitOfWorkRepository();
    builder.Services.AddDiServices();
    builder.Services.AddGrpc();

    //builder.Services.AddGrpcReflection();

    builder.WebHost.ConfigureKestrel(options =>
    {
        options.Listen(IPAddress.Any, 7054, o => o.Protocols = HttpProtocols.Http2);

        // ADDED THIS LINE to fix the problem
        options.Listen(IPAddress.Any, 5076, o => o.Protocols = HttpProtocols.Http1);

    });


    //DBContext
    builder.Services.DatatBaseContext(builder, builder.Configuration?.GetValue<bool>("IsDevelopment") ?? false);
    builder.Services.AddUserManagementGrpcClients(builder.Configuration["GrpcServiceSettings:UserManagementUrl"]);
    builder.Services.AddOrgHierararchyGrpcClients(builder.Configuration["GrpcServiceSettings:OrgHierararchyUrl"]);
    builder.Services.AddStudyGrpcClients(builder.Configuration["GrpcServiceSettings:StudiesUrl"]);
    builder.Services.AddDefenseGrpcClients(builder.Configuration["GrpcServiceSettings:DefenceUrl"]);
    builder.Services.AddArchiveDocumentGrpcClients(builder.Configuration["GrpcServiceSettings:documentarchiveUrl"]);
    builder.Services.AddTasksGrpcClients(builder.Configuration["GrpcServiceSettings:TaskUrl"]);
    builder.Services.AddSharesGrpcClients(builder.Configuration["GrpcServiceSettings:MasharakatUrl"]);
    builder.Services.AddNotificationClient(builder.Configuration["GrpcServiceSettings:NotificationUrl"]);
    builder.Services.AddBlogGrpcClients(builder.Configuration["GrpcServiceSettings:JudgementUrl"]);
    builder.Services.AddLegalGrpcClients(builder.Configuration["GrpcServiceSettings:LegalUrl"]);

    builder.Services.AddLocalizationOptions();
    Log.Logger = new LoggerConfiguration()
          .WriteTo.Elasticsearch(new ElasticsearchSinkOptions(new Uri("http://elasticsearch:9200"))
          {
              AutoRegisterTemplate = true,
              AutoRegisterTemplateVersion = AutoRegisterTemplateVersion.ESv6
          }).CreateLogger();
    builder.Host.UseSerilog();
    builder.Services.AddControllers();

    var logger = new LoggerConfiguration()
              .ReadFrom.Configuration(builder.Configuration)
              .Enrich.FromLogContext()
              .CreateLogger();
    builder.Host.UseSerilog(logger);
    // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
    builder.Services.AddEndpointsApiExplorer();

    #region Swagger
    builder.Services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc("v1", new OpenApiInfo
        {
            Version = "v1",
            Title = "Common APIs Reference",
        });

        c.CustomSchemaIds(type => type.FullName?.Replace("+", "."));

        c.AddSecurityDefinition(
        "token",
        new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            BearerFormat = "JWT",
            Scheme = "Bearer",
            In = ParameterLocation.Header,
            Name = HeaderNames.Authorization
        }
            );
        c.AddSecurityRequirement(
        new OpenApiSecurityRequirement
        {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "token"
                            },
                        },
                        Array.Empty<string>()
                    }
        }
            );
    });
    #endregion
    builder.Services.AddSwaggerGen();
    builder.Services.AddTransient<IHttpContextAccessor, HttpContextAccessor>();
    builder.Services.AddRateLimitings(builder.Configuration);

    //Cors
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("AllowCors", policy =>
            policy.WithOrigins(
                    builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
                        ?? new[] { "http://localhost:3000" })
                .AllowAnyHeader()
                .AllowAnyMethod());
    });
    //builder.Services.AddCors(options =>
    //{
    //    options.AddPolicy("AllowCors",
    //        builder =>
    //        {
    //            builder
    //            .AllowAnyHeader()
    //            .AllowAnyMethod()
    //            .WithOrigins("http://localhost:3000")
    //             .SetIsOriginAllowed((host) => true)
    //            .AllowCredentials();
    //        });
    //});

    builder.Services.AddVersioning();
    builder.Services.AddGrpc();

    builder.Services.AddAuthentication("Bearer")
          .AddJwtBearer("Bearer", options =>
          {
              // the name of your api resources   
              options.Audience = "UserManagementServer";
              /// identity server url                    
              options.Authority = builder.Configuration.GetValue<string>("IdentityUrl");
              options.RequireHttpsMetadata = false;
          });

    builder.Services.AddAuthorization(options =>
    {
        options.AddPolicy("ResourceOwnerPolicy", policy =>
        {
            policy.AddAuthenticationSchemes("Bearer");
            policy.RequireClaim("scope", "4EMicroServices"); // Require scope associated with Resource Owner Password token
        });

        options.AddPolicy("ClientCredentialsPolicy", policy =>
        {
            policy.AddAuthenticationSchemes("Bearer");
            policy.RequireClaim("scope", "CPAggregatorAPI"); // Require scope associated with Client Credentials token
        });
    });

    builder.Services.AddHttpClient("WatermarkClient", client =>
    {
        client.Timeout = TimeSpan.FromSeconds(30);
    });
    builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
    builder.Services.AddProblemDetails();
    var app = builder.Build();
    app.UseMiddleware<HtmlSanitizerMiddleware>();

    //// Configure the HTTP request pipeline.
    if (builder.Configuration?.GetValue<bool>("IsDevelopment") ?? false)
    {

        app.UseSwagger();
        app.UseSwaggerUI();

    }
    app.UseHsts();

    #region Localization Middleware

    var options = app.Services.GetService<IOptions<RequestLocalizationOptions>>();
    app.UseRequestLocalization(options.Value);
    #endregion
    using (var serviceScope = app.Services.CreateScope())
    {
        var dbContext = serviceScope.ServiceProvider.GetRequiredService<AppDBContext>();
        var serviceProvider = serviceScope.ServiceProvider;
        if (!serviceScope.ServiceProvider.GetService<AppDBContext>().AllMigrationsApplied())
        {
            serviceScope.ServiceProvider.GetService<AppDBContext>().Migrate();
        }
        ContextSeed.Seed(dbContext, serviceProvider, builder.Configuration);
    }


    //app.MapGrpcReflectionService();
    app.UseCors("AllowCors");
    app.UseRouting();
    app.UseHttpsRedirection();
    app.UseAuthentication();
    app.UseRateLimiter();
    app.UseAuthorization();
    app.UseExceptionHandler();

    app.UseMiddleware<PermissionsGroupingCheckerMiddleware>();
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot")),
        RequestPath = "/wwwroot"
    });

    app.UseSerilogRequestLogging();
    app.AddMapGrpcServicesApp();
    app.MapControllers();

    app.Run();
}
catch (Exception ex)
{
    Console.WriteLine(ex.ToString());
    throw ex;
}
