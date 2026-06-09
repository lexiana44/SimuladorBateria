using System;

namespace SimuladorBateria
{
    class Program
    {
        static void Main(string[] args)
        {
            Bateria bateria = new Bateria();

            int op = 0;

            while (op != 5)
            {
                Console.Clear();

                Console.WriteLine(" SMARTPHONE ");

                Console.WriteLine(bateria.EstadoTexto);

                Console.WriteLine($"Salud bateria: {bateria.SaludBateria}%");

                Console.WriteLine($"Modo ahorro: {(bateria.ModoAhorroEnergia ? "ACTIVO" : "INACTIVO")}");

                Console.WriteLine();

                Console.WriteLine("1- Conectar/desconectar cargador");
                Console.WriteLine("2- Consumir energia");
                Console.WriteLine("3- Abrir app pesada");
                Console.WriteLine("4- Ciclo de carga");
                Console.WriteLine("5- Salir");

                op = Convert.ToInt32(Console.ReadLine());

                string resultado = "";

                switch (op)
                {
                    case 1:

                        resultado = bateria.AlternarCargador();

                        break;

                    case 2:

                        resultado = bateria.ConsumirEnergia();

                        break;

                    case 3:

                        Console.Write("Ingrese consumo: ");
                        int consumo = Convert.ToInt32(Console.ReadLine());

                        resultado = bateria.ConsumirEnergia(consumo);

                        break;

                    case 4:

                        resultado = bateria.CicloDeCarga();

                        break;
                }
            }
        }
    }
}