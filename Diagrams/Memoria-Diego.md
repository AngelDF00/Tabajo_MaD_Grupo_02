# Memoria individual · Productos y comentarios

## 1. Arquitectura global

Mi trabajo se distribuye principalmente en los proyectos `Model` y `Web`:

| Proyecto / paquete | Responsabilidad en mi parte |
| --- | --- |
| `Model.EntityModel` | Contiene las entidades persistentes `Producto` y `Comentario`, así como sus relaciones con categoría, vendedor, usuario autor, reportes y etiquetas. |
| `Model.SERVICES.ProductoService` | Expone la búsqueda paginada de productos y la consulta de un producto por identificador. |
| `Model.SERVICES.ComentarioService` | Expone la creación, modificación, eliminación y consulta paginada de comentarios. |
| `Model.DAO.ProductoDao` | Traduce la búsqueda por palabra clave a consultas sobre Entity Framework. |
| `Model.DAO.ComentarioDao` | Realiza la consulta paginada de comentarios ordenada por fecha y delega en el DAO genérico las operaciones básicas de persistencia. |
| `Web.Pages.Productos` | Contiene la página de búsqueda y la presentación paginada de sus resultados. |
| `Web.Pages.Comentarios` | Contiene las páginas para crear, visualizar, editar y eliminar comentarios de un producto. |

Las páginas Web no acceden directamente a `DbContext`. Reciben por inyección de dependencias las interfaces `IProductoService` e `IComentarioService`; estas interfaces ejecutan la lógica de negocio y utilizan los correspondientes DAO. La arquitectura conserva así la separación entre interfaz gráfica, servicios y persistencia.

## 2. Modelo

### 2.1. Clases persistentes

`Producto` representa un artículo publicado en el catálogo. Sus atributos principales son el identificador, el nombre, la fecha de alta, el identificador del vendedor y el identificador de la categoría. La entidad se relaciona con `Categoria`, `Usuario`, `Comentario` y `Valoracion`.

`Comentario` representa una opinión escrita por un usuario sobre un producto. Contiene el identificador, el texto, la fecha de creación, el identificador del autor y del producto, y el indicador `EnRevision`. Se relaciona con `Usuario`, `Producto`, `Reporte` y `Etiqueta`.

```mermaid
classDiagram
    direction LR

    class Producto {
        +long ProductoId
        +string Nombre
        +DateTime FechaAlta
        +long VendedorId
        +long CategoriaId
    }

    class Comentario {
        +long ComentarioId
        +long ProductoId
        +long AutorId
        +string Texto
        +DateTime FechaCreacion
        +bool EnRevision
    }

    class Categoria {
        +long CategoriaId
        +string Nombre
    }

    class Usuario {
        +long UsuarioId
        +string Login
    }

    class Reporte
    class Etiqueta

    Producto "*" --> "1" Categoria : pertenece a
    Producto "*" --> "1" Usuario : ofrecido por
    Producto "1" *-- "*" Comentario : contiene
    Comentario "*" --> "1" Usuario : escrito por
    Comentario "1" *-- "*" Reporte : puede tener
    Comentario "*" --> "*" Etiqueta : puede tener
```

La relación entre `Comentario` y `Producto` impide que un comentario quede asociado a un producto inexistente. El campo `EnRevision` permite que un comentario moderado colectivamente deje de poder modificarse.

### 2.2. Interfaces de los servicios

Los casos de uso se han agrupado según la entidad que gestionan. `IProductoService` ofrece las operaciones que necesita el catálogo y `IComentarioService` reúne las operaciones sobre comentarios. Los DTO permiten devolver a la capa Web solamente la información necesaria y no exponen toda la entidad persistente.

```mermaid
classDiagram
    direction LR

    class IProductoService {
        <<interface>>
        +FindProductosByKeyword(keyword : string, page : int, count : int) Block~ProductoDto~
        +FindById(productoId : long) Producto
    }

    class ProductoDto {
        +long ProductoId
        +string Nombre
        +string CategoriaNombre
        +DateTime FechaAlta
        +long VendedorId
        +string SeudonimoVendedor
        +bool TieneComentarios
    }

    class IComentarioService {
        <<interface>>
        +CreateComentario(userId : long, productoId : long, texto : string, nombresEtiquetas : List~string~) long
        +DeleteComentario(userId : long, comentarioId : long) void
        +UpdateComentario(userId : long, nuevoTexto : string, comentarioId : long, nombresEtiquetas : List~string~) void
        +FindComentariosByProducto(productoId : long, page : int, count : int) Block~ComentarioDto~
        +find(comentarioId : long) ComentarioDto
    }

    class ComentarioDto {
        +long ComentarioId
        +string NombreAutor
        +long AutorId
        +DateTime FechaCreacion
        +string Texto
        +bool enRevision
    }

    IProductoService ..> ProductoDto
    IComentarioService ..> ComentarioDto
```

