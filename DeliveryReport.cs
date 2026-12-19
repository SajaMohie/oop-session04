using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment6
{
    internal static class DeliveryReport
    {
        public static void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine(shipment.GetTrackingStatus());
        }

        public static void PrintInsurance(IInsurable shipment)
        {
            string shipmentName = shipment.GetType().Name;

            shipmentName = shipmentName.Replace("Shipment", " Shipment");

            Console.WriteLine(
                $"{shipmentName} Insurance : {shipment.CalculateInsurance():F2} EGP");
        }
    }
}
