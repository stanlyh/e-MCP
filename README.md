# Vehicle Financing MCP Server

Conecta un asistente de IA, como Claude, con un sistema de financiamiento de vehículos para consultarlo en lenguaje natural.

## Arquitectura

```mermaid
flowchart LR
    U["Usuario"] <--> A["Asistente de IA"]
    A <-->|MCP| S["Servidor MCP"]

    S --> V["Buscar vehículos"]
    S --> Q["Calcular cuotas"]
    S --> L["Registrar y listar prospectos"]

    V --> D[("Base de datos")]
    L --> D
```

## Cómo funciona

1. El usuario pide algo en sus propias palabras, por ejemplo: *"Busca SUVs de menos de 25.000 y calcula la cuota a 48 meses"*.
2. El asistente interpreta la petición y elige qué herramientas del servidor necesita.
3. El servidor aplica las reglas del negocio, consulta o guarda la información y devuelve el resultado.
4. El asistente responde al usuario con ese resultado.

El asistente nunca accede directamente a la base de datos: solo puede hacer lo que el servidor le ofrece.

## Lenguajes

- **C#** (.NET 10), con Entity Framework Core y SQLite para la base de datos.

## Cómo ejecutarlo

Requisito: [SDK de .NET](https://dotnet.microsoft.com/download) 11.0.101 o posterior (la versión fijada en `global.json`).

1. Compilar la solución:

   ```bash
   dotnet build VehicleFinancing.slnx
   ```

2. Iniciar el servidor:

   ```bash
   dotnet run --project src/VehicleFinancing.McpServer
   ```

   El servidor se comunica por entrada/salida estándar (stdio), así que normalmente no se ejecuta a mano: lo inicia el cliente MCP. Por ejemplo, para registrarlo en Claude Code:

   ```bash
   claude mcp add vehicle-financing -- dotnet run --project <ruta-al-repo>/src/VehicleFinancing.McpServer
   ```

En la primera ejecución se crea la base de datos con vehículos de ejemplo en `%LOCALAPPDATA%\VehicleFinancing\vehicle-financing.db` (en Linux, `~/.local/share/VehicleFinancing/`; en macOS, `~/Library/Application Support/VehicleFinancing/`). Para usar otra ruta, define la variable de entorno `VehicleFinancing__DatabasePath`.
