using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a word: ");
            string input = Console.ReadLine();

            Stack<char> letters = new Stack<char>();

            foreach (char letter in input)
            {
                if (letters.Count > 0 && letters.Peek() == letter)
                {
                    letters.Pop();
                }
                else
                {
                    letters.Push(letter);
                }
            }
            char[] result = letters.ToArray();
            Array.Reverse(result);

            Console.WriteLine("=============================");
            Console.WriteLine(string.Join(" ", result));
        }
    }
}
