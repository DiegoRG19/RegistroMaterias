namespace RegistroMaterias.Models
{
    public class Estudiante
    {
        public int IdEstudiante { get; set; }

        public string NombreEstudiante { get; set; }

        public string Email { get; set; }

        public virtual ICollection<EstudianteCurso> EstudianteCursos { get; set; }

        public virtual ICollection<Calificacion> Calificaciones { get; set; }
    }
}
