using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LearningDotNet.Data;
using LearningDotNet.Repositories;
using LearningDotNet.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace LearningDotNet
{
    /// <summary>
    /// Clase de configuración de la aplicación
    /// Equivalente a una clase @Configuration en Spring Boot
    /// Aquí se configuran servicios (DI) y el pipeline de requests (middleware)
    /// </summary>
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        /// <summary>
        /// Configuración de la aplicación (appsettings.json)
        /// Equivalente a application.properties o application.yml en Spring Boot
        /// Acceso: Configuration["MiClave"] o Configuration.GetSection("MiSeccion")
        /// </summary>
        public IConfiguration Configuration { get; }

        /// <summary>
        /// INYECCIÓN DE DEPENDENCIAS
        /// Configura todos los servicios del contenedor de IoC (Inversión de Control)
        /// Similar a @Bean, @Service, @Component en Spring Boot
        ///
        /// Ejemplo de cómo añadir servicios:
        /// services.AddScoped<IUserService, UserService>();     // Como @Service (uno por request)
        /// services.AddSingleton<ICacheService, CacheService>(); // Como @Component con scope singleton
        /// services.AddTransient<IEmailService, EmailService>(); // Uno nuevo cada vez que se inyecta
        /// </summary>
        public void ConfigureServices(IServiceCollection services)
        {
            // Habilita los controladores REST (similar a @RestController en Spring)
            services.AddControllers();
            
            // Registrar DBContext con SQL Server
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(Configuration.GetConnectionString("DefaultConnection")));
            
            // Registrar Repository (capa de acceso a datos)
            services.AddScoped<IProductRepository, ProductRepository>();
            
            // Registrar Service (capa de lógica de negocio)
            services.AddScoped<IProductService, ProductService>();

            // Aquí puedes añadir más servicios:
            // services.AddSwaggerGen(); // Documentación API (como Swagger en Spring)
        }

        /// <summary>
        /// MIDDLEWARE PIPELINE - Configuración del flujo de requests HTTP
        /// Similar a Filters e Interceptors en Spring Boot
        /// El orden de los middleware es IMPORTANTE (se ejecutan en orden)
        /// </summary>
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            // Si estamos en desarrollo, muestra página de errores detallada
            // Similar a mostrar stack traces en desarrollo
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            // Redirige automáticamente HTTP a HTTPS
            // Similar a security.require-ssl=true en Spring
            app.UseHttpsRedirection();

            // Habilita el routing (necesario para mapear URLs a controladores)
            // Equivalente a @RequestMapping en Spring
            app.UseRouting();

            // Habilita autorización (necesario para [Authorize])
            // Similar a Spring Security
            app.UseAuthorization();

            // Mapea los endpoints de los controladores
            // Busca clases con [ApiController] y [Route]
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers(); // Similar a @RestController + @RequestMapping
            });
        }
    }
}
