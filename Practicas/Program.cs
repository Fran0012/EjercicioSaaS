

using Practicas;

List<string> codigos50 = new List<string>();
List<string> codigos25 = new List<string>();
List<string> codigos0 = new List<string>();


static Reporte GenerarReporte(List<Transaccion> transacciones, List<string> codigos50, List<string> codigos25)
{
    int count50 = 0;
    int count25 = 0;
    int count0 = 0;

    foreach (Transaccion t in transacciones)
    {
        if (SaberTipoTransaccion(t.Codigo,codigos50,codigos25) == 50)
        {
            count50++;
        }
        if (SaberTipoTransaccion(t.Codigo, codigos50, codigos25) == 25)
        {
            count25++;
        }
        if (SaberTipoTransaccion(t.Codigo, codigos50, codigos25) == 0)
        {
            count0++;
        }
    }


    // generar el reporte

    // Instancio un objeto de clase Reporte
    Reporte reportemensual = new Reporte();

    // Instancio un objeto de clase TransaccionReporte dentro del objeto Reporte
    reportemensual.A = new TransaccionReporte();

    // Asigno los valores a las propiedades del objeto TransaccionReporte
    reportemensual.A.cantidad = count50;
    reportemensual.A.monto = 50;
    reportemensual.A.montoTotal = count50 * reportemensual.A.monto;

    reportemensual.B = new TransaccionReporte();

    reportemensual.B.cantidad = count25;
    reportemensual.B.monto = 25;
    reportemensual.B.montoTotal = count25 * reportemensual.B.monto;

    reportemensual.C = new TransaccionReporte();
    reportemensual.C.cantidad = count0;
    reportemensual.C.monto = 0;
    reportemensual.C.montoTotal = count0 * reportemensual.C.monto;

    return reportemensual;
}


static int SaberTipoTransaccion (string codigo, List<string> codigos50, List<string> codigos25)
{
    if (codigos50.Contains(codigo))
    {
        return 50;
    }
    else if (codigos25.Contains(codigo))
    {
        return 25;
    }
    else
    {
        return 0;
    }
}