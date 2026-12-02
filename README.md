# TechZone — API REST (DSW_3P_EX)

Backend del proyecto final integrador de **Desarrollo de Servicios Web** y Desarrollo de Aplicaciones Web. TechZone es una tienda de productos tecnológicos; la API centraliza usuarios, catálogo, direcciones, carritos, pedidos, inventario y administración.

## Información académica

- **Universidad:** Universidad de La Salle Bajío.
- **Facultad:** Facultad de Ingenierías y Tecnologías.
- **Carrera:** Ingeniería en Software y Sistemas Computacionales.
- **Profesor:** Luis Enrique Cuellar Vivia.
- **Integrantes:** Cristian Jafet Padilla Servin, Oliver Emilio Luna Becerra, Luis Gabriel Almaraz Sánchez y Diego Alejandro Llamas Rico.

## Enlaces

| Recurso | Dirección |
| --- | --- |
| Repositorio backend | [DSW_3P_EX](https://github.com/sjafetp/DSW_3P_EX) |
| API publicada | [Render](https://dsw-3p-ex-api.onrender.com) |
| Swagger UI | [Documentación interactiva](https://dsw-3p-ex-api.onrender.com/swagger) |
| OpenAPI | [Documento JSON](https://dsw-3p-ex-api.onrender.com/openapi/v1.json) |
| Frontend publicado | [TechZone](https://daw-3-p-ex.vercel.app/) |
| Repositorio frontend | [DAW_3P_EX](https://github.com/oemilioluna4-creator/DAW_3P_EX) |

La URL raíz del backend no representa una página de inicio; se utilizan las rutas `/api/...` o Swagger. Si el servicio de Render entra en suspensión por inactividad, la primera respuesta puede demorar.

## Tecnologías y arquitectura

ASP.NET Core (.NET 10), Entity Framework Core, SQL Server, PostgreSQL (Npgsql), almacenamiento JSON, JWT Bearer, OpenAPI/Swagger UI, Docker, Git y GitHub. El frontend independiente usa React y Vite, publicado en Vercel.

```mermaid
flowchart TD
    A[React / Vercel] -->|HTTPS / JSON / JWT| B[Controllers]
    B --> C[Services]
    C --> D[IEcommerceRepository]
    D --> E[Repositorio JSON]
    D --> F[Repositorio SQL Server / EF Core]
    D --> G[Repositorio PostgreSQL / EF Core]
    G --> H[(PostgreSQL en Render)]
```

El equipo separó las reglas de negocio del acceso a datos para poder sustituir el proveedor de persistencia sin modificar el contrato HTTP. Los DTOs delimitan las entradas y salidas. `Program.cs` selecciona una implementación de `IEcommerceRepository` mediante `PersistenceProvider` y registra los servicios con inyección de dependencias de tipo Scoped.

```text
DSW_3P_EX/
├── Controllers/             # Endpoints, identidad y respuestas HTTP
├── DTOs/                    # Contratos de entrada y salida
├── Models/                  # Entidades del dominio
├── Services/                # Reglas de negocio e interfaces
├── Repositories/            # Contrato y proveedores de persistencia
├── Data/                    # DbContexts, datos JSON, administrador inicial
├── Filters/                 # Traducción de excepciones a HTTP
├── Migrations/              # Migraciones SQL Server
├── MigrationsPostgreSql/    # Migraciones PostgreSQL
├── Properties/              # Perfil de arranque local
├── Program.cs               # Configuración e inyección de dependencias
├── appsettings.json         # Valores no confidenciales
├── Dockerfile               # Construcción multietapa y ejecución
└── DSW_3P_EX.csproj         # Framework y paquetes
```

### Dominio y reglas de negocio

- Ocho entidades: Usuario, Categoria, Producto, Direccion, Carrito, DetalleCarrito, Pedido y DetallePedido.
- Registro público exclusivamente con rol `Cliente`; contraseña almacenada como hash; correo único y un carrito por cliente.
- Catálogo público limitado a productos y categorías activos; búsqueda por nombre y filtro por categoría. Los administradores pueden consultar registros inactivos.
- Eliminación lógica de productos, categorías y direcciones para conservar referencias históricas.
- Carrito persistente por usuario; cantidades positivas y limitadas por el inventario. Agregar al carrito no descuenta stock.
- Envío de $99 MXN si el subtotal es positivo y menor a $999; envío gratuito con subtotal de $999 o más. Carrito vacío: envío $0.
- Checkout transaccional: valida dirección propia, forma de pago y stock, calcula precios en servidor, crea pedido/detalles, descuenta stock y vacía carrito.
- Formas de pago simuladas: `Tarjeta`, `Transferencia`, `ContraEntrega`.
- Estados: `Pendiente → Pagado → Enviado → Entregado`. El cliente puede cancelar un pedido pendiente; el administrador puede cancelar pedidos pendientes o pagados. La cancelación restaura el stock una sola vez.
- Resumen administrativo: total de pedidos, ventas de pedidos pagados/enviados/entregados y productos activos con stock de cinco unidades o menos.

## Ejecutar localmente

Requisitos: SDK de .NET 10, Git y, para probar un motor relacional, una instancia de SQL Server o PostgreSQL autorizada. Postman es opcional. Comandos para PowerShell desde la raíz del proyecto:

```powershell
git clone https://github.com/sjafetp/DSW_3P_EX.git
cd DSW_3P_EX
dotnet --version
dotnet restore
```

### Configuración de desarrollo (User Secrets)

El proyecto ya contiene `UserSecretsId`. No se requiere ejecutar `dotnet user-secrets init` nuevamente. Los secretos quedan fuera de Git y se cargan en Development; no se cifran, por lo que no son un gestor de secretos de producción. La clave JWT debe ser Base64 válida y representar al menos 32 bytes de entropía criptográfica.

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
$bytes = New-Object byte[] 32
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($bytes)
$rng.Dispose()
$key = [Convert]::ToBase64String($bytes)
dotnet user-secrets set "Jwt:Key" $key
dotnet user-secrets set "Auth:AdminEmail" "admin@tienda.test"
dotnet user-secrets set "Auth:AdminPassword" "<CONTRASEÑA_SEGURA_DE_PRUEBA>"
```

Reemplazar la contraseña de ejemplo. El administrador se crea al iniciar si no existe; si ya existe, no se cambia su contraseña. Las dos variables de inicialización pueden omitirse si no se necesita crear el administrador. No compartir la salida de `dotnet user-secrets list`.

### Opción 1: JSON (sin servidor de base de datos)

```powershell
dotnet user-secrets set "PersistenceProvider" "JSON"
dotnet build
dotnet run
```

El archivo `Data/ecommerce.json` se genera localmente cuando el repositorio lo necesita. Es una alternativa de desarrollo; no debe utilizarse como almacenamiento de producción en Render.

### Opción 2: SQL Server

Para una base relacional nueva (SQL Server o PostgreSQL), aplicar las migraciones antes de crear el administrador. Si ya se configuraron las credenciales anteriores, deshabilitar temporalmente la inicialización con `dotnet user-secrets remove "Auth:AdminEmail"` y `dotnet user-secrets remove "Auth:AdminPassword"`; tras `database update`, volver a establecer ambos secretos antes de `dotnet run`.

```powershell
dotnet user-secrets set "PersistenceProvider" "SQLServer"
dotnet user-secrets set "ConnectionStrings:SqlServerConnection" "Server=localhost\SQLEXPRESS;Database=EcommerceDB;User Id=USUARIO;Password=CLAVE;Encrypt=True;TrustServerCertificate=True;"
```

Sustituir la instancia, usuario, base y contraseña por datos propios. `TrustServerCertificate=True` se muestra únicamente para pruebas locales. Instalar la herramienta EF si no existe:

```powershell
dotnet tool install --global dotnet-ef --version 10.0.0
dotnet ef database update --context AppDbContext
dotnet run
```

### Opción 3: PostgreSQL

```powershell
dotnet user-secrets set "PersistenceProvider" "PostgreSQL"
dotnet user-secrets set "ConnectionStrings:PostgreSqlConnection" "Host=HOST_EXTERNO;Port=5432;Database=BASE;Username=USUARIO;Password=CLAVE;SSL Mode=Require;"
dotnet ef database update --context PostgreSqlDbContext
dotnet run
```

Se requiere una conexión externa válida desde la computadora local y, si corresponde, autorización de la IP pública en Render. `SSL Mode=Require` exige cifrado; `VerifyFull` verifica también la identidad del servidor cuando se configura adecuadamente. Usar una base de desarrollo autorizada, no modificar la instancia de producción sin permiso. Para una base nueva, seguir la precaución de inicialización del administrador descrita en la opción SQL Server.

Las migraciones existentes deben aplicarse con `database update`. Solo se genera una nueva migración cuando cambia el modelo, y se debe usar el contexto y directorio correspondientes. Las migraciones no transfieren registros entre motores.

El perfil local está definido en `Properties/launchSettings.json`: `http://localhost:5015`. Swagger local: `http://localhost:5015/swagger`.

## Autenticación

`POST /api/auth/registro` crea un cliente. `POST /api/auth/login` recibe `email` y `password`; devuelve `access_token`, `token_type`, `expires_in` y `usuario`. El token dura 30 minutos por defecto, se firma con HMAC SHA-256 e incluye identidad y rol. En peticiones privadas:

```http
Authorization: Bearer <TOKEN>
Content-Type: application/json
```

La API valida firma, emisor, audiencia y expiración. Las credenciales inválidas o el token inválido dan 401; un rol sin permisos recibe 403. El frontend debe iniciar sesión de nuevo cuando el token expire. Cerrar sesión elimina el token del cliente; no se implementa revocación de JWT ni refresh token.

## Endpoints

Todas las rutas tienen prefijo `/api`. Roles: Cliente y Administrador. La columna de estado indica la respuesta de éxito.

| Método | Ruta | Acceso | Estado |
| --- | --- | --- | --- |
| POST | `/auth/registro` | Público | 201 |
| POST | `/auth/login` | Público | 200 |
| GET | `/auth/perfil` | Autenticado | 200 |
| PUT | `/auth/perfil` | Autenticado | 200 |
| GET | `/categorias` | Público* | 200 |
| POST | `/categorias` | Administrador | 201 |
| PUT | `/categorias/{id}` | Administrador | 204 |
| DELETE | `/categorias/{id}` | Administrador | 204 |
| GET | `/productos` | Público* | 200 |
| GET | `/productos/{id}` | Público* | 200 |
| POST | `/productos` | Administrador | 201 |
| PUT | `/productos/{id}` | Administrador | 204 |
| DELETE | `/productos/{id}` | Administrador | 204 |
| GET | `/direcciones` | Cliente | 200 |
| POST | `/direcciones` | Cliente | 201 |
| PUT | `/direcciones/{id}` | Cliente | 204 |
| DELETE | `/direcciones/{id}` | Cliente | 204 |
| GET | `/carrito` | Cliente | 200 |
| POST | `/carrito/items` | Cliente | 200 |
| PUT | `/carrito/items/{id}` | Cliente | 200 |
| DELETE | `/carrito/items/{id}` | Cliente | 200 |
| POST | `/pedidos` | Cliente | 201 |
| GET | `/pedidos` | Cliente | 200 |
| GET | `/pedidos/{id}` | Cliente | 200 |
| PUT | `/pedidos/{id}/cancelar` | Cliente | 204 |
| GET | `/admin/pedidos` | Administrador | 200 |
| PUT | `/admin/pedidos/{id}/estado` | Administrador | 204 |
| GET | `/admin/resumen` | Administrador | 200 |

\* `incluirInactivos=true` requiere Administrador. Productos admite `categoriaId` y `buscar`; pedidos administrativos admite `estado`. En las rutas de ítems del carrito, `id` corresponde a la línea del carrito, no al ID del producto. Una respuesta 204 no tiene JSON.

## Despliegue en Render

El `Dockerfile` compila mediante el SDK .NET 10 y ejecuta con el runtime ASP.NET Core 10 en el puerto 10000. Vincular el Web Service con la rama `main`, seleccionar Docker y utilizar la misma región que la base de datos cuando se usa la conexión interna. El esquema debe existir antes de iniciar la API; el Dockerfile no aplica migraciones automáticamente.

| Variable | Valor esperado |
| --- | --- |
| `ASPNETCORE_ENVIRONMENT` | `Production` |
| `ASPNETCORE_URLS` | `http://0.0.0.0:10000` |
| `PersistenceProvider` | `PostgreSQL` |
| `ConnectionStrings__PostgreSqlConnection` | `Host=HOST_INTERNO;Port=5432;Database=BASE;Username=USUARIO;Password=CLAVE;` |
| `Jwt__Issuer` | `DSW_3P_EX` |
| `Jwt__Audience` | `EcommerceClientes` |
| `Jwt__ExpirationMinutes` | `30` |
| `Jwt__Key` | Clave Base64 privada de 32 bytes |
| `Auth__AdminEmail` | Correo administrativo (si se necesita inicialización) |
| `Auth__AdminPassword` | Contraseña privada (si se necesita inicialización) |
| `Swagger__Enabled` | `true` para la documentación pública académica |
| `Cors__Origins__2` | `https://daw-3-p-ex.vercel.app` |

Los orígenes locales `http://localhost:5173` y `http://127.0.0.1:5173` se definen en appsettings.json. Se conserva el dominio público de Vercel como origen exacto, sin barra final. Los dobles guiones bajos representan secciones anidadas de configuración. No publicar credenciales ni claves en GitHub o el frontend; el navegador no se conecta directamente a PostgreSQL.

El frontend utiliza la URL base pública `https://dsw-3p-ex-api.onrender.com/api`. El valor acordado de `VITE_API_URL` se configura al compilar el frontend.

## Pruebas con Postman y Swagger

**Colección de entrega:** `postman/DSW_3P_EX.postman_collection.json` (ruta prevista; incorporar la exportación real antes de entregar).

1. En Postman, abrir Collections y el menú de la colección; seleccionar Export collection y descargar JSON en formato Collection v2.1.
2. Revisar que no contenga tokens, contraseñas reales, ejemplos sensibles ni credenciales; guardar en la ruta anterior.
3. Importar el JSON en Postman; establecer `baseUrl` como `https://dsw-3p-ex-api.onrender.com` o `http://localhost:5015`, sin `/api` final.
4. Iniciar sesión con el rol adecuado, guardar el token temporalmente como `adminToken` o `clienteToken` y utilizarlo en Bearer Token. Guardar los IDs reales de categoría, producto, dirección, ítem y pedido.
5. Verificar catálogo, registro, login, perfil, direcciones, carrito, checkout, cancelación, gestión administrativa y persistencia. Comprobar también 401 sin token, 403 con rol incorrecto y 409 para stock insuficiente o transiciones inválidas.

No ejecutar operaciones de escritura sobre datos definitivos sin autorización. Usar cuentas y productos de prueba. La colección no debe contener secretos; las variables sensibles se establecen localmente después de importarla.

## Historial de desarrollo y colaboración

El proyecto evolucionó mediante ramas y Pull Requests: creación de la Web API, diseño del dominio y DTOs, persistencia JSON, servicios, controladores, SQL Server, PostgreSQL, JWT, CORS y despliegue Docker. El historial efectivo se conserva en GitHub: [commits de main](https://github.com/sjafetp/DSW_3P_EX/commits/main/).

```powershell
git switch main
git pull --ff-only origin main
git log --all --graph --decorate --oneline
git shortlog -sn main
```

La integración se realiza mediante merge commits, conservando la autoría y las ramas remotas. Si Auto-Deploy está habilitado, los cambios fusionados en main pueden generar un nuevo despliegue del mismo servicio en Render. Los cambios de esquema deben acompañarse de sus migraciones.

## Alcance y seguridad

Proyecto académico con pagos simulados: no procesa cobros reales. La API implementa autorización por roles y propiedad de recursos; CORS no sustituye esa autorización. No se debe introducir información bancaria real. Las consultas genéricas materializan listas y son adecuadas al alcance académico; para escalar serían convenientes paginación, consultas filtradas en base de datos, pruebas automatizadas y manejo de conflictos concurrentes.
