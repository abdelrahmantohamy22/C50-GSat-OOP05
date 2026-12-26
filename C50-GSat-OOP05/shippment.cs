
using System;

namespace C50_GSat_OOP05
{
    
    public class DeliveryAddress
    {
        public string City { get; set; }
        public string Street { get; set; }
        public string Country { get; set; }

        public DeliveryAddress(string city, string street)
        {
            City = city;
            Street = street;
            Country = "";
        }

        public DeliveryAddress(string city, string street, string country)
        {
            City = city;
            Street = street;
            Country = country;
        }
    }

   
    public interface ITrackable
    {
        string GetTrackingStatus();
    }


    public partial class Shipment : ITrackable
    {
        private string trackingCode = null!;
        private string description = null!;
        private decimal weight;
        private decimal deliveryFee;

        public DeliveryAddress DeliveryAddress { get; set; } = null!;

        public static int TotalShipmentsCreated = 0;

        public string ShipmentType { get; set; } = "Standard";
        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine("Tracking status changed to: " + newStatus);
        }

        public string TrackingCode
        {
            get { return trackingCode; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Tracking code cant be empty");

                trackingCode = value;
            }
        }

        public string Description
        {
            get { return description; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Description cant be empty");

                description = value;
            }
        }

        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value <= 0)
                    Console.WriteLine("Weight must be more than 0");

                weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            set
            {
                if (value < 0)
                    Console.WriteLine("Delivery fee cant be negative");

                deliveryFee = value;
            }
        }

      
        public Shipment(string trackingCode, string description,
                        decimal weight, decimal deliveryFee)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;

            TotalShipmentsCreated++;
        }


     

        public Shipment CopyShipment()
        {
            return new Shipment(
                this.TrackingCode,
                this.Description,
                this.Weight,
                this.DeliveryFee
            );
        }

      
        public Shipment ShallowCopy()
        {
            return (Shipment)this.MemberwiseClone();
        }

        
        public Shipment Deepcopy()
        {
            Shipment copy = new Shipment(
                this.TrackingCode,
                this.Description,
                this.Weight,
                this.DeliveryFee
            );

            copy.ShipmentType = this.ShipmentType;
            copy.TrackingStatus = this.TrackingStatus;

            copy.DeliveryAddress = new DeliveryAddress(
                this.DeliveryAddress.City,
                this.DeliveryAddress.Street,
                this.DeliveryAddress.Country
            );

            return copy;
        }

        
        static Shipment()
        {
            TotalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized");
        }

       
        public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;
        }
    }

    
    public static class DeliveryUtilities
    {
        public static void PrintSeparator()
        {
            Console.WriteLine("==========================================");
        }

        public static void PrintSystemTitle()
        {
            Console.WriteLine("Delivery Center");
        }
    }

    
    public static class shipmentExtensions
    {
        public static string GetSummary(this Shipment shipment)
        {
            return shipment.TrackingCode + " | " +
                   shipment.ShipmentType + " | " +
                   shipment.Weight + " KG | " +
                   shipment.GetTrackingStatus();
        }

        public static bool IsDelivered(this Shipment shipment)
        {
            return shipment.GetTrackingStatus() == "Delivered";
        }
       
    }

}
