using System;
namespace nivå2._6
{
    class program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Skriv en text");
            string text = Console.ReadLine();
            Console.WriteLine("Hur många steg år höger ska den flyttas?");
            int steg = int.Parse(Console.ReadLine());
            for (int i = 0; i < text.Length; i++)
            {
                for (int j = 0; j < steg; j++)
                {
                    Console.Write(" ");
                }
                Console.WriteLine(text[i]);
            }
            
        }
    }
}