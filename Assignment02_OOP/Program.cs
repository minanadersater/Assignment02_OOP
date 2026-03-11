
using System;

namespace Assignment02_OOP
{
    #region part 1 
    //internal class Program
    //{


    //    #region  Q1 : Consider the following class:
    //    //public class BankAccount
    //    //{
    //    //    public string Owner;
    //    //    public double Balance;

    //    //    public void Withdraw(double amount)
    //    //    {
    //    //        Balance -= amount;
    //    //    }
    //    //}
    //    #region a) Identify at least two problems with this design from an encapsulation perspective.
    //    //Two Problems(Encapsulation Issues)
    //    //Public Fields
    //    //Owner and Balance are declared as public fields.
    //    //Any external code can directly modify them.
    //    //Example:
    //    //account.Balance = -100000;


    //    //No Validation in Withdraw
    //    //The Withdraw method subtracts money without checking:
    //    //If amount is negative
    //    //If balance is sufficient
    //    //account.Withdraw(1000000);

    //    #endregion
    //    #region b) Describe how you would fix this class to follow proper encapsulation principles. You do not need to write the full code.
    //    //        How to Fix It(Encapsulation Principles)
    //    //T       follow proper encapsulation:
    //    //        Step 1: Make fields private
    //    private string owner;
    //        private double balance;
    //    //Step 2: Provide public properties with validation
    //    public string Owner { get; set; }
    //    public double Balance { get; private set; }
    //    #endregion Explain why exposing fields directly (as public) is considered a bad practice in OOP. 
    //    #region c) Explain why exposing fields directly (as public) is considered a bad practice in OOP.
    //    //Exposing fields as public is bad practice in OOP because it breaks encapsulation.
    //    //This allows any code to change the data directly without validation or control, which may lead to invalid or inconsistent data.
    //    //Using properties instead allows adding validation and controlling how the data is accessed or modified.
    //    #endregion
    //    #endregion

    //    #region  Q02 : What is the difference between a field and a property in C#? Can a property contain logic? Give an example of a read-only property that returns a calculated value

    //    //Field:    A field is a variable declared inside a class and used to store data.
    //    class Person
    //    {
    //        public int age; // field
    //    }

    //    //Property:A property is used to access or modify data using get and set.
    //    class Person2
    //    {
    //        private int age;

    //        public int Age
    //        {
    //            get { return age; }
    //            set { age = value; }
    //        }
    //    }

    //    //===========================
    //    //Read-only calculated property example:
    //    class Rectangle
    //    {
    //        public int Width { get; set; }
    //        public int Height { get; set; }

    //        public int Area
    //        {
    //            get { return Width * Height; }
    //        }
    //    }
    //    #region Q3 : Look at the following code and answer the questions below

    //    public class StudentRegister
    //    {
    //        private string[] names = new string[5];

    //        public string this[int index]
    //        {
    //            get { return names[index]; }
    //            set { names[index] = value; }
    //        }
    //    }
    //    #region a) What is `this[int index]` called? Explain its purpose.
    //    //this[int index] is called an Indexer
    //    //Its purpose is to allow an object of the class to be accessed like an array
    //    //So instead of calling a method, we can use square brackets[] to get or set values
    //    //ex=========================
    //    //StudentRegister register = new StudentRegister();
    //    //register[0] = "Ali";
    //    //Console.WriteLine(register[0]);
    //    #endregion
    //    #region b) What happens if someone writes `register[10] = "Ali";` ? How would you make the indexer safer?
    //    //The array size is 5, so index 10 is outside the range
    //    //This will cause a IndexOutOfRangeException at runtime
    //    //To make it safer, we can check the index before using it
    //    //public string this[int index]
    //    //{
    //    //    get
    //    //    {
    //    //        if (index >= 0 && index < names.Length)
    //    //            return names[index];
    //    //        else
    //    //            return "Invalid index";
    //    //    }
    //    //    set
    //    //    {
    //    //        if (index >= 0 && index < names.Length)
    //    //            names[index] = value;
    //    //    }
    //    //}
    //    #endregion

    //    #region c) Can a class have more than one indexer? If yes, give an example of when that would be useful.

    //    //Yes.A class can have multiple indexers, as long as they have different parameter types or different parameter lists

    //    //public class StudentRegister
    //    //{
    //    //    private string[] names = new string[5];
    //    //    private Dictionary<string, int> studentIDs = new Dictionary<string, int>();

    //    //    // Index by number
    //    //    public string this[int index]
    //    //    {
    //    //        get { return names[index]; }
    //    //        set { names[index] = value; }
    //    //    }

    //    //    // Index by student name
    //    //    public int this[string name]
    //    //    {
    //    //        get { return studentIDs[name]; }
    //    //        set { studentIDs[name] = value; }
    //    //    }
    //    //}
    //    //register[0] = "Ali";        // access by position
    //    //int id = register["Ali"];   // access by name
    //    #endregion

    //    #endregion

    //    #endregion


    //    #region Q4 : Consider the following code and answer the questions below

    //    //public class Order
    //    //{
    //    //    public static int TotalOrders = 0; public string Item; public Order(string item) { Item = item; TotalOrders++; 
    //    //}

    //        #region a) What does the static keyword mean on TotalOrders? How is it different from the Item field?

    //        //static means the variable belongs to the class, not to each object.
    //        //TotalOrders is shared by all objects of the class.
    //        //Every time a new Order is created, TotalOrders increases by 1
    //        Order o1 = new Order("Book");
    //        Order o2 = new Order("Pen");

    //        //Now TotalOrders = 2.
    //        //But Item is not static, so each object has its own value.

    //        //Example:

    //        //o1.Item = "Book"
    //        //o2.Item = "Pen"


