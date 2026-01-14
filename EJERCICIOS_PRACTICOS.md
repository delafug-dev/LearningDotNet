# 🎓 Ejercicios Prácticos - Construye tu API paso a paso

## 🎯 Objetivo
Vas a crear **TÚ MISMO** una API REST completa con la arquitectura:
```
Controller → Service → Repository → DbContext → Base de Datos
```

¡Igual que en Spring Boot! Pero escribiendo cada línea para aprender.

---

## 📋 Checklist de Progreso

- [ ] **Ejercicio 1**: Crear el modelo Product (DTO)
- [ ] **Ejercicio 2**: Crear la entidad ProductEntity
- [ ] **Ejercicio 3**: Crear el DbContext
- [ ] **Ejercicio 4**: Crear IProductRepository (interfaz)
- [ ] **Ejercicio 5**: Crear ProductRepository (implementación)
- [ ] **Ejercicio 6**: Crear IProductService (interfaz)
- [ ] **Ejercicio 7**: Crear ProductService (implementación)
- [ ] **Ejercicio 8**: Crear ProductsController
- [ ] **Ejercicio 9**: Registrar servicios en Startup.cs
- [ ] **Ejercicio 10**: Configurar base de datos
- [ ] **Ejercicio 11**: Crear migraciones
- [ ] **Ejercicio 12**: Probar la API

---

# 📝 EJERCICIO 1: Crear el Modelo Product (DTO)

## ¿Qué es?
Un **DTO (Data Transfer Object)** es el objeto que se envía/recibe en la API.
En Spring Boot sería un POJO simple.

## 📍 Ubicación
`Models/Product.cs`

## ✍️ Tu Tarea
Crea un archivo `Product.cs` en la carpeta `Models/` con:

### Propiedades que debe tener:
1. `Id` (tipo `int`)
2. `Name` (tipo `string`)
3. `Description` (tipo `string`)
4. `Price` (tipo `decimal`)
5. `CreatedAt` (tipo `DateTime`)
6. `IsAvailable` (tipo `bool`)

### Validaciones a agregar (usando Data Annotations):
- `Name`: `[Required]` y `[StringLength(100, MinimumLength = 3)]`
- `Price`: `[Range(0.01, 999999.99)]`
- `Description`: `[StringLength(500)]`

### Estructura básica:
```csharp
using System;
using System.ComponentModel.DataAnnotations;

namespace LearningDotNet.Models
{
    public class Product
    {
        // Aquí van tus propiedades con { get; set; }
        // Ejemplo: public int Id { get; set; }
    }
}
```

### 💡 Pistas:
- Las propiedades en C# usan **PascalCase** (no camelCase como Java)
- `{ get; set; }` crea automáticamente getter y setter
- `decimal` es como `BigDecimal` en Java (para dinero)
- `DateTime` es como `LocalDateTime` en Java

### ✅ Checkpoint:
Cuando termines, ejecuta:
```bash
dotnet build
```
No debe haber errores.

---

# 📝 EJERCICIO 2: Crear la Entidad ProductEntity

## ¿Qué es?
Una **Entity** representa una tabla en la base de datos.
En Spring Boot sería una clase con `@Entity`.

## 📍 Ubicación
`Entities/ProductEntity.cs`

## ✍️ Tu Tarea
Crea un archivo `ProductEntity.cs` en la carpeta `Entities/` con:

### Propiedades (iguales que Product, pero con anotaciones de BD):
1. `Id` - con `[Key]` y `[DatabaseGenerated(DatabaseGeneratedOption.Identity)]`
2. `Name` - con `[Required]` y `[MaxLength(100)]`
3. `Description` - con `[MaxLength(500)]`
4. `Price` - con `[Required]` y `[Column(TypeName = "decimal(18,2)")]`
5. `CreatedAt` - con `[Required]`
6. `UpdatedAt` - tipo `DateTime?` (nullable, opcional)
7. `IsAvailable` - con `[Required]`

### Además agrega:
- `[Table("Products")]` sobre la clase
- Un constructor que inicialice `CreatedAt = DateTime.Now`

### Estructura básica:
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LearningDotNet.Entities
{
    [Table("Products")]
    public class ProductEntity
    {
        // Aquí van tus propiedades
        
        public ProductEntity()
        {
            // Inicializar valores por defecto
        }
    }
}
```

### 💡 Comparación con Spring Boot:
```java
// Spring Boot
@Entity
@Table(name = "products")
public class Product {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private Long id;
}

