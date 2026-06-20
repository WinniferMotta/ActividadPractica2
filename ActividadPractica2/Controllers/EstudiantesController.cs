using Microsoft.AspNetCore.Mvc;
using ActividadPractica2.Models;

namespace ActividadPractica2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EstudiantesController : ControllerBase
    {
        private static List<Estudiante> estudiantes =
        new List<Estudiante>()
        {
            new Estudiante
            {
                Id = 1,
                Nombre = "Ana",
                Apellido = "Perez",
                Correo = "ana@ufhec.edu.do",
                Carrera = "Ingenieria de Sistemas",
                Edad = 20,
                Promedio = 85.5m,
                Activo = true
            },

            new Estudiante
            {
                Id = 2,
                Nombre = "Luis",
                Apellido = "Garcia",
                Correo = "luis@gmail.com",
                Carrera = "Software",
                Edad = 22,
                Promedio = 92,
                Activo = true
            }
        };

        // 1. Obtener todos
        [HttpGet]
        public ActionResult<List<Estudiante>> ObtenerTodos()
        {
            return Ok(estudiantes);
        }

        // 2. Obtener por ID
        [HttpGet("{id}")]
        public ActionResult<Estudiante> ObtenerPorId(int id)
        {
            var estudiante = estudiantes.FirstOrDefault(e => e.Id == id);

            if (estudiante == null)
                return NotFound();

            return Ok(estudiante);
        }

        // 3. Crear estudiante
        [HttpPost]
        public ActionResult<Estudiante> Crear(Estudiante estudiante)
        {
            estudiante.Id = estudiantes.Max(e => e.Id) + 1;

            estudiantes.Add(estudiante);

            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = estudiante.Id },
                estudiante);
        }

        // 4. Actualizar estudiante
        [HttpPut("{id}")]
        public IActionResult Actualizar(int id, Estudiante estudianteActualizado)
        {
            var estudiante = estudiantes.FirstOrDefault(e => e.Id == id);

            if (estudiante == null)
                return NotFound();

            estudiante.Nombre = estudianteActualizado.Nombre;
            estudiante.Apellido = estudianteActualizado.Apellido;
            estudiante.Correo = estudianteActualizado.Correo;
            estudiante.Carrera = estudianteActualizado.Carrera;
            estudiante.Edad = estudianteActualizado.Edad;
            estudiante.Promedio = estudianteActualizado.Promedio;
            estudiante.Activo = estudianteActualizado.Activo;

            return NoContent();
        }

        // 5. Eliminar estudiante
        [HttpDelete("{id}")]
        public IActionResult Eliminar(int id)
        {
            var estudiante = estudiantes.FirstOrDefault(e => e.Id == id);

            if (estudiante == null)
                return NotFound();

            estudiantes.Remove(estudiante);

            return NoContent();
        }

        // 6. Buscar por nombre o apellido
        [HttpGet("buscar")]
        public ActionResult<IEnumerable<Estudiante>> Buscar(string texto)
        {
            var resultado = estudiantes.Where(e =>
                e.Nombre.Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                e.Apellido.Contains(texto, StringComparison.OrdinalIgnoreCase));

            return Ok(resultado);
        }

        // 7. Buscar por carrera
        [HttpGet("carrera/{carrera}")]
        public ActionResult<IEnumerable<Estudiante>> BuscarCarrera(string carrera)
        {
            var resultado = estudiantes.Where(e =>
                e.Carrera.Equals(carrera, StringComparison.OrdinalIgnoreCase));

            return Ok(resultado);
        }

        // 8. Aprobados
        [HttpGet("aprobados")]
        public ActionResult<IEnumerable<Estudiante>> Aprobados(decimal promedioMinimo = 70)
        {
            var resultado = estudiantes
                .Where(e => e.Promedio >= promedioMinimo);

            return Ok(resultado);
        }

        // 9. Ordenar
        [HttpGet("ordenar")]
        public ActionResult<IEnumerable<Estudiante>> Ordenar(
            string por = "nombre",
            string direccion = "asc")
        {
            IEnumerable<Estudiante> resultado;

            switch (por.ToLower())
            {
                case "edad":
                    resultado = direccion.ToLower() == "desc"
                        ? estudiantes.OrderByDescending(e => e.Edad)
                        : estudiantes.OrderBy(e => e.Edad);
                    break;

                case "promedio":
                    resultado = direccion.ToLower() == "desc"
                        ? estudiantes.OrderByDescending(e => e.Promedio)
                        : estudiantes.OrderBy(e => e.Promedio);
                    break;

                default:
                    resultado = direccion.ToLower() == "desc"
                        ? estudiantes.OrderByDescending(e => e.Nombre)
                        : estudiantes.OrderBy(e => e.Nombre);
                    break;
            }

            return Ok(resultado);
        }

        // 10. Promedio por rango
        [HttpGet("rango")]
        public ActionResult<IEnumerable<Estudiante>> Rango(
            decimal promedioDesde,
            decimal promedioHasta)
        {
            var resultado = estudiantes.Where(e =>
                e.Promedio >= promedioDesde &&
                e.Promedio <= promedioHasta);

            return Ok(resultado);
        }

        // 11. Estadísticas
        [HttpGet("estadisticas")]
        public IActionResult Estadisticas()
        {
            var total = estudiantes.Count;

            var aprobados = estudiantes.Count(e => e.Promedio >= 70);

            var reprobados = estudiantes.Count(e => e.Promedio < 70);

            var promedioGeneral = estudiantes.Average(e => e.Promedio);

            var mejorPromedio = estudiantes.Max(e => e.Promedio);

            var peorPromedio = estudiantes.Min(e => e.Promedio);

            return Ok(new
            {
                Total = total,
                Aprobados = aprobados,
                Reprobados = reprobados,
                PromedioGeneral = promedioGeneral,
                MejorPromedio = mejorPromedio,
                PeorPromedio = peorPromedio
            });
        }

        // 12. Activar o desactivar estudiante
        [HttpPut("{id}/estado")]
        public IActionResult CambiarEstado(int id, bool activo)
        {
            var estudiante = estudiantes.FirstOrDefault(e => e.Id == id);

            if (estudiante == null)
                return NotFound();

            estudiante.Activo = activo;

            return NoContent();
        }

        // 13. Solo estudiantes activos
        [HttpGet("activos")]
        public IActionResult Activos()
        {
            var activos = estudiantes.Where(e => e.Activo);

            return Ok(activos);
        }
    }
}IServiceProviderIsKeyedService 