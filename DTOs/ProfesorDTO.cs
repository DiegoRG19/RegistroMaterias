namespace RegistroMaterias.DTOs
{
    public class ProfesorDTO
    {
        public int IdProfesor { get; set; }

        public string? NombreProfesor { get; set; }

        public List<CursoDTO>? Cursos { get; set; } 
    }
}