// .NET equivalente
[Table("Products")]
public class ProductEntity {
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
}
```

### ✅ Checkpoint:
```bash
dotnet build
```

---

# 📝 EJERCICIO 3: Crear el DbContext

## ¿Qué es?
El **DbContext** maneja la conexión a la base de datos.
En Spring Boot sería la configuración de JPA/Hibernate.

## 📍 Ubicación
`Data/AppDbContext.cs`

## ✍️ Tu Tarea
Crea un archivo `AppDbContext.cs` en la carpeta `Data/`:

### Debe:
1. Heredar de `DbContext`
2. Tener un constructor que reciba `DbContextOptions<AppDbContext>`
3. Tener una propiedad `DbSet<ProductEntity> Products { get; set; }`
4. (Opcional) Override del método `OnModelCreating` para configuración avanzada

### Estructura básica:
```csharp
using LearningDotNet.Entities;
using Microsoft.EntityFrameworkCore;

namespace LearningDotNet.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // DbSet<ProductEntity> representa la tabla Products
        public DbSet<ProductEntity> Products { get; set; }
    }
}
```

### 💡 Comparación con Spring Boot:
```java
// Spring Boot - No necesitas escribir esto, se hace automático
// Pero conceptualmente:
@EnableJpaRepositories
@EntityScan("com.example.entities")
```

### ✅ Checkpoint:
```bash
dotnet build
```

---

# 📝 EJERCICIO 4: Crear IProductRepository (Interfaz)

## ¿Qué es?
La **interfaz del Repository** define el contrato para acceso a datos.
En Spring Boot sería `public interface ProductRepository extends JpaRepository<Product, Long>`.

## 📍 Ubicación
`Repositories/IProductRepository.cs`

## ✍️ Tu Tarea
Crea `IProductRepository.cs` en la carpeta `Repositories/`:

### Métodos que debe declarar (solo la firma, sin implementación):
1. `Task<IEnumerable<ProductEntity>> GetAllAsync()`
2. `Task<ProductEntity> GetByIdAsync(int id)`
3. `Task<ProductEntity> CreateAsync(ProductEntity product)`
4. `Task<ProductEntity> UpdateAsync(ProductEntity product)`
5. `Task<bool> DeleteAsync(int id)`
6. `Task<bool> ExistsAsync(int id)`
7. `Task<IEnumerable<ProductEntity>> SearchByNameAsync(string name)`

### Estructura básica:
```csharp
using System.Collections.Generic;
using System.Threading.Tasks;
using LearningDotNet.Entities;

namespace LearningDotNet.Repositories
{
    public interface IProductRepository
    {
        // Aquí van las firmas de los métodos
        // Ejemplo:
        // Task<IEnumerable<ProductEntity>> GetAllAsync();
    }
}
```

### 💡 Nota:
- `Task<T>` es como `CompletableFuture<T>` en Java
- Se usa para operaciones **asíncronas**

### ✅ Checkpoint:
```bash
dotnet build
```

---

# 📝 EJERCICIO 5: Crear ProductRepository (Implementación)

## ¿Qué es?
La **implementación del Repository** hace las operaciones de BD.
En Spring Boot esto lo genera automáticamente Spring Data JPA.

## 📍 Ubicación
`Repositories/ProductRepository.cs`

## ✍️ Tu Tarea
Crea `ProductRepository.cs` que implemente `IProductRepository`:

### Debe:
1. Implementar la interfaz `IProductRepository`
2. Recibir `AppDbContext` por inyección de dependencias
3. Implementar TODOS los métodos usando `_context.Products`

### Estructura básica:
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LearningDotNet.Data;
using LearningDotNet.Entities;
using Microsoft.EntityFrameworkCore;

namespace LearningDotNet.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;

        public ProductRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProductEntity>> GetAllAsync()
        {
            // Usa: await _context.Products.ToListAsync();
        }

        // Implementa los demás métodos...
    }
}
```

### 💡 Métodos útiles de Entity Framework:
- `_context.Products.ToListAsync()` - obtener todos
- `_context.Products.FindAsync(id)` - buscar por ID
- `_context.Products.AddAsync(entity)` - agregar
- `_context.Products.Update(entity)` - actualizar
- `_context.Products.Remove(entity)` - eliminar
- `_context.SaveChangesAsync()` - **guardar cambios en BD**
- `_context.Products.Where(p => condición).ToListAsync()` - filtrar

### ⚠️ IMPORTANTE:
Después de `Add`, `Update` o `Remove`, **SIEMPRE** llama a `SaveChangesAsync()`.

### 📌 EJEMPLOS COMPLETOS - Aquí va SaveChangesAsync():

