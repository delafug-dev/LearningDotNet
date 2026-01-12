using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace LearningDotNet.Controllers
{
    /// <summary>
    /// Controlador REST para pronósticos del tiempo
    /// Equivalente a @RestController en Spring Boot
    /// </summary>
    [ApiController]  // Marca esta clase como controlador API (similar a @RestController)
    [Route("[controller]")]  // Define la ruta base: /weatherforecast (toma el nombre del controller sin "Controller")
    // Equivalente a @RequestMapping("/weatherforecast")
    public class WeatherForecastController : ControllerBase  // Hereda de ControllerBase (clase base para APIs REST)
    {
        // Array estático de resúmenes (datos de ejemplo)
        // readonly = solo se puede asignar al declarar o en el constructor (similar a final en Java)
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        // Logger inyectado por dependencia
        // El _ es convención en C# para campos privados (similar a this. en Java)
        private readonly ILogger<WeatherForecastController> _logger;

        /// <summary>
        /// Constructor - la inyección de dependencias ocurre automáticamente
        /// No necesitas @Autowired como en Spring - .NET lo hace por convención
        /// ILogger es una interfaz, .NET inyecta la implementación automáticamente
        /// </summary>
        public WeatherForecastController(ILogger<WeatherForecastController> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Endpoint GET: /weatherforecast
        /// Equivalente a @GetMapping en Spring Boot
        /// Retorna un array de pronósticos del tiempo
        /// </summary>
        [HttpGet]  // Similar a @GetMapping
        public IEnumerable<WeatherForecast> Get()  // IEnumerable<T> es similar a List<T> en Java
        {
            var rng = new Random();  // var = inferencia de tipo (como var en Java 10+)

            // LINQ (Language Integrated Query) - similar a Stream API en Java
            // Enumerable.Range(1, 5) crea [1, 2, 3, 4, 5]
            // .Select() es como .map() en Java Streams
            // .ToArray() materializa el resultado (como .collect(Collectors.toList()))
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                // Sintaxis de inicialización de objetos (no necesitas constructor)
                Date = DateTime.Now.AddDays(index),
                TemperatureC = rng.Next(-20, 55),  // Número aleatorio entre -20 y 54
                Summary = Summaries[rng.Next(Summaries.Length)]
            })
            .ToArray();

            // Equivalente en Java Stream API:
            // return IntStream.range(1, 6)
            //     .mapToObj(i -> {
            //         WeatherForecast wf = new WeatherForecast();
            //         wf.setDate(LocalDateTime.now().plusDays(i));
            //         // ...
            //         return wf;
            //     })
            //     .collect(Collectors.toList());
        }
    }
}
