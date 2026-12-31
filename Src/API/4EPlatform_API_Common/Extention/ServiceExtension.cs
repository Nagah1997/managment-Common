using _4EPlatform.Application;
using _4EPlatform.Application.ClientGrpc.LKSecretLevel;
using _4EPlatform.Application.ClientGrpc.Notification;
using _4EPlatform.Application.ClientGrpc.Org;
using _4EPlatform.Application.ClientGrpc.User;
using _4EPlatform.Application.ClientHttp.BCoreSmart;
using _4EPlatform.Application.Features.ChatbotFeature;
using _4EPlatform.Application.Helpers.PdfConverter;
using _4EPlatform.Application.Helpers.PdfServices;
using _4EPlatform.Application.Helpers.PdfServices.PdfWatermark;
using _4EPlatform.Application.Helpers.UploadHelper;
using _4EPlatform.Application.IClientGrpc.Notification;
using _4EPlatform.Application.IClientGrpc.Org;
using _4EPlatform.Application.IClientGrpc.RelatedLKSecretLevel;
using _4EPlatform.Application.IClientGrpc.User;
using _4EPlatform.Application.PdfTemplates;
using _4EPlatform.Application.Services.DefaultUsers;
using _4EPlatform.Application.Services.LookUps;
using _4EPlatform.Application.Services.SecretLevelDependencyChecker;
using _4EPlatform.Application.Services.Vacations;
using _4EPlatform.PermissionsGroupingChecker;
using _4EPlatForm.Infrastrucure.Repostories.JudgmentReports;
using _4EPlatForm.Infrastrucure.Repostories.StudyReports;
using _4EPlatform_Common_API.MiddleWares;
using System.IdentityModel.Claims;

namespace _4EPlatform_Common_API.Extention
{
    public static class ServiceExtension
    {

        public static void AddMapGrpcServicesApp(this WebApplication app)
        {

            app.MapGrpcService<LookUp>();
            app.MapGrpcService<VacationsService>();
            app.MapGrpcService<DefaultUserService>();

        }

        public static void AddUnitOfWorkRepository(this IServiceCollection services)
        {
            services.AddScoped(typeof(IUnitOfWork), typeof(UnitOfWork));
            services.AddScoped(typeof(IGRepository<>), typeof(GRepository<>));
            services.AddScoped<PermissionsGroupingCheckerMiddleware, PermissionsGroupingCheckerMiddleware>();

        }
        public static void AddDiServices(this IServiceCollection services)
        {
            //    services.AddAutoMapper(AppDomain.CurrentDomain.Load("4EPlatform.Application"));

            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(typeof(ApplicationLayer).Assembly);
            });

            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
            services.AddAutoMapper(Assembly.GetExecutingAssembly());
            services.AddAutoMapper(typeof(ApplicationLayer).Assembly);
            services.AddScoped<GlobalExceptionHandler, GlobalExceptionHandler>();
            services.AddSingleton<ITokenService, TokenService>();
            services.AddScoped<IUserClient, UserClient>();
            services.AddScoped<IOrgClient, OrgClient>();
            services.AddScoped<INotificationClient, NotificationClient>();
            services.AddScoped<IRelatedLKSecretLevel, RelatedLKSecretLevelClient>();
            services.AddSingleton<PuppeteerBrowserService>();
            services.AddSingleton<PdfHeaderFooterTemplates>();
            services.AddScoped<PdfService>();

            services.AddScoped<ISecretLevelDependencyChecker, SecretLevelDependencyChecker>();
            services.AddScoped<IPdfWatermarkService, PdfWatermarkService>();
            services.AddScoped<UrlHelperService>();
            // ============ تسجيل HtmlSanitizerService ============
            services.AddSingleton<IHtmlSanitizerService, HtmlSanitizerService>();

            services.AddScoped<IStudyReportsRepository, StudyReportsRepository>();
            services.AddScoped<IJudgmentReportsRepository, JudgmentReportsRepository>();

