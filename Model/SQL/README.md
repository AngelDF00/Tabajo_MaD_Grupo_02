# Base de datos de la primera iteración

Este directorio contiene el esquema común confirmado para los tres bloques del modelo y datos ficticios para una demostración.

## Ejecutar en SQL Server Express

Con la instancia local `SQLEXPRESS` instalada e iniciada, abre PowerShell desde la raíz del repositorio.

```powershell
sqlcmd -S "localhost\SQLEXPRESS" -E -C -b -i Model\SQL\SqlServerCreateDatabase.sql
sqlcmd -S "localhost\SQLEXPRESS" -E -C -b -d MAD -i Model\SQL\SqlServerCreateTables.sql
sqlcmd -S "localhost\SQLEXPRESS" -E -C -b -d MAD -f i:65001 -i Model\SQL\SqlServerInsertDemoData.sql
sqlcmd -S "localhost\SQLEXPRESS" -E -C -b -i Test\Scripts\SqlServerCreateTables.Test.sql
```

La opción `-C` permite que `sqlcmd` confíe en el certificado de la instancia local. Los scripts no borran datos existentes y pueden ejecutarse de nuevo. El script de datos de demostración está guardado en UTF-8 sin BOM: `-f i:65001` indica a `sqlcmd` que lo lea como UTF-8. Sin esa opción, las tildes y la ñ pueden quedar mal almacenadas en la base. Si ya ocurrió, ejecuta una vez `sqlcmd -S "localhost\SQLEXPRESS" -E -C -b -d MAD -i Model\SQL\SqlServerRepairDemoDataEncoding.sql`; solo actualiza las filas de demostración cuyo texto coincida exactamente con el valor mal codificado. El script de pruebas usa `:r`, una directiva de `sqlcmd`; en SSMS hay que activar el modo SQLCMD y resolver la ruta desde la raíz del repositorio. La base de pruebas se llama `PracticaMAD_Grupo02_Test` y queda vacía para que cada prueba cree y limpie sus propios datos. `Test/App.config` apunta solo a esa base mediante autenticación integrada de Windows; no se guardan contraseñas de SQL Server.

## Tablas y responsables de revisión

| Tabla | Claves y relaciones | Revisar con |
| --- | --- | --- |
| `Usuario` | `UsuarioId` PK; `Login` único; `HashContrasena`, nombre, apellidos, correo, idioma y país | Ángel |
| `Categoria` | `CategoriaId` PK; nombre | Diego |
| `Producto` | `ProductoId` PK; FK a vendedor `Usuario` y a `Categoria`; nombre y fecha de alta | Diego y Marcos |
| `Comentario` | `ComentarioId` PK; FK a producto y autor; texto, fecha, `EnRevision` | Diego |
| `Reporte` | `ReporteId` PK; FK a comentario y autor; motivo, fecha; único `(ComentarioId, AutorId)` | Diego y Marcos |
| `Valoracion` | `ValoracionId` PK; FK a producto y autor; voto 1–5, comentario opcional y fecha | Marcos |

Todos los identificadores son `BIGINT IDENTITY`. Las fechas se guardan en UTC con `DATETIME2(3)`. Las claves externas no tienen borrado en cascada. El vendedor valorado se obtiene de `Valoracion.ProductoId -> Producto.VendedorId`: no hay un segundo `VendedorId` en `Valoracion`. La media y el total de votos se calculan al consultar. La restricción `UNIQUE (ProductoId, AutorId)` permite una sola valoración de cada usuario por producto.

## Detalles de implementación por concretar

- El SQL de demostración usa PBKDF2-SHA256 con 100 000 iteraciones, sal aleatoria y contraseña pública `Demo1234!` para tres cuentas ficticias (`demo_angel`, `demo_diego`, `demo_marcos`). El futuro servicio de autenticación debe usar el mismo formato o regenerar estos hashes con el formato elegido. Las direcciones `example.invalid` no pertenecen a usuarios reales.
- El servicio de reportes deberá cambiar `Comentario.EnRevision` en la misma transacción en la que crea el reporte y bloquear la edición de un comentario en revisión. El valor numérico del umbral no figura todavía en el repositorio; hay que registrarlo antes de implementar ese servicio. También hay que concretar si el autor puede eliminarlo cuando está en revisión.
- El esquema permite categorías con el mismo nombre porque el enunciado no exige unicidad. El script de demostración evita añadir otra categoría con el mismo nombre.
- El modelo de Entity Framework 6 se genera desde la base de datos en `Model/EntityModel/MarketplaceModel.edmx`. Sus clases y contexto se generan con las plantillas `.tt`; no deben editarse a mano. Tras cambiar el esquema SQL, se actualiza el modelo desde la base de datos en el diseñador de Visual Studio y se vuelven a ejecutar las plantillas. `Model/App.config` documenta la conexión de desarrollo a `MAD`; la aplicación que consuma la biblioteca debe incluir esa conexión en su propio archivo de configuración. `Test/App.config` conecta las pruebas con la base separada `PracticaMAD_Grupo02_Test`.
- Al implementar los servicios, hay que fijar la semántica de la búsqueda y la paginación.

Los datos de demostración son solo ejemplos de catálogo, comentarios, un reporte y dos valoraciones. La base de pruebas se deja sin esos datos para que las pruebas de integración sean independientes.

## Relación con las notas de `Practica.txt`

- El comentario tiene dos estados: `EnRevision = 0` corresponde a Activo y `EnRevision = 1` a En revisión. La aplicación debe mostrar el estado En revisión e impedir la modificación cuando se alcance el umbral acordado. No se añade un estado Oculto porque el enunciado indica que ocultar comentarios reportados queda fuera del alcance obligatorio.
- Los `login` que se muestran se obtienen uniendo las claves externas con `Usuario`. No se copian en `Comentario`, `Reporte` o `Valoracion`, porque podrían quedar desactualizados si cambian los datos del usuario.
- `Reporte` relaciona al autor del reporte con el comentario. El vendedor se obtiene mediante `Reporte -> Comentario -> Producto -> Usuario`. No se necesita un `VendedorId` adicional.
- La media de valoraciones es un dato calculado a partir de los votos de los productos del vendedor. No se guarda en una columna ni hace falta como entidad del diagrama E-R. El servicio debe obtenerla junto con el número total de votos.
- La búsqueda por palabra clave sin distinguir mayúsculas se implementará en el servicio de productos. La redirección al formulario de acceso, el cierre de sesión y la opción de recordar la contraseña corresponden a la Web de la segunda iteración; no requieren columnas nuevas en este esquema.
