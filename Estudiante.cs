public class Estudiante
{
    public string Nombre { get; }
    public string Matricula { get; }
    public Estudiante(string nombre, string matricula)
    {
        Nombre = nombre;
        Matricula = matricula;
    }
    private List<double> calificaciones = new List<double>();
    public void AgregarNota(double nota)
    {
        if (nota >= 0 && nota <= 100)
        {
            calificaciones.Add(nota);
        }
    }
    public double ObtenerPromedio()
    {
        if (calificaciones.Count == 0)
        {
            return 0;
        }
        double suma = 0;
        foreach (double nota in calificaciones)
        {
            suma = suma + nota;
        }
        return suma / calificaciones.Count;
    }
    public string ObtenerEstado()
    {
        if (calificaciones.Count == 0)
        {
            return "Sin calificaciones";
        }
        if (ObtenerPromedio() >= 70)
        {
            return "Aprobado";
        }
        else
        {
            return "Reprobado";
        }
    }
}