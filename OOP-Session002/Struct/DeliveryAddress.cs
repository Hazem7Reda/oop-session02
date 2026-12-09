using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session002.Struct
{
    internal struct DeliveryAddress
    {
        public string City;
        public string Street;
        public string BuildingNumber;


        public DeliveryAddress(string city, string street, string buildingNumber)
        {
            this.City = city;
            this.Street = street;
            this.BuildingNumber = buildingNumber;
        }

        public DeliveryAddress(string city, string street)
        {
            this.City = city;
            this.Street = street;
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