```csharp
// ✅ CREATE - Necesita SaveChangesAsync()
public async Task<ProductEntity> CreateAsync(ProductEntity product)
{
    await _context.Products.AddAsync(product);
    await _context.SaveChangesAsync(); // ← AQUÍ
    return product;
}

// ✅ UPDATE - Necesita SaveChangesAsync()
public async Task<ProductEntity> UpdateAsync(ProductEntity product)
{
    _context.Products.Update(product);
    await _context.SaveChangesAsync(); // ← AQUÍ
    return product;
}

// ✅ DELETE - Necesita SaveChangesAsync()
public async Task<bool> DeleteAsync(int id)
{
    var product = await _context.Products.FindAsync(id);
    if (product == null)
        return false;
    
    _context.Products.Remove(product);
    await _context.SaveChangesAsync(); // ← AQUÍ
    return true;
}

// ❌ GET ALL - NO necesita SaveChangesAsync()
public async Task<IEnumerable<ProductEntity>> GetAllAsync()
{
    return await _context.Products.ToListAsync();
    // NO SaveChangesAsync() porque solo lee
}

// ❌ GET BY ID - NO necesita SaveChangesAsync()
public async Task<ProductEntity> GetByIdAsync(int id)
{
    return await _context.Products.FindAsync(id);
    // NO SaveChangesAsync() porque solo lee
}

// ❌ EXISTS - NO necesita SaveChangesAsync()
public async Task<bool> ExistsAsync(int id)
{
    return await _context.Products.AnyAsync(p => p.Id == id);
    // NO SaveChangesAsync() porque solo lee
}

// ❌ SEARCH - NO necesita SaveChangesAsync()
public async Task<IEnumerable<ProductEntity>> SearchByNameAsync(string name)
{
    return await _context.Products
        .Where(p => p.Name.Contains(name))
        .ToListAsync();
    // NO SaveChangesAsync() porque solo lee
}
```

### 🎯 Regla Simple:
- **Operaciones de LECTURA** (GET, EXISTS, SEARCH) → ❌ NO necesitan `SaveChangesAsync()`
- **Operaciones de ESCRITURA** (CREATE, UPDATE, DELETE) → ✅ SÍ necesitan `SaveChangesAsync()`

### ✅ Checkpoint:
```bash
dotnet build
```

---

# 📝 EJERCICIO 6: Crear IProductService (Interfaz)

## ¿Qué es?
La **interfaz del Service** define la lógica de negocio.
En Spring Boot sería una interfaz para tu `@Service`.

## 📍 Ubicación
`Services/IProductService.cs`

## ✍️ Tu Tarea
Crea `IProductService.cs`:

### Métodos que debe declarar (similar al Repository pero con Product, no ProductEntity):
1. `Task<IEnumerable<Product>> GetAllProductsAsync()`
2. `Task<Product> GetProductByIdAsync(int id)`
3. `Task<Product> CreateProductAsync(Product product)`
4. `Task<Product> UpdateProductAsync(int id, Product product)`
5. `Task<bool> DeleteProductAsync(int id)`
6. `Task<IEnumerable<Product>> SearchProductsByNameAsync(string name)`

### Estructura básica:
```csharp
using System.Collections.Generic;
using System.Threading.Tasks;
using LearningDotNet.Models;

namespace LearningDotNet.Services
{
    public interface IProductService
    {
        // Aquí van las firmas de los métodos
    }
}
```

### 💡 Diferencia Service vs Repository:
- **Repository**: trabaja con `ProductEntity` (base de datos)
- **Service**: trabaja con `Product` (DTOs de la API)
- El Service convierte entre Entity y DTO

### ✅ Checkpoint:
```bash
dotnet build
```

---

# 📝 EJERCICIO 7: Crear ProductService (Implementación)

## ¿Qué es?
La **implementación del Service** contiene la lógica de negocio.
En Spring Boot sería tu clase con `@Service`.

## 📍 Ubicación
`Services/ProductService.cs`

## ✍️ Tu Tarea
Crea `ProductService.cs` que implemente `IProductService`:

### Debe:
1. Implementar `IProductService`
2. Recibir `IProductRepository` por inyección
3. Implementar todos los métodos
4. **Convertir entre ProductEntity y Product**

### Estructura básica:
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LearningDotNet.Entities;
using LearningDotNet.Models;
using LearningDotNet.Repositories;

namespace LearningDotNet.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;

        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            var entities = await _repository.GetAllAsync();
            // Convierte entities a DTOs usando LINQ
            return entities.Select(e => MapToDto(e));
        }

        // Implementa los demás métodos...

        // Métodos privados de mapeo
        private Product MapToDto(ProductEntity entity)
        {
            return new Product
            {
                Id = entity.Id,
                Name = entity.Name,
                // ... mapea todas las propiedades
            };
        }

        private ProductEntity MapToEntity(Product dto)
        {
            return new ProductEntity
            {
                // ... mapea todas las propiedades
            };
        }
    }
}
```

### 💡 Aquí también puedes agregar:
- Validaciones de negocio
- Logging
- Excepciones personalizadas

### ✅ Checkpoint:
```bash
dotnet build
```

---

# 📝 EJERCICIO 8: Crear ProductsController

## ¿Qué es?
El **Controller** maneja las peticiones HTTP.
En Spring Boot sería tu `@RestController`.

## 📍 Ubicación
`Controllers/ProductsController.cs`

## ✍️ Tu Tarea
Crea `ProductsController.cs`:

### Debe tener estos endpoints:
1. `GET /api/products` - GetAll
2. `GET /api/products/{id}` - GetById
3. `POST /api/products` - Create
4. `PUT /api/products/{id}` - Update
5. `DELETE /api/products/{id}` - Delete
6. `GET /api/products/search?name=...` - Search

### Estructura básica:
```csharp
using System.Collections.Generic;
using System.Threading.Tasks;
using LearningDotNet.Models;
using LearningDotNet.Services;
using Microsoft.AspNetCore.Mvc;

