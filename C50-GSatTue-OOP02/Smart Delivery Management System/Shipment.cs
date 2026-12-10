using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;


namespace C50_GSatTue_OOP02.Smart_Delivery_Management_System
{
    internal class Shipment
    {
        #region Fields
        private string trackingCode = default!;
        private string description = default!;
        private decimal weight;
        private decimal deliveryFees;
        #endregion

        #region Ctor
        public Shipment(string trackingCode): this(trackingCode, "Unknown",1,50,new DeliveryAddress("Unknown", "Unknown", 1))
        {  
        }

        public Shipment(string trackingCode, string description, decimal weight,
                      decimal deliveryFee, DeliveryAddress destination)
        {
            if (!string.IsNullOrEmpty(trackingCode))
                 this.trackingCode = trackingCode;


            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;

            
        }
        #endregion

        #region Properties

        public DeliveryAddress Destination { get; set; }
        public string TrackingCode 
        {
            get => trackingCode;
            //is it true to make setter private with validation in it
            //or as in requierment read only property and make validation in ctor
           //private set
           //{
           //     if(!string.IsNullOrEmpty(value))
           //         trackingCode = value;
           //}
        }

        public string Description
        {
            get => description;

            set
            {
                if(!string.IsNullOrWhiteSpace(value))
                    description = value;
            }

        }

        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                    weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get => deliveryFees; 
            private set
            {
                if (value > 0)
                    deliveryFees = value;
            }

        }

        public virtual decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }

        #endregion

        #region Methods
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }

        public void PrintShipment()
        {
            Console.WriteLine($"Tracking Code  : {TrackingCode}");
            Console.WriteLine($"Description    : {Description}");
            Console.WriteLine($"Weight         : {Weight}");
            Console.WriteLine($"Delivery Fee   : {DeliveryFee}");
            Console.WriteLine($"Destination    : {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost : {EstimatedCost}");
        }
        #endregion

    }
}
