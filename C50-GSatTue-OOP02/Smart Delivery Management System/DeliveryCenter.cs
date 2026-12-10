using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP02.Smart_Delivery_Management_System
{
    internal class DeliveryCenter
    {
        #region Fields
        private Shipment[] shipments;
        private const int size = 20;

        private string centerName;
        #endregion

        #region Ctor
        public DeliveryCenter(string centerName)
        {
            shipments = new Shipment[size];
            this.centerName = centerName;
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

        public string CenterName => centerName;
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

        public bool RemoveShipment(string trackingCode)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                return false;

            for (int i = 0; i < size; i++)
            {
                if (shipments[i] != null && shipments[i].TrackingCode == trackingCode)
                {
                    shipments[i] = null;
                    return true;
                }
            }
            return false;
        }

        public void PrintAllShipments()
        {
            bool flag = false;
            for (int i = 0; i <size; i++)
            {
                if (shipments[i] != null)
                {
                    shipments[i].PrintShipment();
                    Console.WriteLine();
                    flag = true;
                }
            }

            if (!flag)
                Console.WriteLine("No shipments in this center.");
        }
        #endregion 
    }
        
        
    
}