namespace LearningDotNet.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetAll()
        {
            var products = await _productService.GetAllProductsAsync();
            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetById(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null)
            {
                return NotFound(new { message = $"Producto {id} no encontrado" });
            }
            return Ok(product);
        }

        // Implementa los demás endpoints...
    }
}
```

### 💡 Métodos útiles:
- `Ok(data)` - retorna 200
- `NotFound()` - retorna 404
- `CreatedAtAction(nameof(GetById), new { id }, product)` - retorna 201
- `NoContent()` - retorna 204
- `BadRequest()` - retorna 400

### ✅ Checkpoint:
```bash
dotnet build
```

---

# 📝 EJERCICIO 9: Registrar Servicios en Startup.cs

## ¿Qué es?
Aquí registras las dependencias para la inyección.
En Spring Boot sería como `@Component`, `@Service`, etc.

## 📍 Ubicación
`Startup.cs`

## ✍️ Tu Tarea
Edita el método `ConfigureServices` en `Startup.cs`:

### Agrega estas líneas:
```csharp
public void ConfigureServices(IServiceCollection services)
{
    services.AddControllers();

    // Registrar DbContext con base de datos en memoria (para empezar)
    services.AddDbContext<AppDbContext>(options =>
        options.UseInMemoryDatabase("ProductsDb"));

    // Registrar Repository
    services.AddScoped<IProductRepository, ProductRepository>();

    // Registrar Service
    services.AddScoped<IProductService, ProductService>();
}
```

### 💡 Nota:
- `AddScoped` = una instancia por petición HTTP (como `@Service` en Spring)
- `AddSingleton` = una instancia para toda la app
- `AddTransient` = una nueva instancia cada vez

### ✅ Checkpoint:
```bash
dotnet build
```

---

# 📝 EJERCICIO 10: Instalar paquetes necesarios

## ✍️ Tu Tarea
Ejecuta estos comandos:

```bash
# Entity Framework Core
dotnet add package Microsoft.EntityFrameworkCore

# Base de datos en memoria (para empezar sin SQL Server)
dotnet add package Microsoft.EntityFrameworkCore.InMemory

# Herramientas de EF Core (para migraciones futuras)
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet add package Microsoft.EntityFrameworkCore.Tools
```

### ✅ Checkpoint:
```bash
dotnet restore
dotnet build
```

---

# 📝 EJERCICIO 11: Probar la API

## ✍️ Tu Tarea
1. **Ejecuta la aplicación:**
```bash
dotnet run
```

2. **Prueba con PowerShell:**
```powershell
# GET - Listar todos (al inicio estará vacío)
Invoke-RestMethod -Uri "http://localhost:5000/api/products" -Method Get

# POST - Crear un producto
$body = @{
    name = "Laptop"
    description = "Laptop gaming"
    price = 1299.99
    isAvailable = $true
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5000/api/products" -Method Post -Body $body -ContentType "application/json"

# GET - Listar de nuevo (debería aparecer el producto)
Invoke-RestMethod -Uri "http://localhost:5000/api/products" -Method Get
```

### ✅ Si funciona:
¡Felicidades! Has creado una API REST completa con arquitectura en capas.

---

# 🎉 ¡LO LOGRASTE!

Has creado:
✅ Modelo (DTO)
✅ Entidad
✅ DbContext
✅ Repository (interfaz + implementación)
✅ Service (interfaz + implementación)
✅ Controller
✅ Inyección de dependencias

## 🚀 Próximos Pasos (después de completar todo):

1. **Cambiar a base de datos real** (SQL Server o SQLite)
2. **Agregar migraciones** con `dotnet ef`
3. **Implementar AutoMapper** para mapeos automáticos
4. **Agregar Swagger** para documentación
5. **Implementar testing** con xUnit

---

## 💬 ¿Necesitas ayuda?

Si te atascas en algún ejercicio:
1. Revisa los comentarios y pistas
2. Mira el archivo `ARQUITECTURA.md` para entender el flujo
3. Compara con Spring Boot - los conceptos son los mismos

**¡A escribir código! 💻✨**

