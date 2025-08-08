namespace RegistroMaterias.Models
{
    public class Curso
    {
        public int IdCurso { get; set; }

        public string NombreCurso { get; set; }

        public int IdProfesor { get; set; }

        public virtual Profesor RefProfesor { get; set; }

        public virtual ICollection<EstudianteCurso> EstudianteCursos { get; set; }

        public virtual ICollection<Calificacion> Calificaciones { get; set; }
    }
}
