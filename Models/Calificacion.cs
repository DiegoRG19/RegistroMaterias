namespace RegistroMaterias.Models
{
    public class Calificacion
    {
        public int IdCalificacion { get; set; }

        public int IdEstudiante { get; set; }

        public int IdCurso { get; set; }

        public double Nota { get; set; }    

        public DateTime FechaCalificacion { get; set; } = DateTime.Now;

        public virtual Estudiante RefEstudiante { get; set; }

        public virtual Curso RefCurso { get; set; }   
    }
}
