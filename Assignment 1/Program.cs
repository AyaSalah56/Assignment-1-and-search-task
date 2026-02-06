namespace Assignment_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("What is the number of small carpets ?");
            int smallCarpets = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("What is the number of large carpets ?");
            int largeCarpets = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("price per small carpets is $25");
            Console.WriteLine("price per large carpets is $35");

            int totalOfSmallCarpet = Convert.ToInt32(smallCarpets * 25);
            int totalOfLargeCarpet = Convert.ToInt32(largeCarpets * 35);

            int cost = totalOfSmallCarpet + totalOfLargeCarpet;
            Console.WriteLine($"cost : {cost} $");

            double tax = Convert.ToDouble(cost) * 6/100  ;

            double totalEstimate = tax + cost;

            Console.WriteLine($"tax : {tax} $");

            Console.WriteLine("================================================");

            Console.WriteLine($"total Estimate : {totalEstimate} $");
            Console.WriteLine("this estimate is valid for 30 days");




        }
    }
}
