using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session002.Classes
{
    internal class DeliveryCenter
    {
        private Shipment[] shipments;

        public DeliveryCenter()
        {
            shipments = new Shipment[10];
        }

        public bool AddShipment(Shipment shipment)
        {

            if (shipments == null)
            {
                shipments = new Shipment[10];
            }

            for (int i = 0; i < shipments.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(shipments[i].TrackingCode))
                {
                    shipments[i] = shipment;
                    return true;
                }

            }
            return false;
        }
    }
}
