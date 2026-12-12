# MaD Marketplace · Grupo 02

Aplicación ASP.NET Web Forms para consultar un catálogo, comentar productos y valorar vendedores. La solución `MAD-Template.sln` contiene `Web`, `Model` y `Test`.

## Puesta en marcha

1. Abre la solución en Visual Studio con la carga de trabajo **Desarrollo de ASP.NET y web**, IIS Express y el paquete de destino de .NET Framework 4.8. Restaura los paquetes NuGet.
2. Inicia `localhost\SQLEXPRESS`. Desde la raíz del repositorio, ejecuta en este orden.

   ```powershell
   sqlcmd -S "localhost\SQLEXPRESS" -E -C -b -i Model\SQL\SqlServerCreateDatabase.sql
   sqlcmd -S "localhost\SQLEXPRESS" -E -C -b -d MAD -i Model\SQL\SqlServerCreateTables.sql
   sqlcmd -S "localhost\SQLEXPRESS" -E -C -b -d MAD -f i:65001 -i Model\SQL\SqlServerInsertDemoData.sql
   sqlcmd -S "localhost\SQLEXPRESS" -E -C -b -i Test\Scripts\SqlServerCreateTables.Test.sql
   ```

   La web usa `MAD` y las pruebas usan `PracticaMAD_Grupo02_Test`. En bases existentes, vuelve a ejecutar los scripts de tablas para aplicar los cambios del esquema, incluida `GoogleSubject`. La [guía de SQL](Model/SQL/README.md) explica también el modo SQLCMD en SSMS y la codificación de los datos de demostración.
3. Compila en `Debug` o `Release`. Selecciona `Web` como proyecto de inicio, ejecuta con IIS Express y abre `/Inicio.aspx` en el puerto asignado por Visual Studio.
4. Abre **Prueba → Ejecutar todas las pruebas** en Visual Studio. Ejecuta el script de pruebas desde la raíz para que su directiva `:r` encuentre el esquema.

La cuenta local de demostración `demo_angel` usa la contraseña pública de desarrollo `Demo1234!`.

## Registro y acceso con Google

1. En [Clientes de Google Auth Platform](https://console.cloud.google.com/auth/clients), crea un cliente de tipo **Aplicación web**. Si la consola limita el acceso a un público de prueba, comprueba los usuarios autorizados en la configuración del proyecto.
2. En **Orígenes autorizados de JavaScript**, añade `http://localhost` y el origen exacto de IIS Express, por ejemplo, `http://localhost:8082`. Usa el esquema y el puerto reales. La ventana de Google devuelve el resultado a JavaScript.
3. En `Web/web.config`, pon el ID público en el valor de `GoogleClientId`, dentro de `appSettings`. El flujo usa un token de identidad y funciona sin configurar un secreto de cliente. Con el valor vacío, los botones de Google quedan ocultos y se conserva el acceso local.
4. En **Registrarse**, verifica la cuenta Google y elige un seudónimo disponible. Al terminar, vuelve a **Acceso** con una confirmación. Allí puedes entrar con la cuenta de Google vinculada.

Consulta la [configuración de Google Identity Services](https://developers.google.com/identity/gsi/web/guides/get-google-api-clientid) y la [sección de cuentas e integración de la memoria](Diagrams/Memoria-Angel.md).

## Comprobaciones antes de la entrega

- Como visitante, abre la búsqueda, un producto, los comentarios, las valoraciones del vendedor y los comentarios de una etiqueta. Prueba que las acciones privadas pasan por Acceso y recuperan el destino.
- Prueba con contraseña y con Google. Comprueba también un alta nueva, el retorno a Acceso con aviso verde, la cancelación en el selector de Google y una cuenta Google sin alta previa.
- Verifica la interfaz en español e inglés y ejecuta la solución y sus pruebas desde un clon limpio.
