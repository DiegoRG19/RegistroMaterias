namespace RegistroMaterias.Models
{
    public class Profesor
    {
        public int IdProfesor { get; set; }

        public string NombreProfesor { get; set; }

        public virtual ICollection<Curso> Cursos { get; set; }
    }
}
