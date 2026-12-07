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





        }
    }
}
