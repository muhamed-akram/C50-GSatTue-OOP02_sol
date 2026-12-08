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
        #endregion
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }
}
