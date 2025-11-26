using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controladora
{
    public class DatosInvalidosException(string mensaje) : Exception(mensaje) { }
    public class MontoNegativoException(string mensaje) : Exception(mensaje) { }
    public class ErrorDeFormatoException(string mensaje) : Exception(mensaje) { }
    public class CancelarOperacionException(string mensaje) : Exception(mensaje) { }

}
