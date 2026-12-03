using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session02
{
    internal class InternationalShipment:Shipment
    {
        #region Attributes
        private string destinationCountry;
        private decimal customsFee;
        #endregion
        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal customsFee,string destinationCountry) : base(trackingCode, description, weight, deliveryFee, destination)
        {
            CustomsFee = customsFee;
            DestinationCountry = destinationCountry;
        }
        public string DestinationCountry
        {
            get
            {
                return destinationCountry;
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    destinationCountry = value;
                }
                else
                {
                    throw new ArgumentException("Destination country cannot be null, empty, or whitespace.");
                }
            }
        }
        //        DestinationCountry cannot be null, empty, or whitespace.
        //● CustomsFee must be greater than or equal to 0. 
        //● Override the EstimatedCost property to include the customs fee.
        /// <summary>
        ///DeliveryFee + (Weight × 5) + CustomsFee 

        /// </summary>
        public decimal CustomsFee
        {
			get { return customsFee; }
			set 
            {
                if (value >= 0)
                {
                    customsFee = value;
                }
                else
                {
                    throw new ArgumentException("Customs fee must be a non-negative value.");
                }
            }
		}
        public virtual decimal EstimatedCost => DeliveryFee + (Weight * 5) + CustomsFee;



    }
}
