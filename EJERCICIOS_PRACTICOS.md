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

---

# 🧪 EJERCICIOS DE PRUEBA - Probando tu API

Ahora que tienes la API funcionando, vamos a probarla. Asegúrate de que la aplicación esté corriendo:

```bash
dotnet run
```

## Ejercicio A: Crear productos (POST)

```powershell
# Crear un producto básico
$body = @{
    name = "Laptop Gaming"
    description = "Laptop con RTX 4080"
    price = 1599.99
    isAvailable = $true
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5000/api/products" -Method Post -Body $body -ContentType "application/json"
```

```powershell
# Crear otro producto
$body = @{
    name = "Mouse Inalambrico"
    description = "Mouse ergonomico bluetooth"
    price = 49.99
    isAvailable = $true
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5000/api/products" -Method Post -Body $body -ContentType "application/json"
```

```powershell
# Crear un tercero
$body = @{
    name = "Teclado Mecanico"
    description = "Teclado RGB switches Cherry MX"
    price = 129.99
    isAvailable = $false
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5000/api/products" -Method Post -Body $body -ContentType "application/json"
```

---

## Ejercicio B: Listar productos (GET)

```powershell
# Ver todos los productos
Invoke-RestMethod -Uri "http://localhost:5000/api/products" -Method Get
```

```powershell
# Ver un producto específico por ID
Invoke-RestMethod -Uri "http://localhost:5000/api/products/1" -Method Get
```

```powershell
# Intentar ver un producto que no existe (debería dar 404)
Invoke-RestMethod -Uri "http://localhost:5000/api/products/999" -Method Get
```

---

## Ejercicio C: Buscar productos (GET con query)

```powershell
# Buscar productos por nombre
Invoke-RestMethod -Uri "http://localhost:5000/api/products/search?name=Mouse" -Method Get
```

```powershell
# Buscar con otro término
Invoke-RestMethod -Uri "http://localhost:5000/api/products/search?name=Laptop" -Method Get
```

---

## Ejercicio D: Actualización PARCIAL (PUT)

Esta es la funcionalidad nueva. Puedes actualizar SOLO las propiedades que quieras, las demás mantienen su valor anterior.

```powershell
# Actualizar SOLO el precio del producto 1
$body = @{
    price = 1399.99
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5000/api/products/1" -Method Put -Body $body -ContentType "application/json"
```

```powershell
# Actualizar SOLO el nombre y descripción
$body = @{
    name = "Laptop Gaming PRO"
    description = "Laptop gaming con RTX 4090"
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5000/api/products/1" -Method Put -Body $body -ContentType "application/json"
```

```powershell
# Actualizar SOLO la disponibilidad
$body = @{
    isAvailable = $false
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5000/api/products/2" -Method Put -Body $body -ContentType "application/json"
```

```powershell
# Verificar que los cambios se aplicaron
Invoke-RestMethod -Uri "http://localhost:5000/api/products/1" -Method Get
```

### ¿Cómo funciona la actualización parcial?

El modelo `UpdateProductRequest` tiene propiedades **nullables**:
```csharp
public class UpdateProductRequest
{
    public string? Name { get; set; }        // null = no cambiar
    public string? Description { get; set; } // null = no cambiar
    public decimal? Price { get; set; }      // null = no cambiar
    public bool? IsAvailable { get; set; }   // null = no cambiar
}
```

En el Service se hace un **merge**:
```csharp
if (request.Name != null) existing.Name = request.Name;
if (request.Price.HasValue) existing.Price = request.Price.Value;
// Solo actualiza lo que viene con valor
```

---

## Ejercicio E: Eliminar productos (DELETE)

```powershell
# Eliminar un producto
Invoke-RestMethod -Uri "http://localhost:5000/api/products/3" -Method Delete
```

```powershell
# Verificar que se eliminó
Invoke-RestMethod -Uri "http://localhost:5000/api/products" -Method Get
```

```powershell
# Intentar eliminar uno que no existe (debería dar 404)
Invoke-RestMethod -Uri "http://localhost:5000/api/products/999" -Method Delete
```

---

## Ejercicio F: Probar validaciones

```powershell
# Nombre muy corto (mínimo 3 caracteres) - debería fallar
$body = @{
    name = "AB"
    price = 10
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5000/api/products" -Method Post -Body $body -ContentType "application/json"
```

```powershell
# Precio negativo - debería fallar
$body = @{
    name = "Producto Test"
    price = -50
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5000/api/products" -Method Post -Body $body -ContentType "application/json"
```

