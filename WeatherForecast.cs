using System;

namespace LearningDotNet
{
    /// <summary>
    /// Modelo de datos para pronóstico del tiempo
    /// Equivalente a un POJO o DTO en Java/Spring Boot
    /// Se serializa automáticamente a JSON cuando se retorna desde un controller
    /// </summary>
    public class WeatherForecast
    {
        /// <summary>
        /// Propiedad auto-implementada (Auto-property)
        /// { get; set; } genera automáticamente getter y setter privados
        /// Equivalente en Java con Lombok: @Data o @Getter @Setter
        ///
        /// Sin Lombok en Java sería:
        /// private DateTime date;
        /// public DateTime getDate() { return date; }
        /// public void setDate(DateTime date) { this.date = date; }
        /// </summary>
        public DateTime Date { get; set; }

        /// <summary>
        /// Temperatura en Celsius
        /// { get; set; } = getter y setter automáticos
        /// </summary>
        public int TemperatureC { get; set; }

        /// <summary>
        /// Propiedad calculada (read-only property)
        /// El operador => indica una expresión (expression-bodied property)
        /// Solo tiene getter, se calcula cada vez que se accede
        ///
        /// Equivalente en Java:
        /// public int getTemperatureF() {
        ///     return 32 + (int)(temperatureC / 0.5556);
        /// }
        ///
        /// No se puede asignar (no tiene set), solo se lee
        /// </summary>
        public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);

        /// <summary>
        /// Descripción textual del clima
        /// string en C# = String en Java (pero con minúscula por convención)
        /// </summary>
        public string Summary { get; set; }
    }

    /* NOTAS IMPORTANTES sobre propiedades en C#:
     *
     * 1. { get; set; } - Propiedad auto-implementada (getter y setter públicos)
     *    Equivale a:
     *    private DateTime _date;
     *    public DateTime Date {
     *        get { return _date; }
     *        set { _date = value; }
     *    }
     *
     * 2. { get; private set; } - Solo se puede modificar dentro de la clase
     *    Similar a un setter private en Java
     *
     * 3. => expresión - Propiedad de solo lectura calculada
     *    Similar a un método getter en Java
     *
     * 4. En C# usamos PascalCase para propiedades públicas (Date, Name, etc.)
     *    En Java usamos camelCase (date, name, etc.)
     */
}
