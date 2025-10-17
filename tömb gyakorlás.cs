using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SHJ___fgvny
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] tomb = new int[100];
            Random random = new Random();
            for (int i = 0; i < tomb.Length; i++)
            {
                tomb[i] = random.Next(50, 101);
            }
            for (int i = 0; i < tomb.Length; i++)
            {
                Console.Write($"{tomb[i]}|");
            }
            /*
            Console.WriteLine("-");
            Console.WriteLine(string.Join(" ", tomb));*/
            int összeg = 0;
            for (int i = 0; i < tomb.Length; i++)
            {
                összeg += tomb[i];
            }
            Console.WriteLine($"A számok összege:{összeg}");

            double átlag = (double)összeg / tomb.Length;
            Console.WriteLine($"Átlag:{átlag}");
            //11 osztható
            bool van = false;
            for (int i = 0; i < tomb.Length; i++)
            {
                if (tomb[i] % 11 == 0) { van = true; break; }
            }
            Console.WriteLine((van ? "Van 11 osztató" : "Nincs 11 osztható") + " a tönbben");
            //első átlagnál kissebb elem
            int index = 0;
            for (int i = 0; i < tomb.Length; i++)
            {
                if (tomb[i] < átlag)
                {
                    index = i;
                    break;
                }
            }
            Console.WriteLine($"A {tomb[index]} szám kisebb mint az átlag {index}, indexben");

            Console.WriteLine("adj meg egy számot");
            int Mszám = int.Parse(Console.ReadLine());
            bool szám = false;
            for (int i = 0; i < tomb.Length; i++)
            {
                if (tomb[i] == Mszám) { szám = true; break; }
            }
            Console.WriteLine((szám ? "vann ilyen szám" : "Nincs ilyen szám") + " a felsorolásban");

            int Dbössz = 0;
            for (int i = 0; i < tomb.Length; i++)
            {
                if (i>70 && i <80)
                Dbössz += 1;
            }
            Console.WriteLine($"70 és 80 között {Dbössz} db szám van");

            List<int> páros = new List<int>();
            for (int i = 0; i < tomb.Length; i++)
            {
                if (tomb[i] % 2 == 0)
                {
                    páros.Add(tomb[i]);
                }
            }
            Console.WriteLine(string.Join(" ", páros));

            for (int i = 0; i < tomb.Length - 1; i++)
            {
                Console.Write(Math.Abs(tomb[i] - tomb[i + 1]) + ",");
            }
            int max = tomb[0];
            int min = tomb[0];
            for (int i = 1; i < tomb.Length; i++)
            {

                if (tomb[i] > max)
                    max = tomb[i];
                if (tomb[i] < min)
                    min = tomb[i];
            }
            Console.WriteLine($"legnagyobb:{max} \nLegkisebb{min}");
            Console.WriteLine($"Terjedelem:{max - min}");
            int maxi = 0, mini = 0;
            for (int i = 1; i < tomb.Length; i++)
            {

                if (tomb[i] > tomb[maxi])
                    max = tomb[i];
                if (tomb[i] < tomb[mini])
                    min = tomb[i];
            }
            Console.WriteLine($"Legnagyobb index:{maxi} \nLegkisebb index:{mini}");

            Console.WriteLine("Generálunk számokat 100 és 200 közötti páros számokat 10 db-ot");
            for (int i = 0; i < tomb.Length; i++) {
                Console.Write(random.Next(50, 101) * 2); }
            Console.WriteLine("generálunk 5-6 közötti valóst");
            for (int i = 0; i < 10; i++) {
                Console.WriteLine((5+random.NextDouble()));
            }
            Console.WriteLine("genetáálunk 3.1 és 3.7 köztti szám, 10 db");
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine(3.1 + random.NextDouble()*0.6);
            }
            int[] tomb3 = new int[10];
            random = new Random();
            for (int i = 0; i < 10; i++)
            {
                tomb3[i] = 12 + random.Next(588 / 3) * 3;
            }
            Console.WriteLine(string.Join(",",tomb3));
            Console.WriteLine("\n");
            int[] tomb6 = new int[10];
            random = new Random();
            for (int i = 0; i < 10; i++)
            {
                tomb6[i] = 12 + random.Next(588 / 6) * 6;
            }
            Console.WriteLine(string.Join(",", tomb6));

            int max3 = 0;
            int max6 = 0;
            for (int i = 1; i < tomb3.Length; i++)
            {

                if (tomb3[i] > tomb3[max3])
                    max3 = i;
                if (tomb6[i] > tomb6[max6])
                    max6 = i;
            }
            Console.WriteLine($"A legnagyobb index:{max6} \n");

            if (tomb3[max] > tomb6[max6])
                Console.WriteLine($"A haromtömbsorok tömbben van a legnagyobb szám és {max3} indexben");
            else if (tomb3[max] < tomb6[max6]) Console.WriteLine($"A hattömbszörös tömbben van a legnagyobb szám és {max6} indexben");
            else Console.WriteLine("Egyenlők")
        }
    }
}
