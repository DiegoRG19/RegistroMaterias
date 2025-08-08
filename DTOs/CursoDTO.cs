using RegistroMaterias.Models;

namespace RegistroMaterias.DTOs
{
    public class CursoDTO
    {
        public int IdCurso { get; set; }

        public string? NombreCurso { get; set; }

        public int IdProfesor { get; set; }

        public virtual Profesor? RefProfesor { get; set; }

        public List<EstudianteDTO> Estudiantes { get; set; } = new List<EstudianteDTO>();
    }
}
