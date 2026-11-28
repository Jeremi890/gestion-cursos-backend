namespace GestionCursos.Api.Models
{
    // Modelo que representa un curso en el sistema
    public class Curso
    {
        // Identificador único del curso
        public int Id { get; set; }

        // Nombre o título del curso
        public string Nombre { get; set; } = string.Empty;

        // Nombre del docente que imparte el curso
        public string Docente { get; set; } = string.Empty;

        // Indica si el curso se encuentra activo
        public bool Activo { get; set; }
    }
}
