using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RegistroMaterias.Context;
using RegistroMaterias.DTOs;

namespace RegistroMaterias.Services
{
    public class ProfesorService
    {
        private readonly AppDbContext _context;
        public ProfesorService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ActionResult<List<ProfesorDTO>>> GetProfesores()
        {
            var ProfesoresDTO = new List<ProfesorDTO>();
            var ProfesoresDB = await _context.Profesores.Include(p => p.Cursos).ToListAsync();

            foreach (var profesor in ProfesoresDB)
            {
                ProfesoresDTO.Add(new ProfesorDTO
                {
                    IdProfesor = profesor.IdProfesor,
                    NombreProfesor = profesor.NombreProfesor,
                    Cursos = profesor.Cursos.Select(c => new CursoDTO
                    {
                        IdCurso = c.IdCurso,
                        NombreCurso = c.NombreCurso,
                        IdProfesor = c.IdProfesor
                    }).ToList()
                });
            }
            return ProfesoresDTO;
        }

        public async Task<ActionResult<ProfesorDTO>> GetProfesorById(int id)
        {
            var profesorDTO = new ProfesorDTO();
            var profesorDB = await _context.Profesores.FirstOrDefaultAsync(p => p.IdProfesor == id);

            if (profesorDB == null)
                return new NotFoundObjectResult($"No se encontraron Profesores con el Id: {id}");

            profesorDTO.IdProfesor = profesorDB.IdProfesor;
            profesorDTO.NombreProfesor = profesorDB.NombreProfesor;
            profesorDTO.Cursos = await _context.Cursos
                .Where(c => c.IdProfesor == id)
                .Select(c => new CursoDTO
                {
                    IdCurso = c.IdCurso,
                    NombreCurso = c.NombreCurso,
                    IdProfesor = c.IdProfesor
                }).ToListAsync();
            return profesorDTO; 
        }

        public async Task<ActionResult<string>> CreateProfesor(ProfesorDTO profesor)
        {
            var profesorDB = new Models.Profesor
            {
                NombreProfesor = profesor.NombreProfesor,
                Cursos = profesor.Cursos.Select(c => new Models.Curso
                {
                    IdCurso = c.IdCurso,
                    NombreCurso = c.NombreCurso,
                    IdProfesor = c.IdProfesor
                }).ToList()
            };
            await _context.Profesores.AddAsync(profesorDB);
            await _context.SaveChangesAsync();
            return "Profesor creado correctamente";
        }

        public async Task<ActionResult<string>> UpdateProfesor(ProfesorDTO profesor)
        {
            var profesorDB = await _context.Profesores.FirstOrDefaultAsync(p => p.IdProfesor == profesor.IdProfesor);
            if (profesorDB == null)
                return new NotFoundObjectResult($"No se encontró el Profesor con Id: {profesor.IdProfesor}");
            profesorDB.NombreProfesor = profesor.NombreProfesor;
            profesorDB.Cursos = profesor.Cursos.Select(c => new Models.Curso
            {
                IdCurso = c.IdCurso,
                NombreCurso = c.NombreCurso,
                IdProfesor = c.IdProfesor
            }).ToList();
            _context.Profesores.Update(profesorDB);
            await _context.SaveChangesAsync();
            return "Profesor actualizado correctamente";
        }

        public async Task<ActionResult<string>> DeleteProfesor(int id)
        {
            var profesorDB = await _context.Profesores.FirstOrDefaultAsync(p => p.IdProfesor == id);
            if (profesorDB == null)
                return new NotFoundObjectResult($"No se encontró el Profesor con Id: {id}");
            _context.Profesores.Remove(profesorDB);
            await _context.SaveChangesAsync();
            return "Profesor eliminado correctamente";
        }
    }
}
