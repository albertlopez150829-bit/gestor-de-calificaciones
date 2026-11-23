# Gestor de Calificaciones

Programa de consola en C# que permite registrar estudiantes, agregarles calificaciones y consultar su promedio y su estado (Aprobado, Reprobado o Sin calificaciones).

## Requisitos

- .NET 10 SDK

## Cómo ejecutar

Abrir una terminal en la carpeta del proyecto (`ConsoleApp1`) y ejecutar:

    dotnet run

## Clases

### Estudiante
Representa a un estudiante. Guarda su matrícula y su nombre, que se asignan en el constructor, y una lista privada con sus calificaciones.

- `AgregarNota`: agrega una calificación solo si está entre 0 y 100.
- `ObtenerPromedio`: recorre las notas con un `foreach` y calcula el promedio. Si no tiene notas, devuelve 0 sin dividir.
- `ObtenerEstado`: devuelve "Sin calificaciones" si no tiene notas, "Aprobado" si el promedio es 70 o más, y "Reprobado" si es menor.

### GestorCalificaciones
Administra la lista privada de todos los estudiantes registrados.

- `BuscarEstudiante`: busca un estudiante por su matrícula. Si no lo encuentra, devuelve `null`.
- `RegistrarEstudiante`: registra un estudiante nuevo. Si la matrícula ya existe, no lo registra y devuelve `false`.
- `ObtenerEstudiante`: devuelve la lista de estudiantes en modo solo lectura, para que no se pueda modificar desde fuera de la clase.

### Program.cs
Contiene el menú del programa. El menú se repite con un `while` hasta que el usuario elige la opción Salir, y cada opción se maneja con un `switch`.

También valida los datos que escribe el usuario:
- Si la matrícula no existe, muestra un mensaje en vez de cerrarse.
- Si la calificación no es un número o está fuera del rango 0 a 100, la rechaza y la vuelve a pedir.
- Si se elige una opción que no existe, muestra "Opcion invalida".

## Capturas

Las capturas del menú principal y del listado de estudiantes están en la carpeta `capturas`.