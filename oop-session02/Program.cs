namespace oop_session02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            #region a) What is the difference between a class and a struct? 
            /// the struct ia a value type stored in stack 
            /// the class is a reference type the ref stored in stack and the object stored in heap and the size of the class is bigger than struct 
            /// Assigning a struct copies the actual data assigning a class copies only the reference to the same object.
            /// Classes support inheritance and default to null; structs do not support inheritance (only interfaces) and cannot be null by default.
            /// the class  has a parameterless ctor that doesnot do any thing but the struct has one that intialize the default value  
            #endregion
            #region b) Why are classes more suitable than structs for large applications? 
            /// because it can be Active longer than struct in memory and that good for large apps like Amazon site 
            #endregion

            #endregion
            #region Question 2
            #region a) Which class is the parent class? 
            /// the parent class is the Shipment class because the other classe inherit from it

            #endregion
            #region b) Which class is the child class? 
            /// The child class is ExpressShipment


            #endregion
            #region c) What members are inherited by ExpressShipment? 
            /// the Automatic Prob Tracking code


            #endregion
            #region d) Why is inheritance better than duplicating the same code in multiple classes? 
            /// because the dublicating is lead to many errors and one of that errors or problems is if you change any thing in one class 
            /// you must change it in all the class that have the same code 
            /// and the inhertance is better because it is  Consistency and more Efficient.
            #endregion
            #endregion
            #region The program
            DeliveryCenter d1 = new DeliveryCenter();
            Console.WriteLine("Enter The Center Name : ");
            d1.CenterName = Console.ReadLine();

            DeliveryAddress address1 = new DeliveryAddress("Street 1", "Cairo", 12345);
            StandardShipment s1 = new StandardShipment("EG-2026-01", "Football", 30.0m, 500.20m, address1);
            ExpressShipment s2 = new ExpressShipment("EG-2026-02", "Laptop", 1500.0m, 50000.20m, address1, 40m);
            InternationalShipment s3 = new InternationalShipment("EG-2026-04", "Laptop", 1500.0m, 50000.20m, address1, 100m, "France");
            d1.AddShipment(s1);
            d1.AddShipment(s2);
            d1.AddShipment(s3);
            d1.PrintAllShipments();
            Console.WriteLine("================================================");

            bool removed = d1.RemoveShipment("EG-2026-02");
            if (removed)
            {
                Console.WriteLine("Shipment removed successfully.");
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            d1.PrintAllShipments();



            #endregion
        }
    }
}
