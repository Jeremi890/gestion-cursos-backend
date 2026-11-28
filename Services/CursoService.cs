using GestionCursos.Api.Models;

namespace GestionCursos.Api.Services
{
    // Servicio encargado de gestionar los cursos en memoria (sin base de datos)
    public class CursoService
    {
        // Lista privada en memoria con 3 cursos iniciales de ejemplo
        private readonly List<Curso> _cursos = new()
        {
            new Curso
            {
                Id = 1,
                Nombre = "Desarrollo Web con Angular",
                Docente = "Ing. Carlos Mendoza",
                Activo = true
            },
            new Curso
            {
                Id = 2,
                Nombre = "APIs REST con ASP.NET Core",
                Docente = "Ing. María López",
                Activo = true
            },
            new Curso
            {
                Id = 3,
                Nombre = "Arquitectura y Patrones de Software",
                Docente = "Ing. Andrés Paredes",
                Activo = false
            }
        };

        // Contador privado para generar el siguiente Id de forma automática
        private int _siguienteId = 4;

        // Devuelve la lista completa de cursos registrados
        public List<Curso> ObtenerTodos()
        {
            return _cursos;
        }

        // Busca y devuelve un curso por su Id, o null si no existe
        public Curso? ObtenerPorId(int id)
        {
            return _cursos.FirstOrDefault(c => c.Id == id);
        }

        // Asigna un nuevo Id, agrega el curso a la lista y lo devuelve
        public Curso Agregar(Curso curso)
        {
            curso.Id = _siguienteId;
            _siguienteId++;
            _cursos.Add(curso);
            return curso;
        }

        // Actualiza los datos de un curso existente; devuelve true si lo encontró o false si no existe
        public bool Actualizar(int id, Curso curso)
        {
            var cursoExistente = ObtenerPorId(id);

            if (cursoExistente == null)
            {
                return false;
            }

            cursoExistente.Nombre = curso.Nombre;
            cursoExistente.Docente = curso.Docente;
            cursoExistente.Activo = curso.Activo;

            return true;
        }

        // Elimina un curso por su Id; devuelve true si se eliminó o false si no existe
        public bool Eliminar(int id)
        {
            var cursoExistente = ObtenerPorId(id);

            if (cursoExistente == null)
            {
                return false;
            }

            _cursos.Remove(cursoExistente);
            return true;
        }
    }
}
