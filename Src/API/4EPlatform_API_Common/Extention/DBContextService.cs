namespace _4EPlatform_Common_API.Extention
{
    public static class DBContextService
    {
        public static void DatatBaseContext(this IServiceCollection services, WebApplicationBuilder config, bool IsDevelopment)
        {
            services.AddDbContext<AppDBContext>(options =>
            {
                options.UseLazyLoadingProxies().UseSqlServer(config.Configuration.GetConnectionString("DefaultConnection"));

                options.EnableSensitiveDataLogging(IsDevelopment);
            });
        }
    }
}
