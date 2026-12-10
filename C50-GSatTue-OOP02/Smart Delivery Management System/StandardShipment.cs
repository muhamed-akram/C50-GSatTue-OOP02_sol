using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP02.Smart_Delivery_Management_System
{
    internal class StandardShipment : Shipment
    {
        public StandardShipment(string trackingcode, string description, decimal weight,
                                  decimal deliveryFee, DeliveryAddress destination)
                                :base(trackingcode,description,weight,deliveryFee,destination)
        {
            
        }
    }
}