Los métodos de servicio documentan las excepciones relevantes: comentario inexistente, falta de autorización, intento de vender o comentar el propio producto, comentario en revisión, errores de Entity Framework y restricciones de base de datos.

### 2.3. Diseño de un DAO

Como ejemplo representativo se muestra `ComentarioDaoEntityFramework`. Extiende el DAO genérico `GenericDaoEntityFramework<Comentario, long>` e implementa la operación específica que recupera los comentarios de un producto por fecha descendente.

```mermaid
classDiagram
    direction LR

    class IGenericDao~T, TId~ {
        <<interface>>
        +Create(element : T) TId
        +Find(id : TId) T
        +Update(element : T) void
        +Remove(id : TId) void
    }

    class IComentarioDao {
        <<interface>>
        +FindByProductoIdOrderByFechaCreacionDesc(productoId : long, startIndex : int, count : int) List~Comentario~
    }

    class GenericDaoEntityFramework~Comentario, long~
    class ComentarioDaoEntityFramework

    IComentarioDao --|> IGenericDao~Comentario, long~
    ComentarioDaoEntityFramework --|> GenericDaoEntityFramework~Comentario, long~
    ComentarioDaoEntityFramework ..|> IComentarioDao
```

El método específico aplica el filtro por `ProductoId`, ordena por `FechaCreacion` descendente y desempata por `ComentarioId` para evitar ambigüedad. Después aplica `Skip(startIndex).Take(count)`, de modo que el servicio puede devolver una página y calcular si existe una siguiente página.

La arquitectura de `ProductoDaoEntityFramework` es similar. A diferencia del DAO de comentarios, su operación específica utiliza el nombre del producto como filtro y aplica paginación sobre los resultados ordenados por fecha de alta descendente.

### 2.4. Diseño de un servicio del modelo

La implementación representativa es `ComentarioService`. Mantiene referencias a `IComentarioDao`, `IEtiquetaDao` e `IProductoDao`. Esta composición permite comprobar el producto y su vendedor, persistir el comentario y sincronizar sus etiquetas.

La creación sigue las siguientes reglas:

1. Busca el producto.
2. Rechaza al vendedor si intenta comentar su propio producto.
3. Crea el comentario con fecha actual y `EnRevision=false`.
4. Persiste el comentario.
5. Normaliza y crea las etiquetas necesarias.
6. Devuelve el identificador generado.

La modificación exige que el usuario identificado coincida con `AutorId`, que el comentario no esté en revisión y que el texto sea válido. La eliminación también compara el usuario autenticado con el autor. La consulta transforma las entidades `Comentario` en `ComentarioDto` y ordena en el DAO por fecha descendente.

```mermaid
sequenceDiagram
    actor Comprador
    participant Pagina as Nuevo.aspx
    participant Servicio as ComentarioService
    participant ProductoDAO as IProductoDao
    participant ComentarioDAO as IComentarioDao
    participant EtiquetaDAO as IEtiquetaDao

    Comprador->>Pagina: Introduce texto y etiquetas
    Pagina->>Servicio: CreateComentario(userId, productoId, texto, etiquetas)
    Servicio->>ProductoDAO: Find(productoId)
    ProductoDAO-->>Servicio: Producto
    alt El usuario es el vendedor
        Servicio-->>Pagina: ComentarioProductoPropioException
        Pagina-->>Comprador: No puede comentar su propio producto
    else Usuario autorizado
        Servicio->>ComentarioDAO: Create(Comentario)
        ComentarioDAO-->>Servicio: ComentarioId
        loop Por cada etiqueta
            Servicio->>EtiquetaDAO: FindByName(nombre)
            alt La etiqueta no existe
                Servicio->>EtiquetaDAO: Create(Etiqueta)
            end
        end
        Servicio->>ComentarioDAO: Update(Comentario)
        Servicio-->>Pagina: comentarioId
        Pagina-->>Comprador: Confirmación y listado actualizado
    end
```

Las consultas paginadas solicitan `count + 1` elementos. Si recibe un elemento adicional, el servicio conoce que existe una página posterior y elimina ese elemento sobrante antes de crear el bloque de respuesta.

### 2.5. Pruebas de integración

Las pruebas de integración se encuentran en `Test/SERVICES/ProductoServiceTest.cs` y `Test/SERVICES/ComentarioServiceTest.cs`. Cada prueba usa una transacción que se revierte al final, evitando dejar datos permanentes en la base de pruebas.

