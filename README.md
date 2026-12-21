# Prueba Técnica Full Stack – Inter Rapidísimo

Aplicación para la cadena de valor logística: **admisión, liquidación, facturación y consulta de envíos**.

| Carpeta | Tecnología | Se abre con |
|---|---|---|
| `database/` | Proyecto SQL Server SDK (`Microsoft.Build.Sql`) – fuente oficial del esquema | Visual Studio 2026 → `InterRapidisimo.Database.slnx` |
| `backend/`  | .NET 10, arquitectura hexagonal, EF Core, JWT, Swagger, xUnit | Visual Studio 2026 → `InterRapidisimo.Backend.slnx` |
| `frontend/` | Angular 22 (Standalone, DDD, Signals, Vitest) | VS Code |

## Requisitos

- .NET SDK 10.0.x
- SQL Server LocalDB (`(localdb)\MSSQLLocalDB`) o cualquier SQL Server 2019+
- Node.js 22.22+ o 24.x y Angular CLI 22 (`npm i -g @angular/cli@22`)

## Credenciales del usuario de prueba

| Usuario | Contraseña |
|---|---|
| `operador` | `Inter2026*` |

El usuario lo crea automáticamente el Data Seeding al arrancar la API. La contraseña se guarda con hash PBKDF2-SHA256 (sal aleatoria, 100.000 iteraciones), nunca en texto plano.

## Puesta en marcha

### 1. Base de datos

**Opción A – Visual Studio:** abrir `database/InterRapidisimo.Database.slnx` → clic derecho en el proyecto → **Publish** → *Load Profile* `InterRapidisimo.Database.publish.xml` → **Publish**. Crea `InterRapidisimoDb` en LocalDB.

**Opción B – Línea de comandos:**
```bash
dotnet build database/InterRapidisimo.Database.sqlproj
dotnet tool install -g microsoft.sqlpackage
sqlpackage /Action:Publish /SourceFile:database/bin/Debug/InterRapidisimo.Database.dacpac \
  /TargetConnectionString:"Server=(localdb)\MSSQLLocalDB;Database=InterRapidisimoDb;Trusted_Connection=True;TrustServerCertificate=True"
```

Para otro servidor, ajuste la cadena `ConnectionStrings:InterRapidisimoDb` en `backend/src/InterRapidisimo.Api/appsettings.json`.

### 2. Backend

```bash
cd backend
dotnet test                                   # pruebas unitarias del dominio
dotnet run --project src/InterRapidisimo.Api  # http://localhost:5080/swagger
```

Al arrancar, la API ejecuta el Data Seeding (usuario, parámetros, rangos, tipos de documento y 32 capitales).

En Swagger: `POST /api/auth/login` → copiar `token` → botón **Authorize** → pegar el token.
El archivo `src/InterRapidisimo.Api/InterRapidisimo.Api.http` trae peticiones listas (Ejemplo 2, rechazo 422 y 401).

### 3. Frontend

```bash
cd frontend
npm install
npm start          # http://localhost:4200
npm test           # pruebas (Vitest)
```

La URL de la API se define en `src/app/core/config/api.config.ts` (`http://localhost:5080/api`).

## Endpoints

| Método | Ruta | Auth | Descripción |
|---|---|---|---|
| POST | `/api/auth/login` | Anónimo | Emite JWT (issuer, audience, expiración, claims) |
| GET | `/api/configuracion/tarifas` | JWT | Parámetros vigentes para el pre-cálculo |
| GET | `/api/catalogos/ciudades` · `/tipos-documento` | JWT | Listas desplegables |
| POST | `/api/envios` | JWT | Registra la venta (201) / 400 datos inválidos / 422 venta bloqueada |
| GET | `/api/envios` | JWT | Reporte de ventas |
| GET | `/api/envios/{numeroRemesa}` | JWT | Detalle para imprimir guía o factura (404 si no existe) |

Todo error responde con **ProblemDetails (RFC 7807)**, incluido un campo `codigo` estable (`VALOR_DECLARADO_EXCEDIDO`, `VOLUMEN_EXCEDIDO`, `TOKEN_EXPIRADO`, …).

## Escenario de sustentación: cambiar parámetros en caliente

```sql
UPDATE dbo.ParametroNegocio SET Valor = 50000 WHERE Codigo = 'TARIFA_BASE';
UPDATE dbo.RangoValorDeclarado SET Porcentaje = 2.0 WHERE Codigo = 'RVD_01';
UPDATE dbo.ParametroNegocio SET Valor = 16 WHERE Codigo = 'PORCENTAJE_IVA';
```

No hay que recompilar ni reiniciar: cada venta lee los parámetros de BD. Si se reinicia la API, el seeding **no** restaura los valores por defecto (solo inserta claves que no existan).

Códigos de parámetros: `TARIFA_BASE`, `PESO_BASE_KG`, `VALOR_KG_ADICIONAL`, `TOPE_VALOR_DECLARADO`, `VOLUMEN_MAXIMO_M3`, `PORCENTAJE_IVA`. Rangos: `RVD_01` … `RVD_05` en `dbo.RangoValorDeclarado`.

## Decisiones de arquitectura

### Backend – Hexagonal (puertos y adaptadores)

