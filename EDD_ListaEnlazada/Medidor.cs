using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace EDD_ListaEnlazada
{
    internal class Medidor
    {
        //Recibe un cronometro y devuelve el tiempo
        public static string Formatear(Stopwatch reloj)
        {
            //Total en nanosegundos
            double nsDecimal = reloj.ElapsedTicks * 1000000000.0 / Stopwatch.Frequency;
            long nsTotales = (long)nsDecimal;

            long minutos = (long)reloj.Elapsed.TotalMinutes;
            long seundos = reloj.Elapsed.Seconds;
            long milisegundos = reloj.Elapsed.Milliseconds;
            long nanosegundos = nsTotales % 1000000;

            return minutos + "min, " + seundos + " seg, " + milisegundos + " ms, " + nanosegundos + " ns (Total: " + nsTotales + " ns)";
        }
    }
}
