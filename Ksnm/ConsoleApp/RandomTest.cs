namespace ConsoleApp;

using Ksnm.Randoms;

internal class RandomTest
{
    public static void Run()
    {
        // Xorshift32
        {
            Console.WriteLine("Xorshift32");
            var rng = new Xorshift32(123456);
            for (int i = 0; i < 100; i++)
            {
                Console.WriteLine(rng.Next(0, 101));
            }
        }
        // Xorshift8
        {
            Console.WriteLine("Xorshift8");
            var rng = new Xorshift8(1);
            for (int i = 0; i <= 512; i++)
            {
                Console.WriteLine($"{rng.Generate()}");
            }
            Console.WriteLine("----");
            for (int i = 0; i < 100; i++)
            {
                Console.WriteLine(rng.Next(0, 101));
            }
        }
    }
}