using GroubAssighments.Models.SalalahDeliveryExpress;
using GroubAssighments.Models.SalalahDeliveryExpress.Enums;

namespace GroubAssighments
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Customer c1 = new Customer("Leema", "C001", "Salalah ");
            Driver d1 = new Driver("Sultan", "D101", "91234567");
            Delivery del1 = new Delivery(1, c1, d1, DeliveryStatus.Pending);

           
            Console.WriteLine($"Delivery {del1.Id}:");
            Console.WriteLine($"Customer: {del1.Customer.Name}");
            Console.WriteLine($"Driver: {(del1.Driver == null ? "No driver assigned" : del1.Driver.Name)}");
            Console.WriteLine($"Status: {del1.Status}");
            Console.WriteLine("---------------------");



            Customer c2 = new Customer("Hanadi", "C002", "Taqah");
            Driver d2 = new Driver("Mohanned", "D102", "9127887");
            Delivery del2 = new Delivery(2, c2, null, DeliveryStatus.OnTheWay);


            Console.WriteLine($"Delivery {del2.Id}:");
            Console.WriteLine($"Customer: {del2.Customer.Name}");
            Console.WriteLine($"Driver: {(del2.Driver == null ? "No driver assigned" : del2.Driver.Name)}");
            Console.WriteLine($"Status: {del2.Status}");
            Console.WriteLine("---------------------");


        }
    
    }
}
