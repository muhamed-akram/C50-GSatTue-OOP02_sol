using C50_GSatTue_OOP02.Smart_Delivery_Management_System;

namespace C50_GSatTue_OOP02
{
    internal class Program
    {

        #region Part 01 : Theoretical Questions
        #region Question 1 (a)
        //a) What is the difference between a class and a struct?
        //class is refrence type struct is value type
        //object lives in heap and its ref in stack , struct value stored in stack or inside object
        //class copies the refrence , struct copies the value
        //class support inheritence struct no
        //class suitable for comples structures , struct usefull foe simple data
        //struct performance is better as it stored in stack directly and stack is faster than heap
        #endregion

        #region Question 1(b)
        //b) Why are classes more suitable than structs for large applications?
        //as classes support the four pillars of OOP
        //which make code manipulation easier and make maintainance easier 

        #endregion

        #region Question 2 
        //a) Which class is the parent class?
        //Shipment class

        //b) Which class is the child class? 
        //ExpressShipment

        //c) What members are inherited by ExpressShipment?
        //TrackingCode property

        //d) Why is inheritance better than duplicating the same code in multiple classes?
        //inhance code modularity and maintainablity
        //instead of rerwiting the same code you write it once 
        //when you make any change you change once not many times in all classes

        #endregion
        #endregion
        static void Main(string[] args)
        { 
            //i don't know how can i illustrate the inheritance relationship
            //in Question 4 but my code is correct
            
            // 1 + 2. 
            Console.Write("Enter delivery center name: ");
            string centerName = Console.ReadLine();
            DeliveryCenter center = new DeliveryCenter(centerName);
            Console.WriteLine();

            // ---------- 3 + 6. StandardShipment ----------
            Console.WriteLine("--- Standard Shipment ---");
            Console.Write("Tracking code: ");
            string code1 = Console.ReadLine();
            Console.Write("Description: ");
            string desc1 = Console.ReadLine();
            Console.Write("Weight: ");
            decimal.TryParse(Console.ReadLine(), out decimal weight1);
            Console.Write("Delivery fee: ");
            decimal.TryParse(Console.ReadLine(), out decimal fee1);
            Console.Write("City: ");
            string city1 = Console.ReadLine();
            Console.Write("Street: ");
            string street1 = Console.ReadLine();
            Console.Write("Building number: ");
            int.TryParse(Console.ReadLine(), out int building1);

            StandardShipment standard = new StandardShipment(
                code1, desc1, weight1, fee1,
                new DeliveryAddress(city1, street1, building1));

            // ---------- 4 + 6. ExpressShipment ----------
            Console.WriteLine();
            Console.WriteLine("--- Express Shipment ---");
            Console.Write("Tracking code: ");
            string code2 = Console.ReadLine();
            Console.Write("Description: ");
            string desc2 = Console.ReadLine();
            Console.Write("Weight: ");
            decimal.TryParse(Console.ReadLine(), out decimal weight2);
            Console.Write("Delivery fee: ");
            decimal.TryParse(Console.ReadLine(), out decimal fee2);
            Console.Write("City: ");
            string city2 = Console.ReadLine();
            Console.Write("Street: ");
            string street2 = Console.ReadLine();
            Console.Write("Building number: ");
            int.TryParse(Console.ReadLine(), out int building2);
            Console.Write("Extra fee: ");
            decimal.TryParse(Console.ReadLine(), out decimal extraFee);

            ExpressShipment express = new ExpressShipment(
                code2, desc2, weight2, fee2,
                new DeliveryAddress(city2, street2, building2),
                extraFee);

            // ---------- 5 + 6. InternationalShipment ----------
            Console.WriteLine();
            Console.WriteLine("--- International Shipment ---");
            Console.Write("Tracking code: ");
            string code3 = Console.ReadLine();
            Console.Write("Description: ");
            string desc3 = Console.ReadLine();
            Console.Write("Weight: ");
            decimal.TryParse(Console.ReadLine(), out decimal weight3);
            Console.Write("Delivery fee: ");
            decimal.TryParse(Console.ReadLine(), out decimal fee3);
            Console.Write("City: ");
            string city3 = Console.ReadLine();
            Console.Write("Street: ");
            string street3 = Console.ReadLine();
            Console.Write("Building number: ");
            int.TryParse(Console.ReadLine(), out int building3);
            Console.Write("Destination country: ");
            string country = Console.ReadLine();
            Console.Write("Customs fee: ");
            decimal.TryParse(Console.ReadLine(), out decimal customsFee);

            InternationalShipment international = new InternationalShipment(
                code3, desc3, weight3, fee3,
                new DeliveryAddress(city3, street3, building3),
                country, customsFee);

            // 7. Add the shipments to the center
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            // 8. Print all shipments
            Console.WriteLine();
            Console.WriteLine($"===== All shipments in {center.CenterName} =====");
            center.PrintAllShipments();

            // 9. Search using the tracking code indexer
            Console.Write("Enter a tracking code to search: ");
            string searchCode = Console.ReadLine();
            Shipment found = center[searchCode];
            if (found != null)
            {
                Console.WriteLine();
                found.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            // 10. Remove one shipment using its tracking code
            Console.WriteLine();
            Console.Write("Enter a tracking code to remove: ");
            string removeCode = Console.ReadLine();
            if (center.RemoveShipment(removeCode))
                Console.WriteLine("Shipment removed successfully.");
            else
                Console.WriteLine("Shipment not found. Nothing was removed.");

            // 11. Print the remaining shipments
            Console.WriteLine();
            Console.WriteLine("===== Remaining shipments =====");
            center.PrintAllShipments();

        }
    }
}

    