```powershell
# Sin nombre (campo requerido) - debería fallar
$body = @{
    price = 100
    isAvailable = $true
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5000/api/products" -Method Post -Body $body -ContentType "application/json"
```

---

# 📊 Resumen de Endpoints

| Método | URL | Descripción |
|--------|-----|-------------|
| GET | `/api/products` | Listar todos |
| GET | `/api/products/{id}` | Obtener por ID |
| GET | `/api/products/search?name=X` | Buscar por nombre |
| POST | `/api/products` | Crear nuevo |
| PUT | `/api/products/{id}` | Actualizar (parcial) |
| DELETE | `/api/products/{id}` | Eliminar |

---

---

# 📚 EJERCICIOS DE APRENDIZAJE - Conceptos de C#/.NET

---

## 🔷 PARTE 1: LINQ (Language Integrated Query)

LINQ es como los Streams de Java pero integrado en el lenguaje.

### Ejercicio L1: Métodos básicos de LINQ

Añade estos métodos a tu `IProductRepository` y `ProductRepository`:

```csharp
// En IProductRepository.cs añadir:
Task<IEnumerable<ProductEntity>> GetAvailableProductsAsync();
Task<IEnumerable<ProductEntity>> GetProductsByPriceRangeAsync(decimal min, decimal max);
Task<ProductEntity> GetMostExpensiveProductAsync();
Task<decimal> GetAveragePriceAsync();
Task<int> CountAvailableProductsAsync();
```

**Tu tarea**: Implementar en `ProductRepository.cs` usando LINQ:

```csharp
// Productos disponibles
public async Task<IEnumerable<ProductEntity>> GetAvailableProductsAsync()
{
    return await _context.Products
        .Where(p => p.IsAvailable)  // Filtrar
        .ToListAsync();
}

// Por rango de precio
public async Task<IEnumerable<ProductEntity>> GetProductsByPriceRangeAsync(decimal min, decimal max)
{
    return await _context.Products
        .Where(p => p.Price >= min && p.Price <= max)
        .OrderBy(p => p.Price)  // Ordenar ascendente
        .ToListAsync();
}

// El más caro
public async Task<ProductEntity> GetMostExpensiveProductAsync()
{
    return await _context.Products
        .OrderByDescending(p => p.Price)  // Ordenar descendente
        .FirstOrDefaultAsync();
}

// Precio promedio
public async Task<decimal> GetAveragePriceAsync()
{
    return await _context.Products
        .AverageAsync(p => p.Price);
}

// Contar disponibles
public async Task<int> CountAvailableProductsAsync()
{
    return await _context.Products
        .CountAsync(p => p.IsAvailable);
}
```

### Ejercicio L2: LINQ avanzado - Select y proyecciones

Crea un DTO para resumen de producto:

```csharp
// Models/ProductSummary.cs
public class ProductSummary
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public string Status { get; set; }  // "Disponible" o "Agotado"
}
```

Implementa en el Repository:

```csharp
public async Task<IEnumerable<ProductSummary>> GetProductSummariesAsync()
{
    return await _context.Products
        .Select(p => new ProductSummary
        {
            Id = p.Id,
            Name = p.Name,
            Price = p.Price,
            Status = p.IsAvailable ? "Disponible" : "Agotado"
        })
        .ToListAsync();
}
```

### Ejercicio L3: LINQ - GroupBy

```csharp
// Agrupar productos por disponibilidad y contar
public async Task<Dictionary<bool, int>> GetProductCountByAvailabilityAsync()
{
    return await _context.Products
        .GroupBy(p => p.IsAvailable)
        .ToDictionaryAsync(
            g => g.Key,           // La clave: true/false
            g => g.Count()        // El valor: cantidad
        );
}
```

### 📋 Referencia rápida LINQ vs Java Streams

