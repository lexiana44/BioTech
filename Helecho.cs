using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioTech
{
    public class Helecho : Planta
    {
        public int HumedadRequerida { get; set; }

        public Helecho(int edadDias, int salud, int humedadRequerida)
            : base(edadDias, salud)
        {
            HumedadRequerida = humedadRequerida;
        }

        public override string AplicarClima(string clima)
        {
            if (clima == "Seco")
            {
                Salud -= 20;

                return $"El helecho requiere riego urgente. Salud actual: {Salud}.";
            }

            if (clima == "Lluvioso")
            {
                Salud += 10;

                return $"El helecho recibió suficiente humedad. Salud actual: {Salud}.";
            }

            return $"El helecho recibió clima {clima}. Salud actual: {Salud}.";
        }
    }
}