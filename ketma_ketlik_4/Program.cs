using System;
using System.Collections.Generic;

namespace ketma_ketlik_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
           //1-topahoriq
            List<char> list = new List<char>() { 'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J', 'K', 'L', 'M', 'N', 'O', 'P', 'Q', 'R', 'S', 'T', 'U', 'V', 'W', 'X', 'Y', 'Z' };
           
            string input = Console.ReadLine();
            if(list.IndexOf(Convert.ToChar(input))!=-1) Console.WriteLine("Ha");
            else Console.WriteLine("Yo'q");


            //2-topshiriq
            Console.WriteLine("Dasturlash yoqadimi? (H/Y)");
            string javob = Console.ReadLine();

            if(javob !="H") Console.WriteLine("Ajoyib!");
            else Console.WriteLine("Afsus!");


            //3-topshiriq
            Console.WriteLine("Ismingizni kiriting");
            string ism = Console.ReadLine();
            Console.WriteLine(ism[0]);
        }
    }
}
