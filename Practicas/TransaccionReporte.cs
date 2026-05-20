using System;
using System.Collections.Generic;
using System.Text;

namespace Practicas
{
    public class TransaccionReporte
    {
        public int cantidad { get; set; }
        public double monto { get; set; }

        // Método para calcular el monto total de la transacción
        public double montoTotal()
        {
            return cantidad * monto;
        }
    }
}
