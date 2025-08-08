using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RegistroMaterias.Context;
using RegistroMaterias.DTOs;
using RegistroMaterias.Models;
using RegistroMaterias.Services;

namespace RegistroMaterias.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProfesorController : ControllerBase
    {
        private readonly ProfesorService _profService;
        public ProfesorController(ProfesorService profService)
        {
            _profService = profService;
        }

        [HttpGet]
        [Route("ListaProfesores")]
        public async Task<ActionResult<List<ProfesorDTO>>> GetProfesores()
        {
           return Ok(await _profService.GetProfesores());
        }

        [HttpGet]
        [Route("Profesor/{id}")]
        public async Task<ActionResult<ProfesorDTO>> GetProfesorById(int id)
        {
            return Ok(await _profService.GetProfesorById(id));
        }

        [HttpPost]
        [Route("ProfesorNuevo")]
        public async Task<ActionResult<string>> CreateProfesor(ProfesorDTO profesor)
        {
            return Ok(await _profService.CreateProfesor(profesor));
        }

        [HttpPut]
        [Route("EditarProfesor")]
        public async Task<ActionResult<ProfesorDTO>> UpdateProfesor(ProfesorDTO profesor)
        {
            return Ok(await _profService.UpdateProfesor(profesor));
        }

        [HttpDelete]
        [Route("EliminarProfesor/{id}")]
        public async Task<ActionResult<ProfesorDTO>> DeleteProfesor(int id)
        {
            return Ok(await _profService.DeleteProfesor(id));
        }
    }
}
