using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioTech
{
    public class Cactus : Planta
    {
        public Cactus(int edadDias, int salud)
            : base(edadDias, salud)
        {
        }

        public override string AplicarClima(string clima)
        {
            if (clima == "Lluvioso")
            {
                Salud -= 15;

                return $"El cactus recibió clima lluvioso. Salud actual: {Salud}.";
            }

            if (clima == "Desértico")
            {
                Salud += 15;

                return $"Cactus en su hábitat óptimo. Salud actual: {Salud}.";
            }

            return $"El cactus recibió clima {clima}. Salud actual: {Salud}.";
        }
    }
}