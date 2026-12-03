using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session02
{
    internal class ExpressShipment: Shipment
    {
        private decimal extraFee;

        public decimal ExtraFee
        {
            get { return extraFee; }

            set 
            {
                if (value >= 0)
                { 
                    extraFee = value;
                }
                else
                {
                    throw new ArgumentOutOfRangeException("Extra fee must be greater than or equal to zero.");
                }
            }
        }


        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination,decimal extraFee) : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }

        public override decimal EstimatedCost => DeliveryFee + (Weight * 5) + ExtraFee;



    }
}
