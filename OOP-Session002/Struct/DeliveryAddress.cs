using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session002.Struct
{
    internal struct DeliveryAddress
    {
        public string City;
        public string Street;
        public int BuildingNumber;


        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            this.City = city;
            this.Street = street;
            this.BuildingNumber = buildingNumber;
        }

        public override string ToString()
        {
            return GetFullAddress();
        }

        public string GetFullAddress()
        {
            return $"{BuildingNumber} {Street}, {City} ";
        }
    }
}
