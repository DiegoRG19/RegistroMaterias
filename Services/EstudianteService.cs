using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RegistroMaterias.Context;
using RegistroMaterias.DTOs;
using RegistroMaterias.Models;

namespace RegistroMaterias.Services
{
    public class EstudianteService
    {
        private readonly AppDbContext _context;
        public EstudianteService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<EstudianteDTO>> GetEstudiantes()
        {
            var EstudiantesDTO = new List<EstudianteDTO>();
            var EstudiantesDB = await _context.Estudiantes.ToListAsync();

            foreach (var estudiante in EstudiantesDB)
            {
                EstudiantesDTO.Add(new EstudianteDTO
                {
                    IdEstudiante = estudiante.IdEstudiante,
                    NombreEstudiante = estudiante.NombreEstudiante,
                    Email = estudiante.Email
                });
            }

            return EstudiantesDTO;
        }
        
        public async Task<ActionResult<EstudianteDTO>> GetEstudianteById(int id)
        {
            var EstudianteDTO = new EstudianteDTO();
            var EstudianteDB = await _context.Estudiantes.FirstOrDefaultAsync(e => e.IdEstudiante == id);
            
            if (EstudianteDB == null)
                return new NotFoundObjectResult($"No se encontró el estudiante con Identificación: {id}");
                        
            EstudianteDTO.IdEstudiante = EstudianteDB.IdEstudiante;
            EstudianteDTO.NombreEstudiante = EstudianteDB.NombreEstudiante;
            EstudianteDTO.Email = EstudianteDB.Email;
            
            return EstudianteDTO;
        }

        public async Task<ActionResult<string>> CreateEstudiante(EstudianteDTO estudiante)
        {
            var estudianteDB = new Estudiante
            {
                NombreEstudiante = estudiante.NombreEstudiante,
                Email = estudiante.Email
            };

            await _context.Estudiantes.AddAsync(estudianteDB);
            await _context.SaveChangesAsync();

            return "Estudiante agregado correctamente";
        }

        public async Task<ActionResult<string>> UpdateEstudiante(EstudianteDTO estudiante)
        {
            var estudianteDB = await _context.Estudiantes
                .FirstOrDefaultAsync(e => e.IdEstudiante == estudiante.IdEstudiante);

            estudianteDB.NombreEstudiante = estudiante.NombreEstudiante;
            estudianteDB.Email = estudiante.Email;
            _context.Estudiantes.Update(estudianteDB);
            await _context.SaveChangesAsync();
            return "Estudiante actualizado correctamente";
        }

        public async Task<ActionResult<string>> DeleteEstudiante(int id)
        {
            var estudianteDB = await _context.Estudiantes
                .FirstOrDefaultAsync(e => e.IdEstudiante == id);

            _context.Estudiantes.Remove(estudianteDB);
            await _context.SaveChangesAsync();

            if (estudianteDB == null) 
                return new NotFoundObjectResult($"No se encontró el estudiante con Identificación: {id}");

            return "Estudiante eliminado correctamente";
        }
    }
}
