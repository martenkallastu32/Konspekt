namespace VStutvumine
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int arv1 = 0;
            int arv2 = 1;
            arv1 = int.Parse(Console.ReadLine());
            arv2 = int.Parse(Console.ReadLine());
            int summa = arv1 + arv2;
            Console.WriteLine("Liitmistehte tulemus on: " + summa);
            //Console.WriteLine("Hello, World!");
        }
    }
}