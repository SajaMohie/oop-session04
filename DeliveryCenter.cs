using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment6
{
    internal class DeliveryCenter
    {
        private Shipment[] shipments = new Shipment[20];

        public string CenterName { get; set; }

        // Aggregation
        public Driver Driver { get; set; }

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
        }

        // Add Shipment
        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }

            return false;
        }

        // Integer Indexer
        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < shipments.Length)
                    return shipments[index];

                return null;
            }

            set
            {
                if (index >= 0 && index < shipments.Length)
                    shipments[index] = value;
            }
        }

        // String Indexer
        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i] != null &&
                        shipments[i].TrackingCode == trackingCode)
                    {
                        return shipments[i];
                    }
                }

                return null;
            }
        }

        // Remove Shipment
        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null &&
                    shipments[i].TrackingCode == trackingCode)
                {
                    for (int j = i; j < shipments.Length - 1; j++)
                    {
                        shipments[j] = shipments[j + 1];
                    }

                    shipments[shipments.Length - 1] = null;

                    return true;
                }
            }

            return false;
        }

        public void PrintTrackingStatuses()
        {
            Console.WriteLine("\nTracking Status");

            foreach (Shipment shipment in shipments)
            {
                if (shipment != null)
                {
                    ITrackable trackable = (ITrackable)shipment;

                    Console.WriteLine(trackable.GetTrackingStatus());
                }
            }
        }

        // Print All Shipments
        public void PrintAllShipments()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("==========================================");

            Console.WriteLine();

            Console.WriteLine($"Driver : {Driver?.FullName ?? "Not Assigned"}");

            Console.WriteLine();
            Console.WriteLine("------------------------------------------");

            foreach (Shipment shipment in shipments)
            {
                if (shipment != null)
                {
                    shipment.PrintShipment();

                    Console.WriteLine();
                    Console.WriteLine("------------------------------------------");
                }
            }
        }
    }
        
}
    