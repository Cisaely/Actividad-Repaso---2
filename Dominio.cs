using System;

namespace SimuladorPasajes
{
    public class Ruta
    {
        public string Nombre { get; private set; }
        public float DistanciaKm { get; private set; }
        public decimal TarifaBase { get; private set; }

        public Ruta(string nombre, float distanciaKm, decimal tarifaBase)
        {
            Nombre = nombre;
            DistanciaKm = distanciaKm;
            TarifaBase = tarifaBase;
        }
    }

    public abstract class Bus
    {
        public abstract string Categoria { get; }
        public int CapacidadMaxima { get; protected set; }
        public int PasajerosRegistrados { get; protected set; }
        public Ruta RutaAsignada { get; protected set; }

        protected Bus(Ruta rutaAsignada, int capacidadMaxima)
        {
            RutaAsignada = rutaAsignada;
            CapacidadMaxima = capacidadMaxima;
            PasajerosRegistrados = 0;
        }

        public void VenderPasajes(int cantidad)
        {
            if (PasajerosRegistrados + cantidad > CapacidadMaxima)
            {
                throw new InvalidOperationException($"No hay suficientes asientos disponibles en el bus {Categoria}. Disponibles: {GetAsientosDisponibles()}");
            }
            PasajerosRegistrados += cantidad;
        }

        public int GetAsientosDisponibles()
        {
            return CapacidadMaxima - PasajerosRegistrados;
        }

        public abstract decimal CalcularTotalVentas();

        public virtual void ImprimirReporte()
        {
            // El formato ToString("N0") garantiza que los números como '5000' se impriman como '5,000'
            Console.WriteLine($"Auto Bus {Categoria} {PasajerosRegistrados} Pasajeros Ventas {CalcularTotalVentas():N0} quedan {GetAsientosDisponibles()} asientos disponibles");
        }
    }

    public class BusPlatinum : Bus
    {
        // Se preserva la sintaxis literal "Plantinum" solicitada por el usuario
        public override string Categoria => "Plantinum"; 
        
        public decimal PrecioBoleto { get; private set; }

        public BusPlatinum(Ruta ruta, decimal precioBoleto = 1000m) : base(ruta, 22)
        {
            PrecioBoleto = precioBoleto;
        }

        public override decimal CalcularTotalVentas()
        {
            return PasajerosRegistrados * PrecioBoleto;
        }
    }

    public class BusGold : Bus
    {
        public override string Categoria => "Gold";

        public decimal PrecioBoleto { get; private set; }

        public BusGold(Ruta ruta, decimal precioBoleto = 1333.33333333333333333333m) : base(ruta, 15)
        {
            PrecioBoleto = precioBoleto;
        }

        public override decimal CalcularTotalVentas()
        {
            return Math.Round(PasajerosRegistrados * PrecioBoleto);
        }
    }
}
