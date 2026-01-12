# 🎯 Guía de Aprendizaje: .NET Core para Desarrolladores Spring Boot

## 📚 Estado Actual del Proyecto
Has creado una API REST básica con:
- ✅ Controlador REST (`WeatherForecastController`)
- ✅ Modelo/DTO (`WeatherForecast`)
- ✅ Configuración básica (`Startup.cs`)
- ✅ Punto de entrada (`Program.cs`)

---

## 🗺️ Roadmap de Aprendizaje

### **NIVEL 1: Fundamentos (Ya completado) ✅**
- Estructura básica de proyecto
- Controlador REST simple
- Modelos de datos
- Inyección de dependencias básica

---

### **NIVEL 2: Expandir la API - CRUD Completo** 🎯 **EMPIEZA AQUÍ**

#### **Paso 1: Crear un dominio más realista (30 min)**
Vamos a crear una API de gestión de **Productos** (Products) con operaciones CRUD completas.

**Tareas:**
1. Crear modelo `Product` con propiedades:
   - `Id` (int)
   - `Name` (string)
   - `Description` (string)
   - `Price` (decimal)
   - `CreatedAt` (DateTime)

2. Crear `ProductController` con endpoints:
   - `GET /api/products` - Listar todos
   - `GET /api/products/{id}` - Obtener por ID
   - `POST /api/products` - Crear producto
   - `PUT /api/products/{id}` - Actualizar
   - `DELETE /api/products/{id}` - Eliminar

**Conceptos a aprender:**
- `[Route("api/[controller]")]` - Rutas personalizadas
- `[HttpGet("{id}")]` - Path variables (como `@PathVariable`)
- `[FromBody]` - Request body (como `@RequestBody`)
- `ActionResult<T>` - Respuestas HTTP con códigos de estado
- `CreatedAtAction()`, `NotFound()`, `Ok()` - Métodos de respuesta

---

#### **Paso 2: Implementar un servicio (Service Layer) (30 min)**

**Tareas:**
1. Crear interfaz `IProductService`
2. Crear implementación `ProductService`
3. Registrar el servicio en `Startup.cs`
4. Inyectarlo en el controlador

**Conceptos a aprender:**
- Patrón Repository/Service (igual que en Spring)
- `services.AddScoped<IProductService, ProductService>()` - Registro de servicios
- Inyección de dependencias por constructor (igual que `@Autowired`)

**Comparación con Spring Boot:**
```java
// Spring Boot
@Service
public class ProductService { }

// .NET
// En Startup.cs:
services.AddScoped<IProductService, ProductService>();
```

---

### **NIVEL 3: Persistencia de Datos - Entity Framework Core**

#### **Paso 3: Configurar base de datos con EF Core (45 min)**

**Tareas:**
1. Instalar paquetes NuGet:
   ```bash
   dotnet add package Microsoft.EntityFrameworkCore.SqlServer
   dotnet add package Microsoft.EntityFrameworkCore.Design
   dotnet add package Microsoft.EntityFrameworkCore.Tools
   ```

2. Crear `AppDbContext` (equivalente a configuración JPA)
3. Configurar connection string en `appsettings.json`
4. Registrar DbContext en `Startup.cs`
5. Crear migraciones y actualizar BD

**Conceptos a aprender:**
- Entity Framework Core = Hibernate/JPA en Java
- `DbContext` = EntityManager en JPA
- `DbSet<T>` = Repository básico
- Migraciones = Flyway/Liquibase

**Comandos útiles:**
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

---

#### **Paso 4: Implementar Repository Pattern (30 min)**

**Tareas:**
1. Crear `IProductRepository`
2. Crear `ProductRepository` usando `DbContext`
3. Actualizar `ProductService` para usar el repository

**Comparación con Spring Boot:**
```java
// Spring Boot
public interface ProductRepository extends JpaRepository<Product, Long> { }

// .NET - Lo implementas tú con DbContext
public class ProductRepository : IProductRepository {
    private readonly AppDbContext _context;
    // CRUD methods usando _context
}
```

---

### **NIVEL 4: Características Avanzadas**

#### **Paso 5: Validación de datos (20 min)**

**Tareas:**
1. Añadir Data Annotations al modelo:
   ```csharp
   [Required]
   [StringLength(100)]
   public string Name { get; set; }
   ```

2. Validar en el controlador con `ModelState.IsValid`

**Conceptos a aprender:**
- Data Annotations = `@Valid` + Bean Validation en Spring
- `[Required]`, `[Range]`, `[EmailAddress]`, etc.

---

#### **Paso 6: Manejo de excepciones global (30 min)**

**Tareas:**
1. Crear middleware de manejo de excepciones
2. Crear clases de excepción personalizadas
3. Configurar respuestas de error consistentes

**Conceptos a aprender:**
- Middleware = Filters en Spring
- `UseExceptionHandler()` = `@ControllerAdvice` en Spring

---

#### **Paso 7: DTOs y AutoMapper (30 min)**

**Tareas:**
1. Instalar AutoMapper: `dotnet add package AutoMapper.Extensions.Microsoft.DependencyInjection`
2. Crear DTOs separados (CreateProductDto, UpdateProductDto, ProductResponseDto)
3. Configurar mapeos
4. Usar en controlador

**Conceptos a aprender:**
- AutoMapper = ModelMapper/MapStruct en Java
- Separación entre entidades de BD y DTOs de API

---

#### **Paso 8: Logging estructurado (20 min)**

**Tareas:**
1. Usar `ILogger<T>` en servicios
2. Diferentes niveles: `LogInformation()`, `LogWarning()`, `LogError()`
3. Configurar logging en `appsettings.json`

