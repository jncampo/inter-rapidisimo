# Base de datos con Liquibase (rama `test`)

En esta rama el esquema se versiona con **Liquibase 5** mediante *changesets* en formato **formatted SQL**.
El proyecto SQL `database/` (SDK-style) queda como referencia de lo entregado en `main`.

```
database-liquibase/
├── liquibase.properties                  conexión a InterRapidisimoDb_Dev (sin contraseña)
├── crear-usuario-liquibase.ps1           crea el usuario SQL y deja la clave en la sesión
├── scripts/
│   └── 00-crear-usuario-liquibase.sql    login + usuario + db_owner (idempotente, sin clave escrita)
└── changelog/
    ├── db.changelog-master.yaml          incluye los changesets en orden
    └── changesets/
        ├── 001-esquema-inicial.sql       línea base v1 (secuencia + 6 tablas + índice)
        ├── 002-estructura-modelo-v2.sql  modelo v2: catálogos, Tercero, Envio, Factura… (respalda las tablas v1)
        ├── 003-poblamiento-inicial.sql   datos iniciales (fuente única de los datos semilla)
        ├── 004-migracion-envios.sql      migra los envíos v1 al modelo v2
        ├── 005-restricciones-indices.sql llaves de auditoría, índices y triggers
        └── 006-eliminar-respaldos-v1.sql borra las tablas *_v1 (NO incluido en el maestro)
```

El modelo v2 está descrito en `D:\proyectos\diagramas inter-rapidisimo` (diagrama ER y
"Decisiones del modelo.md").

## Preparación (una vez)

1. Crear el usuario SQL `inter_liquibase` (con rol `db_owner` en `InterRapidisimoDb_Dev`). Desde esta carpeta, con un usuario de Windows administrador de SQL Server:
   ```powershell
   .\crear-usuario-liquibase.ps1
   ```
   Pide la contraseña de forma oculta, ejecuta `scripts/00-crear-usuario-liquibase.sql` con `sqlcmd -E`
   (idempotente: se puede repetir) y deja la clave en `$env:LIQUIBASE_COMMAND_PASSWORD` para esa ventana.
   Si PowerShell bloquea el script: `powershell -ExecutionPolicy Bypass -File .\crear-usuario-liquibase.ps1`.

   Este paso **no es un changeset**: Liquibase necesita el usuario para conectarse antes de ejecutar cualquier cambio.
2. En sesiones nuevas, definir de nuevo la clave (no se guarda en el repositorio):
   ```powershell
   $env:LIQUIBASE_COMMAND_PASSWORD = '<contraseña>'
   ```
3. SQL Server debe aceptar autenticación SQL (modo mixto) y conexiones **TCP/IP** en el puerto 1433 (Liquibase usa JDBC).

## Comandos (desde esta carpeta)

| Comando | Para qué |
|---|---|
| `liquibase status --verbose` | Lista los changesets pendientes |
| `liquibase changelog-sync --changelog-file=changelog/changesets/001-esquema-inicial.sql` | Marca **solo el 001** como aplicado sin ejecutarlo (base publicada con el .dacpac) |
| `liquibase update-sql` | Muestra el SQL que se ejecutaría, sin aplicarlo |
| `liquibase update` | Aplica los changesets pendientes |
| `liquibase rollback-count 1` | Deshace el último changeset |
| `liquibase tag v1` / `liquibase rollback v1` | Marca una versión / vuelve a ella |
| `liquibase history` | Historial de lo aplicado |

## Desde VS Code

La extensión oficial de Liquibase para VS Code (*Liquibase Secure Developer*) requiere licencia de la
edición de pago, así que en este proyecto se usan **tareas de VS Code** (`.vscode/tasks.json`), gratuitas.

1. Abrir la carpeta `database-liquibase` en VS Code (Archivo → Abrir carpeta).
2. Menú **Terminal → Ejecutar tarea…** (o `Ctrl+Shift+P` → *Tasks: Run Task*) y elegir:

| Tarea | Comando |
|---|---|
| Liquibase: 1. Estado | `liquibase status --verbose` |
| Liquibase: 2. Validar changelog | `liquibase validate` |
| Liquibase: 3. Ver SQL a ejecutar | `liquibase update-sql` → abre `salida/update.sql` (ignorado por git) |
| Liquibase: 4. Aplicar cambios | `liquibase update` (pide confirmación) |
| Liquibase: 5. Historial | `liquibase history` |
| Liquibase: Marcar solo el 001 como aplicado | `changelog-sync` del archivo 001 (pide confirmación) |
| Liquibase: Deshacer el último changeset | `liquibase rollback-count --count=1` (pide confirmación) |