| LINQ (C#) | Java Streams | Descripción |
|-----------|--------------|-------------|
| `.Where(x => ...)` | `.filter(x -> ...)` | Filtrar |
| `.Select(x => ...)` | `.map(x -> ...)` | Transformar |
| `.OrderBy(x => ...)` | `.sorted(...)` | Ordenar asc |
| `.OrderByDescending()` | `.sorted(reversed())` | Ordenar desc |
| `.First()` | `.findFirst().get()` | Primer elemento |
| `.FirstOrDefault()` | `.findFirst().orElse(null)` | Primero o null |
| `.Any(x => ...)` | `.anyMatch(x -> ...)` | Existe alguno |
| `.All(x => ...)` | `.allMatch(x -> ...)` | Todos cumplen |
| `.Count()` | `.count()` | Contar |
| `.Sum(x => ...)` | `.mapToInt().sum()` | Sumar |
| `.Average(x => ...)` | `.mapToDouble().average()` | Promedio |
| `.GroupBy(x => ...)` | `.collect(groupingBy(...))` | Agrupar |
| `.Take(n)` | `.limit(n)` | Tomar n elementos |
| `.Skip(n)` | `.skip(n)` | Saltar n elementos |
| `.Distinct()` | `.distinct()` | Únicos |
| `.ToList()` | `.collect(toList())` | Convertir a lista |

---

## 🔷 PARTE 2: ASYNC/AWAIT

### Ejercicio A1: Entendiendo async/await

```csharp
// SÍNCRONO (bloquea el hilo)
public Product GetProduct(int id)
{
    var entity = _context.Products.Find(id);  // Espera bloqueando
    return MapToDto(entity);
}

// ASÍNCRONO (no bloquea)
public async Task<Product> GetProductAsync(int id)
{
    var entity = await _context.Products.FindAsync(id);  // Espera sin bloquear
    return MapToDto(entity);
}
```

### Ejercicio A2: Ejecutar tareas en paralelo

Crea un servicio de estadísticas:

```csharp
// Services/IStatisticsService.cs
public interface IStatisticsService
{
    Task<ProductStatistics> GetStatisticsAsync();
}

// Models/ProductStatistics.cs
public class ProductStatistics
{
    public int TotalProducts { get; set; }
    public int AvailableProducts { get; set; }
    public decimal AveragePrice { get; set; }
    public decimal MaxPrice { get; set; }
    public decimal MinPrice { get; set; }
}
```

```csharp
// Services/StatisticsService.cs
public class StatisticsService : IStatisticsService
{
    private readonly AppDbContext _context;

    public StatisticsService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ProductStatistics> GetStatisticsAsync()
    {
        // Ejecutar todas las consultas EN PARALELO
        var totalTask = _context.Products.CountAsync();
        var availableTask = _context.Products.CountAsync(p => p.IsAvailable);
        var avgTask = _context.Products.AverageAsync(p => p.Price);
        var maxTask = _context.Products.MaxAsync(p => p.Price);
        var minTask = _context.Products.MinAsync(p => p.Price);

        // Esperar a que TODAS terminen
        await Task.WhenAll(totalTask, availableTask, avgTask, maxTask, minTask);

        return new ProductStatistics
        {
            TotalProducts = totalTask.Result,
            AvailableProducts = availableTask.Result,
            AveragePrice = avgTask.Result,
            MaxPrice = maxTask.Result,
            MinPrice = minTask.Result
        };
    }
}
```

Registra en `Startup.cs`:
```csharp
services.AddScoped<IStatisticsService, StatisticsService>();
```

Añade endpoint en el Controller:
```csharp
[HttpGet("statistics")]
public async Task<ActionResult<ProductStatistics>> GetStatistics()
{
    var stats = await _statisticsService.GetStatisticsAsync();
    return Ok(stats);
}
```

### Ejercicio A3: Timeout y cancelación

```csharp
// Con CancellationToken para poder cancelar operaciones largas
public async Task<IEnumerable<Product>> GetAllProductsAsync(CancellationToken cancellationToken = default)
{
    var entities = await _context.Products
        .ToListAsync(cancellationToken);  // Se puede cancelar
    return entities.Select(MapToDto);
}

// En el controller
[HttpGet]
public async Task<ActionResult<IEnumerable<Product>>> GetAll(CancellationToken cancellationToken)
{
    var products = await _productService.GetAllProductsAsync(cancellationToken);
    return Ok(products);
}
```

---

## 🔷 PARTE 3: PATRONES Y BUENAS PRÁCTICAS

### Ejercicio P1: Excepciones personalizadas

Crea excepciones específicas para tu dominio:

```csharp
// Exceptions/NotFoundException.cs
public class NotFoundException : Exception
{
    public NotFoundException(string entityName, object id)
        : base($"{entityName} con ID {id} no encontrado")
    {
        EntityName = entityName;
        EntityId = id;
    }

    public string EntityName { get; }
    public object EntityId { get; }
}

// Exceptions/ValidationException.cs
public class ValidationException : Exception
{
    public ValidationException(string message) : base(message) { }

    public ValidationException(IDictionary<string, string[]> errors)
        : base("Error de validación")
    {
        Errors = errors;
    }

    public IDictionary<string, string[]> Errors { get; }
}

// Exceptions/BusinessException.cs
public class BusinessException : Exception
{
    public BusinessException(string message) : base(message) { }
}
```

Úsalas en el Service:

```csharp
public async Task<Product> GetProductByIdAsync(int id)
{
    var entity = await _repository.GetByIdAsync(id);

    if (entity == null)
        throw new NotFoundException("Product", id);

    return MapToDto(entity);
}

public async Task<Product> UpdateProductAsync(int id, UpdateProductRequest request)
{
    var existing = await _repository.GetByIdAsync(id);

    if (existing == null)
        throw new NotFoundException("Product", id);

    if (request.Price.HasValue && request.Price.Value <= 0)
        throw new BusinessException("El precio debe ser mayor a 0");

    // ... resto del código
}
```

### Ejercicio P2: Middleware de manejo de errores

Crea un middleware global para manejar excepciones:

```csharp
// Middleware/ExceptionMiddleware.cs
using System.Net;
using System.Text.Json;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var (statusCode, message) = exception switch
        {
            NotFoundException => (HttpStatusCode.NotFound, exception.Message),
            ValidationException => (HttpStatusCode.BadRequest, exception.Message),
            BusinessException => (HttpStatusCode.BadRequest, exception.Message),
            _ => (HttpStatusCode.InternalServerError, "Error interno del servidor")
        };

        context.Response.StatusCode = (int)statusCode;

        var response = new
        {
            error = message,
            statusCode = (int)statusCode
        };

        return context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }
}
```

Registra en `Startup.cs` dentro del método `Configure`:
```csharp
public void Configure(IApplicationBuilder app)
{
    app.UseMiddleware<ExceptionMiddleware>();  // PRIMERO

    app.UseRouting();
    app.UseEndpoints(endpoints =>
    {
        endpoints.MapControllers();
    });
}
```

### Ejercicio P3: DTOs de Request/Response separados

Crea DTOs específicos para cada operación:

```csharp
// Models/CreateProductRequest.cs
public class CreateProductRequest
{
    [Required(ErrorMessage = "El nombre es requerido")]
    [StringLength(100, MinimumLength = 3)]
    public string Name { get; set; }

    [StringLength(500)]
    public string Description { get; set; }

    [Required]
    [Range(0.01, 999999.99)]
    public decimal Price { get; set; }

    public bool IsAvailable { get; set; } = true;
}

// Models/ProductResponse.cs
public class ProductResponse
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    public string FormattedPrice => $"${Price:N2}";  // Propiedad calculada
    public bool IsAvailable { get; set; }
    public string Status => IsAvailable ? "Disponible" : "Agotado";
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
```

### Ejercicio P4: Validaciones con FluentValidation

Instala el paquete:
```bash
dotnet add package FluentValidation.AspNetCore
```

Crea validadores:
```csharp
// Validators/CreateProductValidator.cs
using FluentValidation;

public class CreateProductValidator : AbstractValidator<CreateProductRequest>
{
    public CreateProductValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre es requerido")
            .Length(3, 100).WithMessage("El nombre debe tener entre 3 y 100 caracteres");

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("El precio debe ser mayor a 0")
            .LessThan(1000000).WithMessage("El precio es demasiado alto");

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("La descripción no puede exceder 500 caracteres");
    }
}
```

Registra en `Startup.cs`:
```csharp
services.AddControllers()
    .AddFluentValidation(fv =>
        fv.RegisterValidatorsFromAssemblyContaining<CreateProductValidator>());
```

---

## 🎯 RETOS ADICIONALES

1. **Paginación**: Implementa `GetProductsPagedAsync(int page, int pageSize)`
2. **Soft Delete**: En lugar de eliminar, marca `IsDeleted = true`
3. **Auditoría**: Añade `CreatedBy`, `UpdatedBy` a las entidades
4. **Cache**: Implementa cache en memoria para GetAll

---

## 🚀 Próximos Pasos:

1. **Cambiar a base de datos real** (SQL Server o SQLite)
2. **Agregar migraciones** con `dotnet ef`
3. **Implementar AutoMapper** para mapeos automáticos
4. **Agregar Swagger** para documentación
5. **Implementar testing** con xUnit

