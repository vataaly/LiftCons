using System;
using System.Collections.Generic;
using System.IO;

namespace Lift
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Lift> lista = new List<Lift>();

            string[] sorok = File.ReadAllLines("lift.txt");

            foreach (var sor in sorok)
            {
                string[] adat = sor.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                string datum = adat[0];
                int indul = int.Parse(adat[2]);

                lista.Add(new Lift(datum, int.Parse(adat[1]), indul, int.Parse(adat[3])));
            }

            // 3. feladat
            Console.WriteLine("3. feladat:");
            Console.WriteLine($"Összes lifthasználat: {lista.Count}");

            // 4. feladat
            Console.WriteLine("4. feladat:");
            string elso = lista[0].datum;
            string utolso = lista[lista.Count - 1].datum;

            Console.WriteLine($"Időszak: {elso} - {utolso}");

            // 5. feladat
            Console.WriteLine("5. feladat:");

            int max = 0;

            foreach (var lift in lista)
            {
                if (lift.cel > max)
                {
                    max = lift.cel;
                }
            }

            Console.WriteLine($"Célszint max: {max}");

            // 6. feladat
            Console.WriteLine("6. feladat:");

            int kartya = 5;
            int cel = 5;

            Console.Write("Kártya száma: ");
            try
            {
                kartya = int.Parse(Console.ReadLine());
            }
            catch
            {
                kartya = 5;
            }

            Console.Write("Célszint száma: ");
            try
            {
                cel = int.Parse(Console.ReadLine());
            }
            catch
            {
                cel = 5;
            }

            // 7. feladat
            Console.WriteLine("7. feladat:");

            bool volt = false;

            foreach (var lift in lista)
            {
                if (lift.kartya == kartya && lift.cel == cel)
                {
                    volt = true;
                    break;
                }
            }

            if (volt)
            {
                Console.WriteLine($"A(z) {kartya}. kártyával utaztak a(z) {cel}. emeletre!");
            }
            else
            {
                Console.WriteLine($"A(z) {kartya}. kártyával nem utaztak a(z) {cel}. emeletre!");
            }

            // 8. feladat
            Console.WriteLine("8. feladat: Statisztika");

            Dictionary<string, int> stat = new Dictionary<string, int>();

            foreach (var lift in lista)
            {
                if (!stat.ContainsKey(lift.datum))
                {
                    stat[lift.datum] = 0;
                }

                stat[lift.datum]++;
            }

            foreach (var nap in stat)
            {
                Console.WriteLine($"{nap.Key} - {nap.Value}x");
            }

            Console.ReadKey();
        }
    }
}