            services.AddScoped<ChatbotMessageSender>();
            services.AddHttpClient<IBCoreSmartClient, BCoreSmartClient>((sp, client) =>
            {
                var settings = sp.GetRequiredService<IConfiguration>()
                                 .GetSection(BCoreSmartSettings.SectionName)
                                 .Get<BCoreSmartSettings>() ?? new BCoreSmartSettings();

                if (!string.IsNullOrWhiteSpace(settings.BaseUrl))
                    client.BaseAddress = new Uri(settings.BaseUrl);

                client.Timeout = Timeout.InfiniteTimeSpan;
            });

            services.AddSingleton<NotificationQueue>();
            services.AddScoped<BackgroundNotificationClient>();
            services.AddHostedService<NotificationBackgroundService>();


        }

        
            //public const string PolicyName = "FixedWindowPolicy";

            //public static void AddRateLimitings(this IServiceCollection services, IConfiguration configuration)
            //{
            //    var section = configuration.GetSection("RateLimit");
            //    var permitLimit = section.GetValue<int>("PermitLimit");
            //    var anonymousPermitLimit = section.GetValue<int?>("AnonymousPermitLimit") ?? permitLimit;
            //    var queueLimit = section.GetValue<int>("QueueLimit");
            //    var window = TimeSpan.FromSeconds(section.GetValue<int>("WindowSeconds"));

            //    services.AddRateLimiter(options =>
            //    {
            //        options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            //        // One counter per caller (user id, or client IP when not authenticated)
            //        // instead of one counter shared by every caller.
            //        options.AddPolicy(PolicyName, httpContext =>
            //        {
            //            var userId = GetUserId(httpContext);
            //            var isUser = userId is not null;
            //            var key = isUser
            //                ? $"user:{userId}"
            //                : $"ip:{httpContext.Connection.RemoteIpAddress}";

            //            return RateLimitPartition.GetFixedWindowLimiter(key, _ => new FixedWindowRateLimiterOptions
            //            {
            //                PermitLimit = isUser ? permitLimit : anonymousPermitLimit,
            //                Window = window,
            //                QueueLimit = queueLimit,
            //                QueueProcessingOrder = QueueProcessingOrder.OldestFirst
            //            });
            //        });
            //    });
            //}

            //// Check which claim your tokens carry (see LoggedInUserProvider) and keep only the right one.
            //private static string? GetUserId(HttpContext httpContext)
            //{
            //    var user = httpContext.User;
            //    if (user.Identity?.IsAuthenticated != true) return null;

            //    return user.FindFirst(ClaimTypes.NameIdentifier)?.Value
            //           ?? user.FindFirst("sub")?.Value
            //           ?? user.FindFirst("id")?.Value;
            //}
        

        public static void AddVersioning(this IServiceCollection services)
        {
            services.AddApiVersioning().AddApiExplorer(options =>
            {
                // Add the versioned API explorer, which also adds IApiVersionDescriptionProvider service
                // note: the specified format code will format the version as "'v'major[.minor][-status]"
                options.GroupNameFormat = "'v'VVV";

                // note: this option is only necessary when versioning by url segment. the SubstitutionFormat
                // can also be used to control the format of the API version in route templates
            });
        }
        public static void AddLocalizationOptions(this IServiceCollection services)
        {
            #region Localization
            services.AddLocalization(opt =>
            {
                opt.ResourcesPath = "";
            });

            services.Configure<RequestLocalizationOptions>(options =>
            {
                List<CultureInfo> supportedCultures = new List<CultureInfo>{
            new CultureInfo("en-US"),
            new CultureInfo("de-DE"),
            new CultureInfo("fr-FR"),
            new CultureInfo("ar")};

                options.DefaultRequestCulture = new RequestCulture("ar");
                options.SupportedCultures = supportedCultures;
                options.SupportedUICultures = supportedCultures;
            });

            #endregion
        }
    }
}
