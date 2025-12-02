using System;
namespace Uppgift_3._5
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("skriv in ett tal");
            int tal = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Skriv ett till tal");
            int tal2 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Välj ett räknesätt");
            Console.WriteLine("1. Addition");
            Console.WriteLine("2. Subtraktion");
            Console.WriteLine("3. Multiplikation");
            Console.WriteLine("4. Division");
            int val = int.Parse (Console.ReadLine());
            switch (val)
            {
                case 1:
                    Console.WriteLine("Resultat: " + ( tal + tal2));
                    break;
                    case 2:
                    Console.WriteLine("Resultat: " + ( tal - tal2));
                    break;
                    case 3:
                    Console.WriteLine("Resultat: " + ( tal * tal2));
                    break;
                    case 4:
                    Console.WriteLine("Resultat: " +  ( tal / tal2));
                    break;
            }
  
        }
    }
}
