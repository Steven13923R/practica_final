using System;

namespace SistemaBecas.Models
{
    class TipoBeca
    {
        public int IdTipo { get; set; }
        public string Nombre { get; set; }
        public decimal MontoMensual { get; set; }
        public int CupoAnual { get; set; }
        public bool Activo { get; set; }
    }
}