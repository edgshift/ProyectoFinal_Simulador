# ProyectoFinal_Simulador

## Integrantes
Nombre	Matrícula
Edgar Rosario	2024-1678
Jose Del Orbe	2023-1144
Juan Campusano	2023-1329
Melky De La Rosa	2025-0067
Robert Rodriguez	2024-2565

## Requisitos

- .NET SDK 9
- Windows o Linux

## Ejecucion

Desde la carpeta del proyecto:

```powershell
dotnet run -c Release
```

## Medicion

El programa:

1. Ejecuta una prueba de calentamiento secuencial y paralela.
2. Ejecuta cinco mediciones secuenciales y cinco paralelas.
3. No incluye la preparacion de datos ni la impresion dentro del tiempo medido.
4. Genera todos los numeros de los tramos una sola vez con `Random()` y los guarda en un array; ambas versiones procesan exactamente los mismos escenarios.
5. Usa `Parallel.For` con acumuladores locales y combina los resultados una sola vez por tarea local con bloqueo.

Las cantidades evaluadas son 10 000, 100 000 y 1 000 000.