using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuardraticEquation
{
    internal class Program
    {
        static void Main(string[] args)
        {
			try
			{
                int[] arguments = new int[3];

                for (int i = 0; i < arguments.Length; i++)
                {
                    arguments[i] = int.Parse(args[i]);
                }

                int discriminant = arguments[0] * arguments[0] - 4 * arguments[1] * arguments[2];

                if (discriminant > 0)
                {
                    double[] root = new double[2];

                    int rootDiscriminant = 0;

                    for (int i = 0; i * i != discriminant; i++)
                    {
                        rootDiscriminant = i;
                    }

                    root[0] = (-arguments[1] + rootDiscriminant) / (2 * arguments[0]);
                    root[1] = (-arguments[1] - rootDiscriminant) / (2 * arguments[0]);

                    Console.WriteLine($"1 корень -> {root[0]}\n" + $"2 корень -> {root[1]}\n");
                    Console.WriteLine(discriminant + "\n" + rootDiscriminant);
                }
                else if (discriminant == 0)
                {
                    double root = -arguments[1] / (2 * arguments[0]);
                    Console.WriteLine($"Дискреминент = 0, есть только один корень -> " + root + "\n");
                }
                else
                {
                    Console.WriteLine("У уровнения нет корней\n");
                }
                
            }
			catch (Exception)
			{
                Console.WriteLine("Ввод -> a b c, все числа должны быть целыми!\n");
			}
        }
    }
}
