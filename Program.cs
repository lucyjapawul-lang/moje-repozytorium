using System.Diagnostics;
using System.Reflection;

namespace github;

class Program
{
    static void Main(string[] args)
    {
        for(int i = 1; i <= 5; i++)
        {
            Console.WriteLine(Math.Pow(4, i));
        }
    }
}
