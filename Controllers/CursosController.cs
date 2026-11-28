using GestionCursos.Api.Models;
using GestionCursos.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace GestionCursos.Api.Controllers
{
    // Controlador REST para gestionar los cursos en la ruta /api/cursos
    [ApiController]
    [Route("api/[controller]")]
    public class CursosController : ControllerBase
    {
        // Referencia al servicio de cursos inyectado por dependencias
        private readonly CursoService _cursoService;

        // Constructor que recibe CursoService por inyección de dependencias
        public CursosController(CursoService cursoService)
        {
            _cursoService = cursoService;
        }

        // GET /api/cursos -> Devuelve la lista completa de cursos
        [HttpGet]
        public ActionResult<List<Curso>> ObtenerTodos()
        {
            var cursos = _cursoService.ObtenerTodos();
            return Ok(cursos);
        }

        // GET /api/cursos/{id} -> Devuelve un curso por su Id o 404 si no existe
        [HttpGet("{id}")]
        public ActionResult<Curso> ObtenerPorId(int id)
        {
            var curso = _cursoService.ObtenerPorId(id);

            if (curso == null)
            {
                return NotFound();
            }

            return Ok(curso);
        }

        // POST /api/cursos -> Crea un nuevo curso y devuelve 201 apuntando al GET por id
        [HttpPost]
        public ActionResult<Curso> Crear(Curso curso)
        {
            var cursoCreado = _cursoService.Agregar(curso);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = cursoCreado.Id }, cursoCreado);
        }

        // PUT /api/cursos/{id} -> Actualiza un curso existente; devuelve 204 o 404 si no existe
        [HttpPut("{id}")]
        public IActionResult Actualizar(int id, Curso curso)
        {
            var actualizado = _cursoService.Actualizar(id, curso);

            if (!actualizado)
            {
                return NotFound();
            }

            return NoContent();
        }

        // DELETE /api/cursos/{id} -> Elimina un curso; devuelve 204 o 404 si no existe
        [HttpDelete("{id}")]
        public IActionResult Eliminar(int id)
        {
            var eliminado = _cursoService.Eliminar(id);

            if (!eliminado)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
