using OOP_Session002.Struct;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session002.Classes
{
    internal class ExpressShipment : Shipment
    {
        public ExpressShipment(string trackingCode) : base(trackingCode) { }
       
        decimal extraFee;
        public decimal ExtraFee {

            get => extraFee;

            set {

                if (extraFee > 0)
                {
                    
                    extraFee =  value;
                    return;
                }
                else
                {
                    Console.WriteLine("Is Not Valid");
                }
            
            }  
        }

        public override decimal EstimatedCost => base.EstimatedCost + extraFee;

        public ExpressShipment(decimal extraFee,  string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination) : base (trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        
        }

    }
}
