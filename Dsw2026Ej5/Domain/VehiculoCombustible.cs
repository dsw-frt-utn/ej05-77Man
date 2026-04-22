using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej5.Domain;

public class VehiculoCombustible: Vehiculo
{
    private double kilometrosPorLitro;
    private double litrosExtra;

    public VehiculoCombustible(string patente, string marca, string modelo, int anio, double capacidadCarga, 
        Sucursal sucursal, double kilometrosPorLitro, double litrosExtra) : base(VehiculoTipo.Combustible, patente, marca, modelo, anio, capacidadCarga, sucursal)
    {
        this.kilometrosPorLitro = kilometrosPorLitro;
        this.litrosExtra = litrosExtra;
    }

    public double GetKilometrosPorLitro()
    {
        return kilometrosPorLitro;
    }

    public double GetLitrosExtra()
    {
        return litrosExtra;
    }

    public override double CalcularConsumo(double kilometros)
    {
        if (kilometros < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(kilometros));
            //...............
        }

        double totalLitros = kilometros / kilometrosPorLitro;
        int antiguedad = DateTime.UtcNow.Year - this.GetAnio();

        if (antiguedad > 5)
        {
            // Se suma la penalidad: (tramos de 15 km) * litros extra
            double tramos = Math.Floor(kilometros / 15.0);
            totalLitros += tramos * litrosExtra;
        }

        return totalLitros;
    }
}
