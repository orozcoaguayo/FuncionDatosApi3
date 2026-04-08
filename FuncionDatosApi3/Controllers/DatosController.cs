using FuncionDatosApi3.Models;
using FuncionDatosApi3.Services;
using Microsoft.AspNetCore.Mvc;

namespace FuncionDatosApi3.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DatosController : ControllerBase
    {
        private readonly IFusionService _service;

        public DatosController(IFusionService service)
        {
            _service = service;
        }

        /// <summary>
        /// Obtener todos los elementos.
        /// </summary>
        [HttpGet]
        public IActionResult ObtenerTodos()
        {
            var lista = _service.GetAll();
            return Ok(lista);
        }

        /// <summary>
        /// Obtener un elemento por su identificador.
        /// </summary>
        [HttpGet("{id}")]
        public IActionResult ObtenerPorId(int id)
        {
            if (id <= 0)
                return BadRequest("El identificador debe ser mayor que 0.");

            var item = _service.GetById(id);
            if (item == null)
                return NotFound();

            return Ok(item);
        }

        /// <summary>
        /// Crear un nuevo elemento.
        /// </summary>
        [HttpPost]
        public IActionResult Crear([FromBody] DataItem item)
        {
            if (item == null)
                return BadRequest("El elemento no puede ser nulo.");

            if (string.IsNullOrWhiteSpace(item.Name))
                return BadRequest("El nombre es obligatorio.");

            _service.Add(item);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = item.Id }, item);
        }

        /// <summary>
        /// Actualizar un elemento existente.
        /// </summary>
        [HttpPut("{id}")]
        public IActionResult Actualizar(int id, [FromBody] DataItem item)
        {
            if (item == null)
                return BadRequest("El elemento no puede ser nulo.");

            if (id != item.Id)
                return BadRequest("El id en la ruta y en el cuerpo deben coincidir.");

            var actualizado = _service.Update(item);
            if (!actualizado)
                return NotFound();

            return Ok(item);
        }

        /// <summary>
        /// Eliminar un elemento por id.
        /// </summary>
        [HttpDelete("{id}")]
        public IActionResult Eliminar(int id)
        {
            if (id <= 0)
                return BadRequest("El identificador debe ser mayor que 0.");

            var eliminado = _service.Delete(id);
            if (!eliminado)
                return NotFound();

            return NoContent();
        }

        /// <summary>
        /// Guardar los datos en un archivo JSON. Recibe la ruta en el cuerpo.
        /// </summary>
        [HttpPost("guardar")]
        public IActionResult GuardarEnArchivo([FromBody] string ruta)
        {
            if (string.IsNullOrWhiteSpace(ruta))
                return BadRequest("La ruta no puede estar vacía.");

            var exito = _service.GuardarArchivo(ruta);
            if (!exito)
                return StatusCode(500, "Error al guardar el archivo.");

            return Ok(new { Ruta = ruta });
        }

        /// <summary>
        /// Cargar los datos desde un archivo JSON. Recibe la ruta en el cuerpo.
        /// </summary>
        [HttpPost("cargar")]
        public IActionResult CargarDesdeArchivo([FromBody] string ruta)
        {
            if (string.IsNullOrWhiteSpace(ruta))
                return BadRequest("La ruta no puede estar vacía.");

            var exito = _service.CargarArchivo(ruta);
            if (!exito)
                return StatusCode(500, "Error al cargar el archivo o archivo no existe.");

            return Ok(new { Ruta = ruta });
        }
    }
}
