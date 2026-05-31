namespace HomersekletProjekt 
{
    internal static class Program 
    { 
        public static void Run() 
        {
            var mero = new HomersekletMero();
            mero.Hozzaad(10);
            mero.Hozzaad(-5);
            Console.WriteLine($"Count: {mero.MeresekSzama()}");
            Console.WriteLine($"Has frost: {mero.VanFagy()}");
            Console.WriteLine($"Has heatwave: {mero.VanKanikula()}");
            Console.WriteLine($"Max: {mero.Maximum()}");
        }
    }
}