**Conceptos a aprender:**
- `ILogger<T>` = SLF4J/Logback en Spring Boot
- Logging estructurado integrado

---

#### **Paso 9: Configuración y Options Pattern (20 min)**

**Tareas:**
1. Crear clase de configuración (ej: `AppSettings`)
2. Vincularla con `appsettings.json`
3. Inyectar `IOptions<AppSettings>` en servicios

**Conceptos a aprender:**
- Options Pattern = `@ConfigurationProperties` en Spring Boot

---

### **NIVEL 5: Características Profesionales**

#### **Paso 10: Documentación con Swagger/OpenAPI (15 min)**

**Tareas:**
1. Instalar Swashbuckle: `dotnet add package Swashbuckle.AspNetCore`
2. Configurar en `Startup.cs`
3. Añadir comentarios XML
4. Probar en `/swagger`

---

#### **Paso 11: Autenticación y Autorización JWT (60 min)**

**Tareas:**
1. Instalar paquetes de autenticación
2. Configurar JWT Bearer
3. Crear endpoint de login
4. Proteger endpoints con `[Authorize]`

**Conceptos a aprender:**
- `[Authorize]` = `@PreAuthorize` en Spring Security
- JWT Bearer authentication

---

#### **Paso 12: Testing (45 min)**

**Tareas:**
1. Crear proyecto de tests: `dotnet new xunit`
2. Tests unitarios con xUnit
3. Tests de integración con `WebApplicationFactory`
4. Mocking con Moq

**Conceptos a aprender:**
- xUnit = JUnit 5
- Moq = Mockito
- `WebApplicationFactory` = `@SpringBootTest`

---

#### **Paso 13: Async/Await (30 min)**

**Tareas:**
1. Convertir métodos síncronos a asíncronos
2. Usar `async Task<T>` en servicios
3. Usar `await` con Entity Framework (`ToListAsync()`, etc.)

**Conceptos a aprender:**
- `async/await` = CompletableFuture pero mucho más simple
- Programación asíncrona nativa del lenguaje

---

## 📋 Checklist de Progreso

Marca lo que vayas completando:

- [ ] **Nivel 2.1**: Crear modelo Product y ProductController
- [ ] **Nivel 2.2**: Implementar ProductService
- [ ] **Nivel 3.3**: Configurar Entity Framework Core
- [ ] **Nivel 3.4**: Implementar Repository Pattern
- [ ] **Nivel 4.5**: Añadir validaciones
- [ ] **Nivel 4.6**: Manejo de excepciones global
- [ ] **Nivel 4.7**: DTOs con AutoMapper
- [ ] **Nivel 4.8**: Logging estructurado
- [ ] **Nivel 4.9**: Options Pattern
- [ ] **Nivel 5.10**: Swagger/OpenAPI
- [ ] **Nivel 5.11**: JWT Authentication
- [ ] **Nivel 5.12**: Testing unitario e integración
- [ ] **Nivel 5.13**: Async/Await

---

## 🎓 Conceptos Clave: .NET vs Spring Boot

### Inyección de Dependencias
```csharp
// Spring Boot
@Service
public class MyService { }

// .NET
// En Startup.cs ConfigureServices():
services.AddScoped<IMyService, MyService>();
```

### Controladores REST
```csharp
// Spring Boot
@RestController
@RequestMapping("/api/products")

// .NET
[ApiController]
[Route("api/[controller]")]
```

### Path Variables
```csharp
// Spring Boot
@GetMapping("/{id}")
public Product getById(@PathVariable Long id)

// .NET
[HttpGet("{id}")]
public ActionResult<Product> GetById(int id)
```

### Request Body
```csharp
// Spring Boot
@PostMapping
public Product create(@RequestBody Product product)

// .NET
[HttpPost]
public ActionResult<Product> Create([FromBody] Product product)
```

---

## 🚀 Comandos Útiles

```bash
# Crear proyecto
dotnet new webapi -n MiProyecto

# Restaurar dependencias
dotnet restore

# Compilar
dotnet build

# Ejecutar
dotnet run

# Añadir paquete NuGet
dotnet add package NombrePaquete

# Crear migración EF Core
dotnet ef migrations add NombreMigracion

# Aplicar migraciones
dotnet ef database update

# Ejecutar tests
dotnet test
```

---

## 📚 Recursos Recomendados

1. **Documentación oficial**: https://docs.microsoft.com/aspnet/core
2. **Entity Framework Core**: https://docs.microsoft.com/ef/core
3. **Comparación .NET vs Java**: https://learn.microsoft.com/dotnet/standard/net-standard

---

## 💡 Próximos Pasos Inmediatos

### **¿Por dónde empiezo HOY?**

1. **Lee este documento completo** (10 min)
2. **Empieza con el Paso 1** - Crear modelo Product y ProductController (30 min)
3. Prueba los endpoints con Postman o el navegador
4. **Continúa con el Paso 2** - Implementar ProductService

### **Orden recomendado:**
- Niveles 2 y 3 son **ESENCIALES** - domina estos primero
- Nivel 4 son **MEJORES PRÁCTICAS** - importante para proyectos reales
- Nivel 5 son **CARACTERÍSTICAS PROFESIONALES** - para proyectos enterprise

---

## 🤝 Tips para el Aprendizaje

1. **No intentes aprenderlo todo de golpe** - ve paso a paso
2. **Compara siempre con Spring Boot** - te ayudará a conectar conceptos
3. **Escribe código con comentarios** - como ya estás haciendo (¡excelente!)
4. **Prueba cada cambio** - ejecuta y verifica que funciona
5. **Comete errores** - son la mejor forma de aprender

---

¡Éxito en tu aprendizaje! 🎉

