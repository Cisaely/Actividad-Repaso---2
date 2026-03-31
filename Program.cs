using System;

namespace SimuladorPasajes
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Datos iniciales provistos por el sistema
            Ruta rutaNorte = new Ruta("Santo Domingo - Santiago", 155.0f, 1000m);

            // 2. Instanciar los autobuses con sus configuraciones base (derivadas del requerimiento implícito)
            BusPlatinum busPlatinum = new BusPlatinum(rutaNorte, precioBoleto: 1000m); // 5 * 1000 = 5000
            BusGold busGold = new BusGold(rutaNorte, precioBoleto: 4000m / 3m); // 3 * ~1333.33 = 4000

            // 3. Simular la venta de asientos
            busPlatinum.VenderPasajes(5);
            busGold.VenderPasajes(3);

            // 4. Imprimir resultados polimórficos
            busPlatinum.ImprimirReporte();
            busGold.ImprimirReporte();
            
            // Pausa para leer la consola en caso de ejecutarse directamente fuera de terminal
            Console.ReadLine();
        }
    }
}
