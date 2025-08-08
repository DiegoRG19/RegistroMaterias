using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RegistroMaterias.DTOs;
using RegistroMaterias.Services;

namespace RegistroMaterias.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EstudianteController : ControllerBase
    {
        private readonly EstudianteService _estService;

        public EstudianteController(EstudianteService estService)
        {
            _estService = estService;
        }

        [HttpGet]
        [Route("Estudiantes")]

        public async Task<ActionResult<List<EstudianteDTO>>> GetEstudiantes()
        {
            return Ok(await _estService.GetEstudiantes());
        }

        [HttpGet]
        [Route("Estudiante/{id}")]

        public async Task<ActionResult<EstudianteDTO>> GetEstudianteById(int id)
        {
            return Ok(await _estService.GetEstudianteById(id));
        }

        [HttpPost]
        [Route("EstudianteNuevo")]

        public async Task<ActionResult<EstudianteDTO>> CreateEstudiante(EstudianteDTO estudiante)
        {

            return Ok(await _estService.CreateEstudiante(estudiante));
        }

        [HttpPut]
        [Route("EditarEstudiante")]

        public async Task<ActionResult<EstudianteDTO>> UpdateEstudiante(EstudianteDTO estudiante)
        {
            return Ok(await _estService.UpdateEstudiante(estudiante));
        }

        [HttpDelete]
        [Route("EliminarEstudiante/{id}")]

        public async Task<ActionResult<EstudianteDTO>> DeleteEstudiante(int id)
        {
            return Ok(await _estService.DeleteEstudiante(id));
        }
    }
}
