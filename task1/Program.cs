using System;


namespace task1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine(" Tarek`s Carpet Cleaning Service : \n");

            Console.WriteLine(" Charges : ");
            Console.WriteLine(" 1- $25  per small ");
            Console.WriteLine(" 2- $30  per large  ");
            Console.WriteLine(" Sales Tax Rate is 6%  ");
            Console.WriteLine(" Estimates are valied for 30 Day`s  ");


            Console.WriteLine(" Number of small carpets ? ");
            int ns = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine(" Number of large carpets ? ");
            int nl = Convert.ToInt32(Console.ReadLine());

            int small = 25;
            int big = 30;

            int totalsmall = small * ns;

            int totalbig = big * nl;

            int totalprice = totalsmall + totalbig;

            double tax = totalprice * 0.06;

            double total = totalprice + tax;

            Console.WriteLine($" price per small room  : $25 ");
            Console.WriteLine($" price per large room : $30  ");
            Console.WriteLine($" cost : ${totalprice}");
            Console.WriteLine($" Tax : ${tax} ");

            Console.WriteLine("________________________________________________ ");

            Console.WriteLine($" Total estimate : ${total} ");

            Console.WriteLine(" This Estimates are valied for 30 Day`s  ");

        }
    }
}
