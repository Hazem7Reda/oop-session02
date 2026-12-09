using OOP_Session002.Struct;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session002.Classes
{
    internal class Shipment
    {
        string trackingCode;
        string description;
        double weight;
        decimal deliveryFee;


        public Shipment(string trackingCode) : this(trackingCode, "UnKnown", 1, 50m, default) { }

        public Shipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }


        public string TrackingCode
        {

            get => trackingCode;

            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    trackingCode = value;
                }
            }
        }
        public string Description
        {

            get => description;

            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    description = value;
                }
            }

        }
        public double Weight
        {

            get => weight;

            set
            {
                if (value > 0)
                {
                    weight = value;
                }
            }
        }
        public decimal DeliveryFee
        {

            get => deliveryFee;

            private set
            {
                if (value > 0)
                {
                    deliveryFee = value;
                }
            }
        }
        public virtual decimal EstimatedCost
        {
            get { return deliveryFee + ((decimal)weight * 5); }
        }
        public DeliveryAddress Destination { get; set; }


        public void UpdateDeliveryFee(decimal newFee)
        {

            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }

        }

        public void PrintShipment()
        {

            Console.WriteLine(
                $"Tracking Code: {TrackingCode} \n" +
                $"Description: {Description} \n" +
                $"{Description} Weight: {Weight} \n" +
                $"DeliveryFee: {DeliveryFee} \n" +
                $"Destination: {Destination} \n" +
                $"Estimated Cost: {EstimatedCost} EGP");

        }
    }
}

