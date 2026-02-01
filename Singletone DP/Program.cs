namespace Singletone_DP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            GCard gCard = GCard.GetGCard;
            gCard.Data = 10;
            GCard gCard1 = GCard.GetGCard;
            Console.WriteLine(gCard1.Data);
        }
    }
}
