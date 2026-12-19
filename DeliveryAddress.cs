using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment6
{
    public struct DeliveryAddress
    {
        public string city { get; set; }
        public string street { get; set; }
        public int buildingNumber { get; set; }

        public DeliveryAddress(string daCity, string daStreet, int daBuildingNumber)
        {
            city = daCity;
            street = daStreet;
            buildingNumber = daBuildingNumber;
        }

        public string GetFullAddress()
        {
            return $"{city}, {street}, Building Number: {buildingNumber}";
        }
    }
}
