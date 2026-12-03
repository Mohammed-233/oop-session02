using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session02
{
    internal class Shipment
    {
        #region Attributes
        private string trackingCode;
        private string description;
        private decimal weight;

        private decimal deliveryFee;
        #endregion
        #region ctors
        public Shipment(string trackingCode)
        {
            TrackingCode = trackingCode;
            description = "Unknown";
            weight = 1;
            deliveryFee = 50;
            Destination = new DeliveryAddress("Unknown", "Unknown", 1);
        }
        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }
        #endregion
        #region probs
        public DeliveryAddress Destination { get; set; }
        public string TrackingCode
        {
            private set
            {
                if (!string.IsNullOrWhiteSpace(value) && value != string.Empty)
                {
                    trackingCode = value;
                }
            }
            get { return trackingCode; }
        }
        public string Description
        {
            set
            {
                if (!string.IsNullOrWhiteSpace(value) && value != string.Empty)
                {
                    description = value;
                }
            }
            get { return description; }
        }


        public decimal Weight
        {
            get { return weight; }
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
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                {
                    deliveryFee = value;
                }
            }
        }
        public virtual decimal EstimatedCost => DeliveryFee + (decimal)(Weight * 5);
        //{
        //    get {
        //        return DeliveryFee + (Weight * 5);

        //    }
        //}

        #endregion
        #region Methods
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }

        }
        public void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
            Console.WriteLine($"Destination: {Destination.FullAddress()}");
        }
        #endregion
    }
}
