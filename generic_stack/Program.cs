using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace generic_stack
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stack<string> sk = new Stack<string>();
            sk.Push("maldini");
            sk.Push("kaka");
            sk.Push("carlos");
            sk.Push("messi");
            sk.Push("ronaldo");

            Console.WriteLine("Number of elemets in the stack");
            foreach (var item in sk)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine("After poping the element from stack  " + sk.Pop());
            foreach (var item in sk)
            {
                Console.WriteLine(item);
            }


            Console.WriteLine("After peeking  the element from stack  " + sk.Peek());
            foreach (var item in sk)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine("Total number of elements from the stack  " + sk.Count);
            sk.Clear();
            Console.WriteLine("Total number of elements from the stack  " + sk.Count);

        }
    }
}
