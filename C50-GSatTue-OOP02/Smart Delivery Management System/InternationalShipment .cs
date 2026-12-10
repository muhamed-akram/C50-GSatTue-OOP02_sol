using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP02.Smart_Delivery_Management_System
{
    internal class InternationalShipment : Shipment
    {
       private string destinationCountry;
       private decimal customFess;
        public InternationalShipment(string trackingcode, string description, decimal weight,
                                  decimal deliveryFee, decimal customFess, string destinationCountry, DeliveryAddress destination)
                                : base(trackingcode, description, weight, deliveryFee, destination)
        {
             DestinationCountry = destinationCountry;
            CustomFess = customFess;
        }

        public string DestinationCountry 
        {
            get => destinationCountry;

            set
            {
                if(!string.IsNullOrWhiteSpace(value))
                    destinationCountry = value;
            }
        }

        public decimal CustomFess 
        {
            get => customFess;

            set
            {
                if(value >= 0)
                    customFess = value;
            }
        }

        public override decimal EstimatedCost
        {
            get => base.EstimatedCost + CustomFess;
        }
    }
}
