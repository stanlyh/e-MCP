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
