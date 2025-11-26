using System;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace IT481_UNIT6_CSharp
{
    class Scenario
    {
        static Customer cust;
        static int items = 0;
        static int numberOfItems;
        static int controlItemNumber;

        public Scenario(int r, int c)
        {
            Console.WriteLine(r + " dressing rooms " + " for " + c + " customers.");
            controlItemNumber = 0;
            numberOfItems = 0;
        }

        static void Main(string[] args)
        {
            Console.Write("What ClothingItems value do you want? (0 = random) ");
            controlItemNumber = int.Parse(Console.ReadLine());

            Console.Write("How many customers do you want? ");
            int numberOfCustomers = int.Parse(Console.ReadLine());
            Console.WriteLine("There are " + numberOfCustomers + " total customers");

            Console.Write("How many dressing rooms do you want? ");
            int totalRooms = int.Parse(Console.ReadLine());

            Scenario s = new Scenario(totalRooms, numberOfCustomers);

            DressingRooms dr = new DressingRooms(totalRooms);

            List<Task> tasks = new List<Task>();

            for (int i = 0; i < numberOfCustomers; i++)
            {
                cust = new Customer(controlItemNumber);

                numberOfItems = cust.getNumberOfItems();

                items += numberOfItems;

                tasks.Add(Task.Factory.StartNew(async () => {
                    await dr.RequestRoom(cust);
                }));
            }

            Task.WaitAll(tasks.ToArray());

            Console.WriteLine("Average Run time in milliseconds {0} ", dr.getRunTime() / numberOfCustomers);
            Console.WriteLine("Average Wait time in milliseconds {0} ", dr.getWaitTime() / numberOfCustomers);
            Console.WriteLine("Total customers is {0}", numberOfCustomers);

            int averageItemsPerCustomer = items / numberOfCustomers;
            Console.WriteLine("Average number of items was: " + averageItemsPerCustomer);

            Console.Read();
        }
    }
}