namespace RegistroMaterias.Models
{
    public class EstudianteCurso
    {
        public int IdEstudiante { get; set; }
        public int IdCurso { get; set; }
        
        // Propiedades de navegación
        public virtual Estudiante Estudiante { get; set; }
        public virtual Curso Curso { get; set; }
        
        // Propiedades adicionales que podrían ser útiles
        public DateTime FechaInscripcion { get; set; } = DateTime.Now;
        public bool Activo { get; set; } = true;
    }
}
