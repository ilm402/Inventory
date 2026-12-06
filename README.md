# Inventory Management System (Windows Forms C#)

Aplicación de escritorio Windows Forms en C# (.NET 8) que combina:
- **File Mode**: Gestión de inventario mediante archivos JSON (`System.Text.Json`).
- **Database Mode**: Conexión y operaciones CRUD mediante **ODBC** (`System.Data.Odbc`).
- **Import / Export**: Transferencia de productos entre JSON y la base de datos ODBC.

## Estructura del proyecto

- `Models/Product.cs` — Modelo común (`ProductID`, `Name`, `Category`, `Price`, `Quantity`, `Description`).
- `Services/JsonService.cs` — Serialización y deserialización JSON.
- `Services/DatabaseService.cs` — Conexión ODBC y consultas `SELECT`, `INSERT`, `UPDATE`, `DELETE`.
- `Forms/MainForm.cs` — Ventana principal con menú (`File`, `Database`, `Products`, `Reports`, `Help`), `DataGridView` y barra de estado.
- `Forms/ProductForm.cs` — Diálogo para añadir y editar productos.
- `Forms/DatabaseForm.cs` — Diálogo para configurar la cadena de conexión o DSN ODBC.
- `Forms/ChartsForm.cs` — Gráficos de barras por categoría (cantidad en stock y valor total).
- `sample_inventory.json` — Archivo de ejemplo listo para abrir con `File -> Open...`.

## Requisitos para ejecutar (Windows)

1. Abrir `InventoryManagement.csproj` en **Visual Studio 2022** (con la carga de trabajo *Desarrollo de escritorio de .NET*) o ejecutar `dotnet run` en Windows.
2. Para usar **Database Mode**, configura un DSN o driver ODBC y crea la tabla `Products` en tu base de datos:

```sql
CREATE TABLE Products (
    ProductID INT PRIMARY KEY,
    Name VARCHAR(100) NOT NULL,
    Category VARCHAR(100) NOT NULL,
    Price DECIMAL(10, 2) NOT NULL,
    Quantity INT NOT NULL,
    Description VARCHAR(255)
);
```
