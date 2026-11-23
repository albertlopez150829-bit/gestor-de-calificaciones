GestorCalificaciones gestorCalificaciones = new GestorCalificaciones();
bool salir = false;
while (!salir)
{
    Console.WriteLine("1. Registrar estudiante");
    Console.WriteLine("2. Agregar calificaciones");
    Console.WriteLine("3. Consultar estudiante");
    Console.WriteLine("4. Listar estudiante");
    Console.WriteLine("5. Salir");
    Console.Write("Elige una opcion: ");
    string? opcion = Console.ReadLine();

    switch (opcion)
    {
        case "1":
            {
                Console.Write("Matrícula: ");
                string matricula = Console.ReadLine() ?? "";
                Console.Write("Nombre: ");
                string nombre = Console.ReadLine() ?? "";
                if (gestorCalificaciones.RegistrarEstudiante(matricula, nombre))
                {
                    Console.WriteLine("Estudiante registrado correctamente.");
                }
                else
                {
                    Console.WriteLine("Ya existe un estudiante con esta matricula. ");
                }
                break;
            }
        case "2":
            {
                Console.Write("Matricula: ");
                string matricula = Console.ReadLine() ?? "";
                Estudiante? estudiante = gestorCalificaciones.BuscarEstudiante(matricula);
                if (estudiante == null)
                {
                    Console.WriteLine("No existe un estudiante con esa matricula. ");
                }
                else
                {
                    bool notaValida = false;
                    while (!notaValida)
                    {
                        Console.Write("Calificacion (0 - 100) : ");
                        string texto = Console.ReadLine() ?? "";
                        if (double.TryParse(texto, out double nota) && nota >= 0 && nota <= 100)
                        {
                            estudiante.AgregarNota(nota);
                            Console.WriteLine("Calificacion agregada. ");
                            notaValida = true;
                        }
                        else
                        {
                            Console.WriteLine("Valor invalido. Debe ser un numero del 0 al 100");
                        }
                    }
                }
                break;
            }
        case "3":
            {
                Console.Write("Matricula : ");
                string matricula = Console.ReadLine() ?? "";
                Estudiante? estudiante = gestorCalificaciones.BuscarEstudiante(matricula);
                if (estudiante == null)
                {
                    Console.WriteLine("No existe un estudiante con esa matricula. ");
                }
                else
                {
                    Console.WriteLine("Nombre: " + estudiante.Nombre);
                    Console.WriteLine("matricula: " + estudiante.Matricula);
                    string estado = estudiante.ObtenerEstado();
                    if (estado == "Sin calificaciones")
                    {
                        Console.WriteLine("Sin calificaciones");
                    }
                    else
                    {
                        Console.WriteLine("promedio: " + estudiante.ObtenerPromedio());
                        Console.WriteLine("Estado: " + estado);
                    }
                }
            }
            break;
        case "4":

            {
                foreach (Estudiante estudiante in gestorCalificaciones.ObtenerEstudiante())
                {
                    Console.WriteLine("Nombre: " + estudiante.Nombre);
                    Console.WriteLine("matricula: " + estudiante.Matricula);
                    string estado = estudiante.ObtenerEstado();
                    if (estado == "Sin calificaciones")
                    {
                        Console.WriteLine("S1in calificaciones");
                    }
                    else
                    {
                        Console.WriteLine("promedio: " + estudiante.ObtenerPromedio());
                        Console.WriteLine("Estado: " + estado);
                    }
                }
                break;
            }
        case "5":
            Console.WriteLine("salir");
            salir = true;
            break;
        default:
            Console.WriteLine("Opcion invalida");
            break;

    }
}