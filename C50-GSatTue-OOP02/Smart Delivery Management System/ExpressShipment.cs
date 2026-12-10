using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP02.Smart_Delivery_Management_System
{
    internal class ExpressShipment : Shipment
    {

        private decimal extraFees;
        public ExpressShipment(string trackingcode, string description, decimal weight,
                                  decimal deliveryFee, DeliveryAddress destination, decimal extrafees)
                                :base(trackingcode, description, weight, deliveryFee, destination)
        {
            ExtraFees = extrafees;
        }

        public decimal ExtraFees
        {
            get => extraFees;
            set
            {
                if(value >= 0)
                    extraFees = value;
            }
        }

        public override decimal EstimatedCost 
        {
            get => base.EstimatedCost + ExtraFees;
        }
    }
}
