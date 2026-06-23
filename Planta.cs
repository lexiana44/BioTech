using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioTech
{
    public class Planta
    {
        private int _salud;

        public int EdadDias { get; set; }

        public int Salud
        {
            get { return _salud; }
            set
            {
                if (value < 0)
                {
                    _salud = 0;
                }
                else if (value > 100)
                {
                    _salud = 100;
                }
                else
                {
                    _salud = value;
                }
            }
        }

        public Planta(int edadDias, int salud)
        {
            EdadDias = edadDias;
            Salud = salud;
        }

        public virtual string AplicarClima(string clima)
        {
            return $"La planta recibió clima {clima}. Salud actual: {Salud}.";
        }
    }
}