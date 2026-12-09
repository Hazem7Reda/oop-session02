using OOP_Session002.Struct;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session002.Classes
{
    internal class InternationalShipment : Shipment
    {
        public InternationalShipment(string trackingCode) : base(trackingCode) { }

        string destinationCountry;
        decimal customsFee;

        public string DestinationCountry
        {

            get => destinationCountry;

            set
            {
                if (value.Length > 2 || string.IsNullOrWhiteSpace(value))
                {

                    destinationCountry = value;
                    return;
                }
                else
                {

                    Console.WriteLine("is Not Valid :(");
                }
            }
        }
        public decimal CustomsFee
                {


                    get => customsFee;

                    set
                    {
                        if (value > 0)
                        customsFee = value;
                        return;
                    }
            
                }

        public override decimal EstimatedCost => base.EstimatedCost  + customsFee;


        public InternationalShipment(string destinationCountry, decimal customsFee, string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination) : base( trackingCode,  description,  weight,  deliveryFee,  destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

    }
}
