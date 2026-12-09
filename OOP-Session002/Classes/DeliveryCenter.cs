using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session002.Classes
{
    internal class DeliveryCenter
    {
        private Shipment[] shipments;

        public string Name { get; set; }

        public DeliveryCenter()
        {
            shipments = new Shipment[20];
        }


        public Shipment this[int position]
        {

            get {

                if (position >= 0 && position < shipments.Length)
                {
                    return shipments[position];
                }
          
                return null;
            }

            set {

                if (position >= 0 && position < shipments.Length)
                {
                    shipments[position] = value;
                    return;
                }
            }
        }

        public Shipment this[string trackingCode]
        {

            get {

                for (int i = 0; i < shipments.Length; i++)
                {

                    if (shipments[i] != null && shipments[i].TrackingCode == trackingCode)
                        return shipments[i];   
                }
                return default;
            }

            set { 
                
                for (int i = 0;i < shipments.Length; i++)
                {
                    if (shipments[i] != null && shipments[i].TrackingCode == trackingCode)
                        shipments[i] = value;
                }
            
            }
        }

        public bool AddShipment(Shipment shipment)
        {

            //if (shipments == null)
            //{
            //    shipments = new Shipment[10];
            //}

            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null || string.IsNullOrWhiteSpace(shipments[i].TrackingCode))
                {
                    shipments[i] = shipment;
                    return true;
                }

            }
            return false;
        }

        public bool RemoveShipment(string trackingCode) {

            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null && shipments[i].TrackingCode == trackingCode)
                {
                    shipments[i] = null ;
                    return true;
                }
            }
                return false;
        }

        public void PrintAllShipments()
        {

            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null)
                {
                    shipments[i].PrintShipment();
                }
            }
        }

    }
}
