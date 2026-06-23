namespace BioTech
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Planta> plantas = new List<Planta>();

            plantas.Add(new Cactus(120, 80));
            plantas.Add(new Helecho(45, 90, 70));

            string[] climas = { "Seco", "Lluvioso" };

            Console.WriteLine("Simulador BioTech");
            Console.WriteLine("");

            foreach (string clima in climas)
            {
                Console.WriteLine($"Clima: {clima}");

                foreach (Planta planta in plantas)
                {
                    Console.WriteLine(planta.AplicarClima(clima));
                }

                Console.WriteLine();
            }

            Console.WriteLine("");
            Console.WriteLine("Fin de la simulación");

            Console.ReadKey();
        }
    }
}