Cada tarea pide la **contraseña de `inter_liquibase`** en un cuadro oculto; no se guarda en ningún archivo.
Requiere que `liquibase` esté en el PATH y `JAVA_HOME` configurado (ver *Preparación*).

## Desde Visual Studio 2026

Visual Studio no tiene integración con Liquibase. Dos formas de usarlo sin salir del IDE:

- **Terminal integrada:** menú **Ver → Terminal** (Developer PowerShell), y luego:
  ```powershell
  cd ..\database-liquibase
  $s = Read-Host 'Clave inter_liquibase' -AsSecureString
  $env:LIQUIBASE_COMMAND_PASSWORD = [Runtime.InteropServices.Marshal]::PtrToStringAuto([Runtime.InteropServices.Marshal]::SecureStringToBSTR($s))
  liquibase status --verbose
  ```
- **Herramientas externas** (un clic desde el menú **Herramientas**): **Herramientas → Herramientas externas… → Agregar**
  | Campo | Valor |
  |---|---|
  | Título | `Liquibase status` |
  | Comando | `C:\Windows\System32\WindowsPowerShell\v1.0\powershell.exe` |
  | Argumentos | `-NoExit -Command "$s = Read-Host 'Clave' -AsSecureString; $env:LIQUIBASE_COMMAND_PASSWORD = [Runtime.InteropServices.Marshal]::PtrToStringAuto([Runtime.InteropServices.Marshal]::SecureStringToBSTR($s)); liquibase status --verbose"` |
  | Directorio inicial | `$(SolutionDir)..\database-liquibase` |

  Se repite con `update-sql` y `history`. Para `update` es preferible la terminal o VS Code, que piden confirmación.

## Reglas

- Un changeset ya aplicado **no se edita** (Liquibase valida su checksum MD5): se agrega uno nuevo.
- Cada changeset lleva su `--rollback`.
- Los **datos semilla** los carga **solo Liquibase** (changeset 003). El inicializador del backend se desactiva.
- Los changesets que usan variables, bloques `IF` o triggers llevan `splitStatements:false` (van en un solo lote).

## Aplicar el modelo v2 a `InterRapidisimoDb_Dev`

> Solo en la base de desarrollo. **No** ejecutar contra `InterRapidisimoDb` (la entregada).
> Después de aplicarlo, el backend actual deja de funcionar contra esta base hasta que se adapte al modelo v2.

1. Hacer un respaldo de la base (SSMS: clic derecho → Tareas → Copia de seguridad).
2. Revisar el estado:
   ```powershell
   liquibase status --verbose
   ```
   - Si el **001 aparece pendiente**, la base ya tiene esas tablas (se publicó con el .dacpac): marcar **solo el 001**
     como aplicado. **No** usar `liquibase changelog-sync` sin el archivo, porque marcaría también 002 a 005 sin ejecutarlos.
     ```powershell
     liquibase changelog-sync --changelog-file=changelog/changesets/001-esquema-inicial.sql
     ```
3. Ver el SQL que se va a ejecutar y luego aplicarlo:
   ```powershell
   liquibase update-sql
   liquibase update
   liquibase history
   ```
4. Verificar (SSMS): roles, tipos, 32 ciudades, 6 parámetros, 5 rangos, usuarios `sistema` (sin contraseña) y
   `operador`, y que cada envío migrado tenga 2 participantes y 1 factura.
5. Cuando todo esté bien, incluir `006-eliminar-respaldos-v1.sql` en el maestro y ejecutar `liquibase update`.

### Datos iniciales (003)

| Tabla | Datos |
|---|---|
| `Usuario` | `sistema` (sin contraseña, no puede iniciar sesión; autor de los datos iniciales) y `operador` / `Inter2026*` (solo se guarda el hash PBKDF2) |
| `Rol` | ADMIN, OPERADOR, COORDINADOR |
| `TipoDocumento` | CC, CE, NIT, PA |
| `TipoTercero` / `TipoDocumentoTipoTercero` | P, E / CC‑P, CE‑P, PA‑P, NIT‑P, NIT‑E |
| `TipoParticipante` | R remitente, D destinatario |
| `Ciudad` | 32 capitales de departamento y Bogotá D.C. (código DANE) |
| `TipoParametro` / `ParametroNegocio` | 6 parámetros, vigentes desde 2026‑01‑01 (si la base ya tenía valores, se conservan) |
| `TablaRecargo` / `RangoValorDeclarado` | 1 tabla vigente desde 2026‑01‑01 con 5 rangos (si la base ya tenía rangos, se conservan) |

Las fechas de auditoría se guardan en **UTC** (`SYSUTCDATETIME()`); el backend convierte a `America/Bogota`.
