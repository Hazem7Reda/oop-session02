using OOP_Session002.Classes;
using OOP_Session002.Struct;

namespace OOP_Session002
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Part 01 : Theoretical Questions

            #region Q1

            /* a) What is the difference between a class and a struct? */

            // the struct is a Value type and cannot inheritance
            // the class is red type and can  inheritance


            /* b) Why are classes more suitable than structs for large applications?*/

            // can be null
            //support inheritance
            //stored in heap (copy ref)
            //the class is reference type

            #endregion

            #region Q2

            /* 
             
             public class Shipment
             {
                public string TrackingCode { get; set; }
             }       

              public class ExpressShipment : Shipment
             {
                public decimal ExtraFee { get; set; }       
             }            

             */


            //a) Which class is the parent class?

            // Shipment is a parnt 


            //b) Which class is the child class?

            //ExpressShipment is a child

            //c) What members are inherited by ExpressShipment?

            // ExpressShipment will inherit the { TrackingCode, Description, Weight, DeliveryFee}

            //d) Why is inheritance better than duplicating the same code in multiple classes?

            /*Because I can write a method targeting the parent with logic built for the parent itself,
             * so any child inheriting from it can use it—meaning passing any child type to that method
             * works seamlessly since it operates on the parent itself.*/

            #endregion

            #endregion

            DeliveryCenter deliveryCenter = new DeliveryCenter();
            Console.Write("Enter The Center Name: ");
            string centerName = Console.ReadLine();
            Console.WriteLine(centerName);
            Console.WriteLine("=======================================\n");


            for (int i = 1; i < 4; i++)
            {
                Console.WriteLine($"Enter Shipment {i} Data");

                Console.Write("Tracking Code: ");
                string trackingCode = Console.ReadLine();
                /*-----------------------------------------*/
                Console.Write("Description: ");
                string descrption = Console.ReadLine();
                /*-----------------------------------------*/
                Console.Write("Weight: ");
                double.TryParse(Console.ReadLine(), out double weight);
                /*-----------------------------------------*/
                Console.Write("Delivery Fee: ");
                decimal.TryParse(Console.ReadLine(), out decimal deliveryFee);
                /*-----------------------------------------*/
                Console.Write("City: ");
                string city = Console.ReadLine();
                /*-----------------------------------------*/
                Console.Write("Street: ");
                string street = Console.ReadLine();
                /*-----------------------------------------*/
                Console.Write("Building Number: ");
                string buildingNumber = Console.ReadLine();

                /*-----------------------------------------*/
                DeliveryAddress destination = new DeliveryAddress(city, street, buildingNumber);

                Shipment shipment = new Shipment(trackingCode, descrption, weight, deliveryFee, destination);

                if (deliveryCenter.AddShipment(shipment))
                {
                    Console.WriteLine("Shipment added successfully.");

                    Console.WriteLine("/***************************************/\n");


                    Console.WriteLine("--------- All Shipments ---------");
                    shipment.PrintShipment();
                    Console.WriteLine("/***************************************/\n");

                }
                else
                {
                    Console.WriteLine("Delivery center is full.");
                }
                /*-----------------------------------------*/
            }
            Console.WriteLine("\nEnter Tracking Code to search: ");
            string searchTrackingCode = Console.ReadLine();

            Shipment foundShipment = deliveryCenter[searchTrackingCode];

            if (foundShipment != null)
            {
                Console.WriteLine("\n--- Shipment Found ---");
                foundShipment.PrintShipment();
                Console.WriteLine("/***************************************/\n");

            }
            else {

                Console.WriteLine("\nShipment not found.");
            }



            Console.WriteLine("\nEnter Tracking Code to Remove: ");
            string RemoveTrackingCode = Console.ReadLine();
            bool RemoveShipment = deliveryCenter.RemoveShipment(RemoveTrackingCode);

            if (RemoveTrackingCode != null)
            {
                Console.WriteLine("You Will Remove Now");
                RemoveShipment = true;
                Console.WriteLine("/***************************************/\n");

            }



            Console.WriteLine("\n--- Remaining Shipments ---");
            deliveryCenter.PrintAllShipments();

            //StandardShipment standardShipment = new StandardShipment();
            //ExpressShipment expressShipment = new ExpressShipment();
            //InternationalShipment internationalShipment = new InternationalShipment();
        }
    }
}