```
Api (adaptador de entrada) ──► Application (casos de uso + puertos) ──► Domain (reglas puras)
                                        ▲
Infrastructure (adaptadores de salida) ─┘  EF Core · PBKDF2 · JWT · Seeding
```

- **Domain** no referencia ningún paquete: `CalculadoraTarifa`, `Envio` (agregado raíz), value objects `Persona`, `Dimensiones`, `Liquidacion`, `ParametrosTarifa`. Un objeto de dominio inválido no puede existir: se valida al construirse.
- **Application** define los puertos de entrada (`IRegistrarEnvio`, `IAutenticarUsuario`, …) y de salida (`IEnvioRepositorio`, `IParametrosTarifaRepositorio`, `IGeneradorToken`, `IHashContrasena`, `IUsuarioActual`). No sabe que existe EF Core ni HTTP.
- **Infrastructure** implementa los puertos de salida. Los modelos de persistencia (`*Registro`) están separados de las entidades de dominio, así el dominio no se contamina con atributos o constructores para EF.
- **Api** es la raíz de composición: controladores delgados sin try/catch; un `IExceptionHandler` global traduce excepciones a códigos HTTP semánticos.

**Ciclos de vida de DI:** casos de uso, repositorios y `DbContext` → *Scoped* (uno por petición). Hash de contraseñas y generador de JWT → *Singleton* (sin estado). `TimeProvider` → *Singleton* (permite controlar el reloj en pruebas).

### Base de datos como proyecto propio
El esquema vive en `database/` (tablas, restricciones `CHECK`, llaves foráneas, secuencia). Ventajas frente a migraciones de EF: el esquema es revisable como SQL, se versiona y se despliega como `.dacpac` con *diff* incremental. El backend solo mapea esas tablas.

- **Consecutivo de remesa:** `SEQUENCE dbo.SeqNumeroRemesa START WITH 1000001 NO CACHE`, usada como `DEFAULT` de la columna. Es atómica bajo concurrencia (dos ventas simultáneas nunca obtienen el mismo número) y `NO CACHE` evita saltos al reiniciar el motor.
- **Venta autocontenida:** `Envio` guarda los porcentajes de recargo e IVA aplicados. Si mañana cambia el IVA, las facturas antiguas se reimprimen con los valores con que se vendieron.

### Reglas de negocio
- Cero confianza en el cliente: el frontend pre-calcula para informar, pero el **dominio recalcula todo** al registrar.
- Rangos de valor declarado como intervalos `(desde, hasta]`; se valida que no se superpongan.
- **Kilos adicionales:** la fracción se cobra como kilo completo (5,2 kg ⇒ 1 kg adicional). El enunciado no define el caso fraccionado; se adoptó la práctica habitual en mensajería y está cubierta por pruebas.
- Redondeo monetario a 2 decimales (`MidpointRounding.AwayFromZero`).
- Bloqueos (HTTP 422): valor declarado > tope; volumen > límite. Validaciones de formato (HTTP 400): en el contrato HTTP (DataAnnotations) y de nuevo en el dominio.

### Seguridad
- JWT HS256 con `iss`, `aud`, `exp`, `sub`, `name`, `role`, `jti`. `ClockSkew = 0` para que el token venza exactamente a la hora indicada.
- Política de autorización por defecto: **todo** endpoint exige token salvo los marcados `[AllowAnonymous]` (solo login).
- 401/403 también responden ProblemDetails; un token vencido devuelve `codigo: TOKEN_EXPIRADO`.
- La clave de firma de `appsettings.json` es solo para desarrollo; en otros ambientes debe venir de *user-secrets*, variables de entorno o Key Vault.

### Frontend – Angular 22 orientado a dominios
```
src/app/
├── core/       auth (signals), interceptor JWT, guards, errores globales, notificaciones, layout
├── shared/     directiva de control de teclado y pegado
└── features/
    ├── auth/       login
    ├── envios/     dominio (modelos, validaciones, pre-liquidación) · datos (API) · componentes · páginas
    └── reportes/   grid de ventas
```
- Standalone components, `inject()`, rutas con carga diferida, guards funcionales (`CanActivateFn`) e interceptores funcionales.
- **Signals:** todo el estado de formularios es `signal`; volumen, errores, pre-liquidación y bloqueos son `computed`; `effect` persiste la sesión y programa el cierre automático al vencer el JWT.
- **Control de entradas:** la directiva `appRestringir` bloquea caracteres no permitidos *antes* de que entren (eventos `beforeinput` y `paste`): solo letras (con tildes y ñ), solo números, decimales y dirección. Las mismas expresiones regulares se revalidan en el backend.
- Sesión expirada o token inválido (401) ⇒ cierre de sesión y redirección al login con aviso.
- Impresión de remesa y factura con hoja de estilos `@media print`; la factura siempre va a nombre del remitente.

## Pruebas

- **Backend (xUnit):** los 3 escenarios del enunciado, límites de peso y de cada rango, rechazos por tope y volumen (1,35 m³ y 1,21 m³), volumen exacto en el límite, cambio de parámetros (tarifa base e IVA), rangos superpuestos y validaciones de `Persona`.
- **Frontend (Vitest):** pre-liquidación de los 3 escenarios, bloqueo por tope y cálculo de volumen.
