# MaD Marketplace · Arquitectura, cuentas e instalación

## Arquitectura global

| Proyecto | Responsabilidad |
| --- | --- |
| `Web` | Páginas ASP.NET Web Forms, validación de formularios, navegación y sesión. `Site.Master` agrupa la cabecera y la nube de etiquetas. Los textos de interfaz se leen de `App_GlobalResources`. |
| `Model` | Servicios de usuarios, productos, comentarios, reportes, valoraciones y etiquetas. Los DAO encapsulan las consultas. Entity Framework 6 mapea las entidades del EDMX a SQL Server. |
| `Test` | Pruebas de integración que llaman a los servicios sobre una base separada. Cada escenario prepara sus propios datos. |

En cada petición web, `Global.asax.cs` proporciona un contexto de Entity Framework a través de Ninject. Las páginas dependen de interfaces de servicio y el contenedor elige la implementación. La consulta del catálogo y la información asociada están abiertas. Las acciones de escritura y las páginas de perfil personal requieren una identidad autenticada.

El selector Español / English fija la cultura de la petición y la recuerda en una cookie. La página de error interno usa los mismos recursos y puede mostrarse si SQLEXPRESS está caído, porque se renderiza sin consultar el catálogo.

## Cuentas y sesión

El alta normal valida el perfil y guarda un seudónimo único. La contraseña se deriva con PBKDF2-SHA256, sal aleatoria y 100 000 iteraciones. El acceso comprueba el hash y emite una cookie de autenticación con el identificador local del usuario. La opción **Recuérdame** hace persistente la cookie. Al cerrar sesión, se elimina la autenticación y se abandona la sesión de ASP.NET.

Cuando un visitante solicita una acción privada, Forms Authentication lo envía a Acceso e incluye el destino original. Acceso conserva ese destino aunque el visitante tenga que pasar primero por Registro. Después de identificarse, Forms Authentication gestiona el retorno. El acceso con contraseña y con Google usa el mismo identificador local.

## Autenticación con Google

1. Registro y Acceso generan un valor aleatorio de un solo uso, el `nonce`, y lo conservan en la sesión. Google Identity Services recibe ese valor al inicializar el botón.
2. Tras elegir cuenta, el navegador recibe de Google un token de identidad de OpenID Connect y lo envía al formulario de MaD. El servidor usa la biblioteca de Google para comprobar la firma, el emisor, la audiencia y los tiempos de validez. Compara el `nonce` con el de la sesión, lo consume y exige un correo marcado como verificado.
3. En un alta nueva, MaD conserva la identidad validada temporalmente en sesión, precarga los datos disponibles y solicita un seudónimo propio. Guarda `sub` como `GoogleSubject` con un índice único y deja sin valor la contraseña local. Tras el alta vuelve a Acceso con el mensaje de éxito.
4. En accesos posteriores, MaD busca al usuario por `sub` y abre su sesión local. Si el correo ya corresponde a otra cuenta, el alta se rechaza. El perfil de una cuenta sin contraseña local oculta la acción para cambiarla.

El cliente web necesita los orígenes permitidos en Google Auth Platform y su ID público en `GoogleClientId`. [Configuración oficial de Google](https://developers.google.com/identity/gsi/web/guides/get-google-api-clientid) · [Validación de tokens de identidad](https://developers.google.com/identity/gsi/web/guides/verify-google-id-token)

### Comprobación manual

Se inició la prueba en **Inicio**. Desde **Acceder** se abrió **Registrarse** y se completó el alta con Google. MaD creó la cuenta y volvió a **Acceso**. Allí se seleccionó **Acceder con Google** con la misma cuenta y se comprobó que la sesión se abrió correctamente.

Para repetir la prueba en la defensa, el origen autorizado en Google Auth Platform debe coincidir con el esquema, el host y el puerto de la dirección que muestra IIS Express en el navegador. El recorrido comienza en la página `Inicio.aspx`.

## Compilación e instalación

Restaura NuGet y compila `MAD-Template.sln` en Visual Studio con .NET Framework 4.8. Los tres proyectos se compilan en `Debug` y `Release`. Prepara la instancia `SQLEXPRESS` y ejecuta los scripts del [README](../README.md) en orden. Arranca `Web` con IIS Express y ejecuta las pruebas desde Visual Studio contra la base separada.

## Problemas conocidos

- El reloj del equipo debe estar sincronizado para validar las fechas del token de Google. Si aparece `JWT is not yet valid`, comprueba la hora de Windows y vuelve a iniciar el flujo.
- La vinculación de Google a un usuario local preexistente queda fuera del flujo actual. La coincidencia de correo por sí sola no concede acceso a esa cuenta.
- Falta la opción de eliminar comentarios propios desde la web.
