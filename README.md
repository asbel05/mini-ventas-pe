# MiniVentas

Aplicación web en **.NET 10** (**ASP.NET Core MVC**) y **SQL Server** para gestionar catálogos comerciales, registrar ventas en mostrador (POS) con pagos mixtos, emitir boletas y facturas simuladas y controlar despachos con guías de remisión.

**Stack:** .NET 10 (`ASP.NET Core MVC` + Razor), Bootstrap 5.3.8, JavaScript nativo, autenticación por cookies (`CookieAuthenticationEvents`), ADO.NET (`Microsoft.Data.SqlClient` con Stored Procedures y TVPs) y SQL Server en Docker.

**Estado actual:** Base de datos, autenticación, **Productos**, **Clientes** (Catálogo 06 SUNAT), **Tiendas** y **Usuarios & Roles** implementados; Punto de Venta (POS), emisión simulada y despachos en progreso.

---

## Qué problema resuelve

En ventas comerciales en Perú, cobrar un pedido implica validar reglas de comprobantes (Factura con RUC, Boleta con cliente identificado sobre S/ 700), soportar pagos combinados y evitar duplicados o choques de correlativos cuando se opera de forma concurrente.

El sistema deja la interacción ágil en **ASP.NET Core MVC** y concentra las reglas críticas en **SQL Server**:

1. **Seguridad y catálogos:** Roles (`ADMIN` y `VENDEDOR`) con revalidación de sesión en vivo ante cambios de permisos o bajas de cuenta, junto con catálogos de **Productos** y **Clientes** (Catálogo 06 SUNAT).
2. **Registro atómico de ventas:** Cada venta envía el detalle y los pagos mixtos mediante TVPs y una clave de idempotencia (`operacion_id`) a SQL Server, que recalcula los importes definitivos, bloquea la serie activa (`B001`/`F001`) para asignar el correlativo sin colisiones y guarda pedido, pagos, comprobante simulado y envío opcional en una sola transacción.

---

## Arquitectura y Diagramas

### 1. C4 Nivel 1 — Contexto del Sistema
![Diagrama de Contexto C4 Nivel 1](docs/c4-contexto.png)

### 2. C4 Nivel 2 — Contenedores
![Diagrama de Contenedores C4 Nivel 2](docs/c4-contenedores.png)

### 3. Modelo de Datos (SQL Server)
![Modelo Entidad-Relación SQL Server](docs/der-sqlserver.png)

### 4. Secuencia Principal — Registro de Venta en POS y Emisión Simulada
![Secuencia de Registro de Venta en POS](docs/secuencia-venta-pos.png)

---

## Cómo levantar el entorno local

### 1. Iniciar SQL Server en Docker
Desde la raíz del repositorio:

```bash
docker compose up -d
```

Esto levanta el contenedor `mini-ventas-sql` en el puerto `1433` con collation `Modern_Spanish_CI_AS`.

### 2. Ejecutar los scripts de base de datos
Ejecuta los scripts de la carpeta `database/` en orden numérico (`01` al `10`):

**En PowerShell:**
```powershell
Get-ChildItem database\*.sql | Sort-Object Name | ForEach-Object {
    docker cp $_.FullName "mini-ventas-sql:/tmp/$($_.Name)"
    docker exec mini-ventas-sql /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "MiniVentas123!@" -C -f 65001 -b -i "/tmp/$($_.Name)"
    docker exec mini-ventas-sql rm -f "/tmp/$($_.Name)"
}
```

**En Bash:**
```bash
for f in database/*.sql; do
    docker exec -i mini-ventas-sql /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "MiniVentas123!@" -C -f 65001 -b < "$f"
done
```

### 3. Configurar la cadena de conexión (`ConnectionStrings__CadenaSql`)
La aplicación lee la cadena `ConnectionStrings:CadenaSql`. Puedes definirla como variable de entorno o en `src/MiniVentas/appsettings.Development.json`:

**Opción A — Variable de entorno (PowerShell):**
```powershell
$env:ConnectionStrings__CadenaSql="Server=localhost,1433;Database=MiniVentas;User Id=sa;Password=MiniVentas123!@;TrustServerCertificate=True;Encrypt=False;"
```

**Opción B — `src/MiniVentas/appsettings.Development.json`:**
```json
{
  "ConnectionStrings": {
    "CadenaSql": "Server=localhost,1433;Database=MiniVentas;User Id=sa;Password=MiniVentas123!@;TrustServerCertificate=True;Encrypt=False;"
  }
}
```

### 4. Ejecutar la aplicación
```bash
dotnet run --project src/MiniVentas
```

Al iniciar por primera vez, el sistema crea automáticamente el usuario administrador inicial si la tabla de usuarios está vacía (y lo vincula al perfil vendedor `VEN-ADMIN`):
- **Usuario:** `admin`
- **Contraseña:** `Admin123!`
