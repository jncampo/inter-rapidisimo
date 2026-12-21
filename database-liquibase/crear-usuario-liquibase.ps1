<#
.SYNOPSIS
    Crea (si no existe) el login y usuario SQL que usa Liquibase, y deja la contraseña
    lista en $env:LIQUIBASE_COMMAND_PASSWORD para la sesión actual.

.DESCRIPTION
    Pide la contraseña de forma oculta (no queda en el historial ni en archivos) y ejecuta
    scripts\00-crear-usuario-liquibase.sql con sqlcmd usando autenticación de Windows.

.EXAMPLE
    .\crear-usuario-liquibase.ps1
    .\crear-usuario-liquibase.ps1 -Servidor localhost -BaseDatos InterRapidisimoDb_Dev -Usuario inter_liquibase
#>
param(
    [string]$Servidor  = 'localhost',
    [string]$BaseDatos = 'InterRapidisimoDb_Dev',
    [string]$Usuario   = 'inter_liquibase'
)

$ErrorActionPreference = 'Stop'

if (-not (Get-Command sqlcmd -ErrorAction SilentlyContinue)) {
    throw 'No se encontró sqlcmd. Instálelo (winget install Microsoft.Sqlcmd) o ejecute el .sql desde SSMS en modo SQLCMD.'
}

$segura = Read-Host "Contraseña para '$Usuario'" -AsSecureString
$bstr   = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($segura)
try {
    $clave = [Runtime.InteropServices.Marshal]::PtrToStringBSTR($bstr)
} finally {
    [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($bstr)
}

if ($clave.Contains("'")) { throw 'La contraseña no puede contener comillas simples.' }

$script = Join-Path $PSScriptRoot 'scripts\00-crear-usuario-liquibase.sql'

sqlcmd -S $Servidor -E -b -i $script `
       -v "UsuarioLiquibase=$Usuario" "BaseDatos=$BaseDatos" "ClaveLiquibase=$clave"

if ($LASTEXITCODE -ne 0) { throw "sqlcmd terminó con código $LASTEXITCODE." }

# Deja la clave disponible para Liquibase SOLO en esta ventana de PowerShell.
$env:LIQUIBASE_COMMAND_PASSWORD = $clave
Write-Host "Listo. LIQUIBASE_COMMAND_PASSWORD quedó definida para esta sesión." -ForegroundColor Green
Write-Host "Siguiente paso: liquibase status --verbose"
