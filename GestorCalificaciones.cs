public class GestorCalificaciones
{
    private List<Estudiante> listadoEstudiantes = new List<Estudiante>();
    public Estudiante? BuscarEstudiante(string matricula)
    {
        foreach (Estudiante estudiante in listadoEstudiantes)
        {
            if (estudiante.Matricula == matricula)
            {
                return estudiante;
            }
        }
        return null;
    }
    public bool RegistrarEstudiante(string matricula, string nombre)
    {
        if (BuscarEstudiante(matricula) != null)
        {
            return false;
        }
        listadoEstudiantes.Add(new Estudiante(nombre, matricula));
        return true;
    }
    public IReadOnlyList<Estudiante> ObtenerEstudiante()
    {
        return listadoEstudiantes;
    }
}