Se verifican, entre otros, los siguientes casos:

- búsqueda de productos por palabra clave;
- consulta de un producto por identificador;
- creación de un comentario por un comprador;
- rechazo del comentario del vendedor sobre su propio producto;
- modificación realizada por el autor;
- rechazo de modificación por otro usuario;
- eliminación realizada por el autor;
- rechazo de eliminación por otro usuario;
- consulta paginada con el comentario más reciente primero.

## 3. Interfaz gráfica

La búsqueda es pública y está implementada en `Buscar.aspx`. Al enviar una palabra clave, la página guarda la página actual y la consulta en `ViewState`, solicita un bloque de productos a `IProductoService` y configura la cuadrícula. Los controles de página anterior y página siguiente se muestran únicamente cuando corresponden.

Cada resultado muestra nombre, categoría, fecha de alta y seudónimo del vendedor. El nombre del producto conduce a su detalle, el vendedor conduce a su perfil y los enlaces de comentarios dependen de que existan comentarios. El control para añadir un comentario se oculta cuando el usuario autenticado es el vendedor del producto.

```mermaid
sequenceDiagram
    actor Usuario
    participant Buscar as Buscar.aspx
    participant ProductoService as IProductoService
    participant ComentarioService as IComentarioService
    participant Nuevo as Nuevo.aspx

    Usuario->>Buscar: Escribe palabra clave y pulsa Buscar
    Buscar->>ProductoService: FindProductosByKeyword(keyword, 1, 3)
    ProductoService-->>Buscar: Block<ProductoDto>
    Buscar-->>Usuario: Resultados paginados

    alt Producto con comentarios
        Usuario->>Buscar: Pulsa Ver comentarios
        Buscar->>ComentarioService: FindComentariosByProducto(productoId, 1, 3)
        ComentarioService-->>Buscar: Block<ComentarioDto>
        Buscar-->>Usuario: Comentarios recientes primero
    end

    Usuario->>Nuevo: Pulsa Añadir comentario
    alt Usuario no autenticado
        Nuevo-->>Usuario: Redirección a Acceso
        Usuario->>Nuevo: Regresa tras autenticarse
    end
    Nuevo-->>Usuario: Formulario de comentario
```

La visualización de comentarios se realiza en `ComentariosProducto.aspx`. Comprueba el identificador recibido, obtiene el producto y presenta los comentarios paginados. Los controles de editar y eliminar solo son visibles para el autor del comentario y únicamente si el comentario no está en revisión. El servicio vuelve a comprobar la identidad del usuario en la eliminación y la modificación.

Para crear un comentario, `Nuevo.aspx` exige autenticación, valida el texto y recupera el identificador de usuario de `User.Identity.Name`. Permite seleccionar etiquetas existentes y escribir etiquetas nuevas, normalizadas por el servicio. Tras la creación devuelve al listado y muestra una confirmación. El vendedor no puede comentar su propio producto.

`Editar.aspx` carga el texto y las etiquetas actuales, permite seleccionarlas o deseleccionarlas y acepta etiquetas nuevas. `ComentarioService.UpdateComentario` sincroniza el conjunto final de etiquetas, impidiendo etiquetas duplicadas por nombre. Los errores se presentan como mensajes internacionales mediante `App_GlobalResources`, no como texto dentro de la lógica.

## 4. Compilación e instalación

Se utiliza .NET Framework 4.8, Visual Studio, IIS Express, SQL Server Express y los proyectos de la solución `MAD-Template.sln`.

1. Abrir la solución y restaurar los paquetes NuGet.
2. Crear las bases `MAD` y `PracticaMAD_Grupo02_Test` ejecutando los scripts indicados en el `README.md`, en el orden definido.
3. Compilar `MAD-Template.sln`.
4. Seleccionar `Web` como proyecto de inicio y ejecutarlo con IIS Express.
5. Ejecutar las pruebas de integración desde Visual Studio o mediante el procedimiento indicado en el proyecto `Test`.

## 5. Problemas conocidos

- La eliminación de comentarios no solicita confirmación antes de enviar la operación.
- Las operaciones web de eliminar y modificar dependen del identificador de usuario almacenado en la identidad Forms Authentication. Si la cookie contiene un identificador inválido o la autenticación expira, se intenta recuperar el recurso protegido o se muestra un error de carga.
- Si un comentario tiene reportes asociados, su eliminación puede quedar impedida por las restricciones de clave externa y genera la excepción documentada por la interfaz del servicio.
- La búsqueda conserva la palabra clave y la página en `ViewState`, por lo que su comportamiento al navegar hacia atrás o abrir una URL nueva depende de las variables de sesión de esa página.
