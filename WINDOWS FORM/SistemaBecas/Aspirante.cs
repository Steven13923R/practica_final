using System;

namespace SistemaBecas.Models
{
    class Aspirante
    {
        public int IdAspirante { get; set; }
        public string DUI { get; set; }
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string Sexo { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }
        public string InstitucionEstudio { get; set; }
        public decimal Promedio { get; set; }
        public decimal IngresoFamiliar { get; set; }
        public int IdTipo { get; set; }
        public DateTime FechaRegistro { get; set; }
    }
}