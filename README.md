# Comercial Nazareth

Sistema web para una bodega de Ascope. Los flujos principales son:

- **Caja:** registrar y consultar ventas.
- **Inventario:** ver stock bajo y productos que vencen dentro de 30 días.
- **Reposición:** registrar una compra; el stock aumenta en la misma transacción.
- **Proveedores:** crear, consultar, editar, desactivar y reactivar contactos.

## Actualizar una base existente

Si ya ejecutaste el SQL anteriormente, no vuelvas a borrar la base. Ejecuta solamente
`BD_Nazareth_Actualizacion_Bodega.sql` sobre `BD_Nazareth`. Para una instalación desde
cero usa `BD_Nazareth.sql`.

La solución conserva el sitio MVC y `ComercialNazareth.API`. Abre
`ComercialNazareth.slnx` y usa el perfil de inicio conjunto para ejecutar ambos.

Sistema web ASP.NET MVC para administrar las ventas, el inventario, los clientes,
los usuarios y los reportes de Comercial Nazareth, negocio de abarrotes ubicado en
Ascope, La Libertad.

## Requisitos

- .NET SDK 10
- SQL Server o SQL Server Express
- Visual Studio 2026 (opcional)

## Puesta en marcha

1. Ejecute `BD_Nazareth.sql` en SQL Server Management Studio. El script crea la
   base `BD_Nazareth`, sus tablas, procedimientos almacenados y datos iniciales.
2. Ajuste `ConnectionStrings:CadenaSQL` en `appsettings.json` con las credenciales
   de su instancia de SQL Server.
3. Configure el token de APIsPerú para habilitar la consulta por DNI. Desde la
   carpeta que contiene `ComercialNazareth.csproj`, ejecute:

   ```bash
   dotnet user-secrets set "ReniecApi:Token" "TU_TOKEN_DE_APISPERU"
   ```

   En Windows también puede crear la variable de entorno y reiniciar Visual Studio:

   ```bat
   setx ReniecApi__Token "TU_TOKEN_DE_APISPERU"
   ```

   El token se obtiene en APIsPerú y no debe escribirse dentro de
   `appsettings.json` ni publicarse junto con el proyecto. Sin el token, el botón
   informa que la consulta no está configurada y el registro manual sigue disponible.
   En Visual Studio también puede hacer clic derecho sobre el proyecto
   `ComercialNazareth` → **Administrar secretos de usuario** y guardar:

   ```json
   {
     "ReniecApi:Token": "TU_TOKEN_DE_APISPERU"
   }
   ```
4. Abra `ComercialNazareth.slnx` en Visual Studio para cargar la aplicación web
   y su API. También puede iniciar cada proyecto desde la terminal:

   ```bash
   dotnet restore
   dotnet run --project ComercialNazareth.csproj
   dotnet run --project ComercialNazareth.API/ComercialNazareth.API.csproj
   ```

## Alcance funcional

- Panel con ventas acumuladas, número de operaciones, producto más vendido y
  método de pago más usado.
- Inventario con categorías, marcas, precios, stock y stock mínimo.
- Registro de clientes y consulta opcional de DNI.
- Registro y detalle de ventas con efectivo, Yape, Plin y tarjeta.
- Administración de usuarios por roles `ADMIN` y `VENDEDOR`.
- Reportes de ventas, productos y métodos de pago; exportación a Excel y PDF.

## Acceso inicial

- Correo: `admin@nazareth.pe`
- Contraseña: `Nazareth2026*`

## Identidad

La interfaz fue adaptada a Comercial Nazareth con una paleta inspirada en mercado
local y abarrotes: verde hoja, amarillo maíz y papel cálido. Los comprobantes y
reportes también muestran el nuevo nombre comercial.

## Si Visual Studio conserva errores de una compilación anterior

Cierre Visual Studio, elimine únicamente las carpetas `bin` y `obj` generadas
dentro de ambos proyectos, abra nuevamente `ComercialNazareth.slnx` y seleccione
**Compilar → Recompilar solución**. El proyecto MVC excluye expresamente la carpeta
de la API, ya que cada proyecto debe compilar su propio `Program.cs`.
