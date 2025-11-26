using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class Movimiento
    {
        public int? ID { get; set; }
        public decimal Monto { get; set; }
        public string? Tipo { get; set; }
        public string? Descripcion { get; set; }
        public DateOnly Fecha { get; set; }
        public int? CuentaCorrienteId { get; set; }
    }
}