    //        #endregion


    //        #region b) Can a static method inside `Order` access the `Item` field directly? Why or why not?
    //        //No, it cannot access it directly.
    //        //Because Item is not static and belongs to an object, while a static method belongs to the class.
    //        //A static method does not know which object’s Item to use.
    //        //To access Item, the static method must use an object of the class.

    //        //Example:
    //        public static void ShowItem(Order o)
    //        {
    //            Console.WriteLine(o.Item);
    //        }

    //        #endregion
    //    #endregion

    //    //    static void Main(string[] args)
    //    //{
    //    //    Console.WriteLine("Hello, World!");
    //    //}

    //}

    #endregion

    #region part 2  Practical (Extending the Movie Ticket Booking System)

    enum TicketType
    {
        Standard = 0,
        VIP = 1,
        IMAX = 2
    }

    struct SeatLocation
    {
        public char Row;
        public int Number;

        public SeatLocation(char row, int number)
        {
            Row = row;
            Number = number;
        }

        public override string ToString() => $"{Row}-{Number}";
    }

    
    class Ticket
    {
        private static int ticketCounter = 0;

        public static int GetTotalTicketsSold() => ticketCounter;

        private string _movieName = "Unknown";
        private double _price = 1.0;

        public int TicketId { get; private set; }

        public string MovieName
        {
            get => _movieName;
            set
            {
                if (!string.IsNullOrEmpty(value))
                    _movieName = value;
            }
        }

        public TicketType Type { get; set; }

        public SeatLocation Seat { get; set; }

        public double Price
        {
            get => _price;
            set
            {
                if (value > 0)
                    _price = value;
                
            }
        }


        public double PriceAfterTax => _price * 1.14;


        public Ticket(string movieName, TicketType type, SeatLocation seat, double price)
        {
            ticketCounter++;
            TicketId = ticketCounter;

            MovieName = movieName;
            Type = type;
            Seat = seat;
            Price = price;
        }

        public override string ToString()
            => $"Ticket #{TicketId} | {MovieName} | {Type} | Seat: {Seat} | Price: {Price} EGP | After Tax: {PriceAfterTax:0.##} EGP";
    }

  
    class Cinema
    {
        private Ticket[] _tickets = new Ticket[20];

        public Ticket this[int index]
        {
            get
            {
                if (index < 0 || index >= _tickets.Length)
                    return null;
                return _tickets[index];
            }
            set
            {
                if (index < 0 || index >= _tickets.Length)
                    return;
                _tickets[index] = value;
            }
        }

   
        public Ticket GetMovieByName(string movieName)
        {
            foreach (var t in _tickets)
                if (t != null && t.MovieName.Equals(movieName, StringComparison.OrdinalIgnoreCase))
                    return t;
            return null;
        }

    
        public bool AddTicket(Ticket t)
        {
            for (int i = 0; i < _tickets.Length; i++)
            {
                if (_tickets[i] == null)
                {
                    _tickets[i] = t;
                    return true;
                }
            }
            return false; // cinema full
        }
    }

 
    static class BookingHelper
    {
        private static int _refCounter = 0;

        public static double CalcGroupDiscount(int numberOfTickets, double pricePerTicket)
        {
            double total = numberOfTickets * pricePerTicket;
            return numberOfTickets >= 5 ? total * 0.90 : total;
        }

        public static string GenerateBookingReference()
        {
            _refCounter++;
            return $"BK-{_refCounter}";
        }
    }

    class Program
    {
        static void Main()
        {
            Cinema cinema = new Cinema();

            Console.WriteLine("========== Ticket Booking ==========\n");

            // ── Enter data for 3 tickets ──────────
            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine($"Enter data for Ticket {i}:");

                Console.Write("Movie Name: ");
                string movieName = Console.ReadLine();

                Console.Write("Ticket Type (0=Standard, 1=VIP, 2=IMAX): ");
                int typeInput = int.Parse(Console.ReadLine());
                TicketType type = (TicketType)typeInput;

                Console.Write("Seat Row (A-Z): ");
                char row = Console.ReadLine().ToUpper()[0];

                Console.Write("Seat Number: ");
                int seatNum = int.Parse(Console.ReadLine());

                Console.Write("Price: ");
                double price = double.Parse(Console.ReadLine());

                Ticket ticket = new Ticket(movieName, type, new SeatLocation(row, seatNum), price);
                cinema.AddTicket(ticket);

                Console.WriteLine();
            }

            Console.WriteLine("========== All Tickets ==========\n");
            for (int i = 0; i < 3; i++)
            {
                Ticket t = cinema[i];
                if (t != null)
                    Console.WriteLine(t);
            }

     
            Console.WriteLine("\n========== Search by Movie ==========");
            Console.Write("Enter movie name to search: ");
            string search = Console.ReadLine();

            Ticket found = cinema.GetMovieByName(search);
            if (found != null)
                Console.WriteLine($"Found: Ticket #{found.TicketId} | {found.MovieName} | {found.Type} | Seat: {found.Seat} | Price: {found.Price} EGP");
            else
                Console.WriteLine("Not found.");

            Console.WriteLine("\n========== Statistics ==========");
            Console.WriteLine($"Total Tickets Sold: {Ticket.GetTotalTicketsSold()}");

            Console.WriteLine($"\nBooking Reference 1: {BookingHelper.GenerateBookingReference()}");
            Console.WriteLine($"Booking Reference 2: {BookingHelper.GenerateBookingReference()}");

            double groupTotal = BookingHelper.CalcGroupDiscount(5, 80);
            Console.WriteLine($"\nGroup Discount (5 tickets x 80 EGP): {groupTotal} EGP (10% off applied)");
        }
    }
    #endregion
}
