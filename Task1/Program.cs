namespace Task1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region task1 islam

            Console.Write("Enter the number of small rooms:");
            int smallRoomsCount = int.Parse(Console.ReadLine());

            Console.Write("Enter the number of large rooms:");
            int largeRoomsCount = int.Parse(Console.ReadLine());

            decimal smallRoomPrice = 25.0m;
            decimal largeRoomPrice = 35.0m;

            decimal totalPrice = (smallRoomsCount * smallRoomPrice) + (largeRoomsCount * largeRoomPrice);

            decimal taxRate = 0.06m;
            decimal taxAmount = totalPrice * taxRate;


            decimal finalPrice = totalPrice + taxAmount;
            Console.WriteLine($"Small Rooms: {smallRoomsCount}");
            Console.WriteLine($"Large Rooms: {largeRoomsCount}");
            Console.WriteLine($"Price per Small Room: ${smallRoomPrice:F2}");
            Console.WriteLine($"Price per Large Room: ${largeRoomPrice:F2}");
            Console.WriteLine($"Total Price: ${totalPrice:F2}");
            Console.WriteLine($"Tax Amount: ${taxAmount:F2}");
            Console.WriteLine("Final Price: ${0:F2}", finalPrice); 
            Console.WriteLine("This estimate is valid for 30 days.");
            //Console.WriteLine("Thank you for using the Room Cleaning Service!");


            int X = 10;
            int Y = 20;

            Console.WriteLine($"Equation: {X} + {Y} = {X + Y:C}");
            #endregion


        }
    }
}
