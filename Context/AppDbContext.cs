using RegistroMaterias.Models;
using Microsoft.EntityFrameworkCore;

namespace RegistroMaterias.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options): base(options)
        {
            
        }

        public DbSet<Estudiante> Estudiantes { get; set; }

        public DbSet<Profesor> Profesores { get; set; }

        public DbSet<Curso> Cursos { get; set; }

        public DbSet<Calificacion> Calificaciones { get; set; }

        public DbSet<EstudianteCurso> EstudianteCursos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Profesor>(tb =>
            {
                tb.HasKey(col => col.IdProfesor);
                tb.Property(col => col.IdProfesor).UseIdentityColumn().ValueGeneratedOnAdd();
                tb.Property(col => col.NombreProfesor).HasMaxLength(100);
                
                tb.HasMany(col => col.Cursos)
                  .WithOne(c => c.RefProfesor)
                  .HasForeignKey(c => c.IdProfesor)
                  .OnDelete(DeleteBehavior.Restrict);

                tb.ToTable("Profesor"); 
            });

            modelBuilder.Entity<Curso>(tb => 
            {
                tb.HasKey(col => col.IdCurso);
                tb.Property(col => col.IdCurso).UseIdentityColumn().ValueGeneratedOnAdd();
                tb.Property(col => col.NombreCurso).HasMaxLength(100);
                
                tb.HasOne(col => col.RefProfesor)
                  .WithMany(p => p.Cursos)
                  .HasForeignKey(col => col.IdProfesor)
                  .OnDelete(DeleteBehavior.Restrict);
                
                tb.HasMany(col => col.Calificaciones)
                  .WithOne(c => c.RefCurso)
                  .HasForeignKey(c => c.IdCurso)
                  .OnDelete(DeleteBehavior.Cascade);
                
                tb.HasMany(col => col.EstudianteCursos)
                  .WithOne(ec => ec.Curso)
                  .HasForeignKey(ec => ec.IdCurso)
                  .OnDelete(DeleteBehavior.Cascade);

                tb.ToTable("Curso");
            });

            modelBuilder.Entity<Estudiante>(tb =>
            {
                tb.HasKey(col => col.IdEstudiante);
                tb.Property(col => col.IdEstudiante).UseIdentityColumn().ValueGeneratedOnAdd();
                tb.Property(col => col.NombreEstudiante).HasMaxLength(100);
                tb.Property(col => col.Email).HasMaxLength(100);
                
                tb.HasMany(col => col.Calificaciones)
                  .WithOne(c => c.RefEstudiante)
                  .HasForeignKey(c => c.IdEstudiante)
                  .OnDelete(DeleteBehavior.Cascade);
                
                tb.HasMany(col => col.EstudianteCursos)
                  .WithOne(ec => ec.Estudiante)
                  .HasForeignKey(ec => ec.IdEstudiante)
                  .OnDelete(DeleteBehavior.Cascade);

                tb.ToTable("Estudiante");
            });
            
            modelBuilder.Entity<Calificacion>(tb =>
            {
                tb.HasKey(col => col.IdCalificacion);
                tb.Property(col => col.IdCalificacion).UseIdentityColumn().ValueGeneratedOnAdd();
                tb.Property(col => col.Nota).HasPrecision(5, 2);
                
                tb.HasOne(col => col.RefEstudiante)
                  .WithMany(e => e.Calificaciones)
                  .HasForeignKey(col => col.IdEstudiante)
                  .OnDelete(DeleteBehavior.Cascade);
                
                tb.HasOne(col => col.RefCurso)
                  .WithMany(c => c.Calificaciones)
                  .HasForeignKey(col => col.IdCurso)
                  .OnDelete(DeleteBehavior.Cascade);

                tb.ToTable("Calificacion");
            });
            
            modelBuilder.Entity<EstudianteCurso>(tb =>
            {
                tb.HasKey(ec => new { ec.IdEstudiante, ec.IdCurso });
                
                tb.Property(ec => ec.FechaInscripcion).HasDefaultValueSql("GETDATE()");
                tb.Property(ec => ec.Activo).HasDefaultValue(true);

                tb.ToTable("EstudianteCurso");
            });
        }
    }
}
