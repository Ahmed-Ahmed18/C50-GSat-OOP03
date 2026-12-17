using C50_GSat_OOP02;
using C50_GSat_OOP03;

class Progarm 
{
    static void Main(String[] args)
    {
        #region Part1

        #region Question1

        // a) What is the difference between Method Overloading and Method Overriding?

        // answer:
        // method overloading is defining multiple methods with same Name but diffrent different parameters (number, type, or order).
        // method overriding is redefining methode in  child class that may have Same implemetation + extra implementation
        // or have different implemetation , uses virtual in the parent class and override in the child class. 


        //b) What is the difference between Static Binding and Dynamic Binding?

        // answer:
        // static binding [new] => call function based on refrence not object,The function implemented with keyword (new).
        // dynamic binding [override] => call function based on object not refrence , the function is virtual and overrided with anthor
        // child class .

        #endregion

        #region Question2

        //a) What is the purpose of the sealed keyword when applied to a class?

        // answer:
        // sealed Make class prevent class being inherted by anthor.


        //b) What is the difference between a sealed class and a sealed method?

        // answer:
        // sealed Make class prevent class being inherted by anthor.
        // sealed method Prevent method from being overridden again in child classes.

        //c) Can a sealed method be overridden? Why?

        // answer:
        // No,sealed method cannot be overridden
        // because the sealed keyword prevent child classes from changing its implementation by overriding.
        #endregion

        #endregion

        #region Part2
        Driver driver =new Driver(1,"Ahmed Sayed",01123360123);

        DeliveryCenter center01 = new DeliveryCenter("Cairo",driver);

        DeliveryAddress address01 = new DeliveryAddress("Cairo", "Nasr City", 10);

        StandardShipment standard01 = new StandardShipment(
            "ST01",
            "Books",
            5,
            50,
            address01
        );


        DeliveryAddress address02 = new DeliveryAddress("Giza", "Dokki", 20);

        ExpressShipment express01 = new ExpressShipment(
            "EX01",
            "Laptop",
            3,
            50,
            address02,
            30
        );

        DeliveryAddress address03 = new DeliveryAddress("Alexandria", "Miami", 15);

        InternationalShipment international01 = new InternationalShipment(
            "IN001",
            "Mobile",
            2,
            50,
            address03,
            "USA",
            100
        );

        center01.AddShipment( standard01 );
        center01.AddShipment(express01);
        center01.AddShipment(standard01);
        

        center01.PrintAllShipments();

        Console.WriteLine("===============================================================================");

        Console.WriteLine("Printing Using DeliveryHelper......\n");

        DeliveryHelper.PrintShipmentDetails(standard01);
        DeliveryHelper.PrintShipmentDetails(international01);
        DeliveryHelper.PrintShipmentDetails(express01);

        Console.WriteLine("===============================================================================");

        Console.WriteLine("Updating Weights.......\n");
        standard01.UpdateWeight(500);
        Console.WriteLine("------------------");
        standard01.UpdateWeight(500, 55);

        Console.WriteLine("-------------------------------------");

        express01.UpdateWeight(600);
        Console.WriteLine("------------------");
        express01.UpdateWeight(600, 65);

        Console.WriteLine("-------------------------------------");

        international01.UpdateWeight(1200);
        Console.WriteLine("------------------");
        international01.UpdateWeight(1200, 125);

        Console.WriteLine("===============================================================================");

        Console.WriteLine("Printing Using Shipment[]...\n");
        Shipment[] shipments = new Shipment[3];

        shipments[0] = new StandardShipment("ST001", "Books", 5, 50, address01);

        shipments[1] = new ExpressShipment("EX001", "Laptop", 3, 50, address02, 30);

        shipments[2] = new InternationalShipment("IN001", "Mobile", 2, 50, address03, "USA", 100);

        foreach (var shipment in shipments)
        {
            shipment.PrintShipment();
            Console.WriteLine("---------------------------------------------------[");
        }

        // Sealed Class:
        // Prevents other classes from inheriting from CompletedShipment

        // Sealed Method:
        // Prevents derived classes from overriding GenerateCustomsReport() again
        #endregion
    }
}
