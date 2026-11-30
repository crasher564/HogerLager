
namespace HogerLager
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("welcome to higher or lower");
            card gueen = new card();

            List<card> deck = gueen.Initialiseer().Shuffle().ToList();

            foreach (card k in deck)
            {
                Console.WriteLine(k.Printcard());
            }
        }
    }
}
