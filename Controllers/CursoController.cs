using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using RegistroMaterias.Context;
using RegistroMaterias.Services;

namespace RegistroMaterias.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CursoController : ControllerBase
    {
        private readonly CursoService _cursoService;

        public CursoController(CursoService cursoService)
        {
            _cursoService = cursoService;
        }

        [HttpGet]
        [Route("Cursos")]
        public async Task<ActionResult> GetCursos()
        {
            return Ok(await _cursoService.GetCursos());
        }

        [HttpGet]
        [Route("Curso/{id}")]
        public async Task<ActionResult> GetCursoById(int id)
        {
            return Ok(await _cursoService.GetCursoById(id));
        }

        [HttpPost]
        [Route("CursoNuevo")]
        [Authorize(Policy = "ProfesorOnly")]
        public async Task<ActionResult> CreateCurso(DTOs.CursoDTO curso)
        {
            return Ok(await _cursoService.CreateCurso(curso));
        }

        [HttpPut]
        [Route("EditarCurso")]
        [Authorize(Policy = "ProfesorOnly")]
        public async Task<ActionResult> UpdateCurso(DTOs.CursoDTO curso)
        {
            return Ok(await _cursoService.UpdateCurso(curso));
        }

        [HttpDelete]
        [Route("EliminarCurso/{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult> DeleteCurso(int id)
        {
            return Ok(await _cursoService.DeleteCurso(id));
        }

    }
}
