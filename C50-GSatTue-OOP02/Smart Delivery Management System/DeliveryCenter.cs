using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP02.Smart_Delivery_Management_System
{
    internal class DeliveryCenter
    {
        #region Fields
        private Shipment[] shipments;
        private int size = 10;
        #endregion

        #region Ctor
        public DeliveryCenter()
        {
            shipments = new Shipment[size];
        }

        #endregion

        #region Indexers
        public Shipment this[int index]
        {
            get
            {
                if (shipments == null || index >= size || index < 0)
                    return default;

                return shipments[index];
            }

            set
            {
                if (index < size && index >= 0)
                    shipments[index] = value;
                else
                    return;
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                if (shipments == null || string.IsNullOrWhiteSpace(trackingCode))
                    return default;

                for (int i = 0; i < size; i++)
                {
                    if (string.Equals(shipments[i].TrackingCode, trackingCode, StringComparison.OrdinalIgnoreCase))
                        return shipments[i];
                }
                return default;

            }
        }
        #endregion

        #region Methods
        public bool AddShipment(Shipment shipment)
        {
            if (shipments == null)
                return false;

            for (int i = 0; i < size; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }
            return false; 
        }
    }
        #endregion
        
    
}
