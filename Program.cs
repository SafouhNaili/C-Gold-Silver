// Gold & Silver App

namespace MetalsPortfolio
{
    internal static class Program
    {
        static void Main(string[] args)
        {
            // the price of gold/silver
            const double GoldSpotPrice = 4200.00; // 11-12-25
            const double SilverSpotPrice = 53.00; // 11-12-25

            // title
            Console.WriteLine("\n             Welcome to Gold & Silver Portfolio!\n");

            // ask user for their name and default to "Guest" if blank
            Console.Write("Your name please: ");
            var name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name)) name = "Guest"; // default name
            Console.WriteLine($"\nThanks, {name}! Welcome to your personal metals net worth calculator.\n");

            // ask user for gold in oz
            Console.Write("How much Gold do you own in ounces: \n");
            double goldOz = Convert.ToDouble(Console.ReadLine());
            double goldValue = goldOz * GoldSpotPrice;

            if (goldOz > 0)
            {
                Console.WriteLine($"\nGreat, {goldOz} ounces of Gold is awesome!\n");
                Console.WriteLine($"That's worth about ${goldValue:F2}!!!\n");
            }
            else
            {
                Console.WriteLine("\nThat's fine.\n");
            }

            // ask user for silver in oz
            Console.Write("How much Silver do you own in ounces: \n");
            double silverOz = Convert.ToDouble(Console.ReadLine());
            double silverValue = silverOz * SilverSpotPrice;

            if (silverOz > 0)
            {
                Console.WriteLine($"\nWow, {silverOz} ounces of Silver is fantastic!\n");
                Console.WriteLine($"That's worth about ${silverValue}!!!\n");
            }
            else
            {
                Console.WriteLine("\nThat's fine.\n");
            }

            // value and ratio
            double totalValue = goldValue + silverValue;
            Console.WriteLine($"That comes out to a total of ${totalValue} in metals.\n");

      // Gold to silver ratio by ounces (1 oz gold : X oz silver)
      if (goldOz > 0 && silverOz > 0)
      {
        double goldToSilverRatio = silverOz / goldOz;
        Console.WriteLine($"That's a Gold to Silver ratio of 1 : {goldToSilverRatio}.\n");
      }
      else if (goldOz <= 0 && silverOz > 0)
      {
        Console.WriteLine("Gold to Silver ratio: 0 : 1 (no gold).\n");
      }
      else if (goldOz > 0 && silverOz <= 0)
      {
        Console.WriteLine("Gold to Silver ratio: 1 : 0 (no silver).\n");
      }
      else
      {
        Console.WriteLine("Gold to Silver ratio: N/A (no metals entered).\n");
      }
      Console.WriteLine("Thanks for coming! Bye\n");
        }
    }
}