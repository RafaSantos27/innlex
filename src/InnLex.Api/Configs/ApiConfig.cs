using FluentValidation.AspNetCore;
using InnLex.Shared.Converters;
using Microsoft.AspNetCore.Mvc;

namespace InnLex.Api.Configs
{
    public static class ApiConfig
    {
        public static IServiceCollection AddApiConfig(this IServiceCollection services)
        {
            services.AddRouting(options => options.LowercaseUrls = true);
            services.AddControllers()
                    .AddNewtonsoftJson(x =>
                    {
                        x.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;
                        x.SerializerSettings.Converters.Add(new DateTimeBrasiliaConverter());
                    });
            services.AddFluentValidationAutoValidation(config => config.DisableDataAnnotationsValidation = true);
            services.Configure<ApiBehaviorOptions>(options => options.SuppressModelStateInvalidFilter = true);
            services.AddCors();
            services.AddEndpointsApiExplorer();
            services.AddHttpContextAccessor();
            services.AddRazorPages();

            return services;
        }

        public static WebApplication UseApiConfig(this WebApplication app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseCors(x => x
                    .AllowAnyMethod()
                    .AllowAnyHeader()
                    .SetIsOriginAllowed(origin => true)
                    .AllowCredentials());

                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseHsts();
                app.UseHttpsRedirection();
            }

            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseStaticFiles();
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
            app.MapControllers();

            return app;
        }
    }
}
