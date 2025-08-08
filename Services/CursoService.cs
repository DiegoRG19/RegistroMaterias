using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RegistroMaterias.Context;
using RegistroMaterias.DTOs;
using RegistroMaterias.Models;

namespace RegistroMaterias.Services
{
    public class CursoService
    {
        private readonly AppDbContext _context;

        public CursoService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ActionResult<List<CursoDTO>>> GetCursos()
        {
            var cursosDTO = new List<CursoDTO>();
            var cursosDB = await _context.Cursos
                .Include(c => c.EstudianteCursos)
                    .ThenInclude(ec => ec.Estudiante)
                .ToListAsync();

            foreach (var curso in cursosDB)
            {
                cursosDTO.Add(new CursoDTO
                {
                    IdCurso = curso.IdCurso,
                    NombreCurso = curso.NombreCurso,
                    IdProfesor = curso.IdProfesor,
                    Estudiantes = curso.EstudianteCursos.Select(ec => new EstudianteDTO
                    {
                        IdEstudiante = ec.IdEstudiante,
                        NombreEstudiante = ec.Estudiante.NombreEstudiante,
                        Email = ec.Estudiante.Email
                    }).ToList()
                });
            }

            return cursosDTO;
        }

        public async Task<ActionResult<CursoDTO>> GetCursoById(int id)
        {
            if (id <= 0)
                return new BadRequestObjectResult("El ID del curso debe ser mayor a 0");

            var cursoDB = await _context.Cursos
                .Include(c => c.EstudianteCursos)
                    .ThenInclude(ec => ec.Estudiante)
                .FirstOrDefaultAsync(c => c.IdCurso == id);

            if (cursoDB == null)
                return new NotFoundObjectResult($"No se encontraron Cursos con el Id: {id}");

            var cursoDTO = new CursoDTO
            {
                IdCurso = cursoDB.IdCurso,
                NombreCurso = cursoDB.NombreCurso,
                IdProfesor = cursoDB.IdProfesor,
                Estudiantes = cursoDB.EstudianteCursos.Select(ec => new EstudianteDTO
                {
                    IdEstudiante = ec.IdEstudiante,
                    NombreEstudiante = ec.Estudiante.NombreEstudiante,
                    Email = ec.Estudiante.Email
                }).ToList()
            };

            return cursoDTO;
        }

        public async Task<ActionResult<string>> CreateCurso(CursoDTO curso)
        {
            if (curso == null)
                return new BadRequestObjectResult("Los datos del curso no pueden ser nulos");

            if (string.IsNullOrWhiteSpace(curso.NombreCurso))
                return new BadRequestObjectResult("El nombre del curso es obligatorio");

            if (curso.IdProfesor <= 0)
                return new BadRequestObjectResult("El ID del profesor debe ser mayor a 0");

            var profesorExiste = await _context.Profesores.AnyAsync(p => p.IdProfesor == curso.IdProfesor);
            if (!profesorExiste)
                return new BadRequestObjectResult($"No existe un profesor con el ID: {curso.IdProfesor}");

            var cursoDB = new Curso
            {
                NombreCurso = curso.NombreCurso,
                IdProfesor = curso.IdProfesor
            };

            await _context.Cursos.AddAsync(cursoDB);
            await _context.SaveChangesAsync();

            return $"El curso {curso.NombreCurso} fue creado correctamente con ID: {cursoDB.IdCurso}";
        }

        public async Task<ActionResult<string>> UpdateCurso(CursoDTO curso)
        {
            if (curso == null)
                return new BadRequestObjectResult("Los datos del curso no pueden ser nulos");

            if (curso.IdCurso <= 0)
                return new BadRequestObjectResult("El ID del curso debe ser mayor a 0");

            if (string.IsNullOrWhiteSpace(curso.NombreCurso))
                return new BadRequestObjectResult("El nombre del curso es obligatorio");

            if (curso.IdProfesor <= 0)
                return new BadRequestObjectResult("El ID del profesor debe ser mayor a 0");

            var cursoDB = await _context.Cursos.FirstOrDefaultAsync(c => c.IdCurso == curso.IdCurso);

            if (cursoDB == null)
                return new NotFoundObjectResult($"No se encontró ningún curso con Id: {curso.IdCurso}");

            var profesorExiste = await _context.Profesores.AnyAsync(p => p.IdProfesor == curso.IdProfesor);
            if (!profesorExiste)
                return new BadRequestObjectResult($"No existe un profesor con el ID: {curso.IdProfesor}");

            cursoDB.NombreCurso = curso.NombreCurso;
            cursoDB.IdProfesor = curso.IdProfesor;

            _context.Cursos.Update(cursoDB);
            await _context.SaveChangesAsync();

            return $"El curso {curso.NombreCurso} se actualizó correctamente";
        }

        public async Task<ActionResult<string>> DeleteCurso(int id)
        {
            if (id <= 0)
                return new BadRequestObjectResult("El ID del curso debe ser mayor a 0");

            var cursoDB = await _context.Cursos
                .Include(c => c.EstudianteCursos)
                .FirstOrDefaultAsync(c => c.IdCurso == id);

            if (cursoDB == null)
                return new NotFoundObjectResult($"No se encontró el curso con Id: {id}");

            if (cursoDB.EstudianteCursos.Any())
                return new BadRequestObjectResult($"No se puede eliminar el curso porque tiene estudiantes inscritos");

            _context.Cursos.Remove(cursoDB);
            await _context.SaveChangesAsync();

            return $"Curso con Id: {id} eliminado correctamente";
        }
    }
}
