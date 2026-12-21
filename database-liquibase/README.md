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
        └── 001-esquema-inicial.sql       línea base (secuencia + 6 tablas + índice)
```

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
| `liquibase changelog-sync` | Marca todo como aplicado **sin ejecutarlo** (base que ya tiene el esquema) |
| `liquibase update-sql` | Muestra el SQL que se ejecutaría, sin aplicarlo |
| `liquibase update` | Aplica los changesets pendientes |
| `liquibase rollback-count 1` | Deshace el último changeset |
| `liquibase tag v1` / `liquibase rollback v1` | Marca una versión / vuelve a ella |
| `liquibase history` | Historial de lo aplicado |

## Reglas

- Un changeset ya aplicado **no se edita** (Liquibase valida su checksum MD5): se agrega uno nuevo.
- Cada changeset lleva su `--rollback`.
- Los **datos semilla** (usuario, parámetros, rangos, ciudades) los sigue cargando el backend al arrancar.
