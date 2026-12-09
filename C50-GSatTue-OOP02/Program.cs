using C50_GSatTue_OOP02.Smart_Delivery_Management_System;

namespace C50_GSatTue_OOP02
{
    internal class Program
    {

        #region Part 01 : Theoretical Questions
        #region Question 1 (a)
        //a) What is the difference between a class and a struct?
        //class is refrence type struct is value type
        //object lives in heap and its ref in stack , struct value stored in stack or inside object
        //class copies the refrence , struct copies the value
        //class support inheritence struct no
        //class suitable for comples structures , struct usefull foe simple data
        //struct performance is better as it stored in stack directly and stack is faster than heap
        #endregion

        #region Question 1(b)
        //b) Why are classes more suitable than structs for large applications?
        //as classes support the four pillars of OOP
        //which make code manipulation easier and make maintainance easier 

        #endregion

        #region Question 2 
        //a) Which class is the parent class?
        //Shipment class

        //b) Which class is the child class? 
        //ExpressShipment

        //c) What members are inherited by ExpressShipment?
        //TrackingCode property

        //d) Why is inheritance better than duplicating the same code in multiple classes?
        //inhance code modularity and maintainablity
        //instead of rerwiting the same code you write it once 
        //when you make any change you change once not many times in all classes

        #endregion
        #endregion
        static void Main(string[] args)
        {

        }
    }
}

    
