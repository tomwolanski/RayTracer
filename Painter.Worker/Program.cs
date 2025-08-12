using System;
using System.Drawing.Imaging;
using System.IO;
using Akka.Actor;
using Akka.Configuration;

namespace Painter.Worker
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("------------------------------------");
            Console.WriteLine("-             WORKER               -");
            Console.WriteLine("------------------------------------");
            Console.WriteLine();

            var cfg = File.ReadAllText(@"akka.conf");
            using (var system = ActorSystem.Create("painterSystem", ConfigurationFactory.ParseString(cfg)))
            {
                Console.ReadKey();
            }
        
        }
    }
}