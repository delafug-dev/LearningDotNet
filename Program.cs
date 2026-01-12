using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace LearningDotNet
{
    /// <summary>
    /// Punto de entrada de la aplicación
    /// Equivalente a la clase Main con @SpringBootApplication en Spring Boot
    /// </summary>
    public class Program
    {
        /// <summary>
        /// Método principal - equivalente al main() en Java
        /// Similar a: SpringApplication.run(Application.class, args);
        /// </summary>
        public static void Main(string[] args)
        {
            CreateHostBuilder(args).Build().Run();
        }

        /// <summary>
        /// Configura el host de la aplicación web
        /// - Host.CreateDefaultBuilder() configura logging, configuración, etc. (como Spring Boot auto-configuration)
        /// - UseStartup<Startup>() indica qué clase contiene la configuración (similar a @Configuration)
        /// </summary>
        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>();
                });
    }
}
