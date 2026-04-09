using System.Xml.Linq;

namespace C__OOP_Assignment04
{

    #region theoritical
    #region Q1
    //Static Binding: method resolved at compile time(non-virtual methods, overloading).
    //Dynamic Binding: method resolved at runtime(overriding with virtual / override).
    #endregion

    #region Q2
    //Method Overloading: same method name, different parameters, same class.
    //Method Overriding: same method name and parameters, parent + child classes.
    #endregion

    #region Q3
    //virtual  --> method can be overridden.
    //override --> overrides parent method.
    //sealed   --> prevents further overriding.
    //new      --> hides parent method. 
    #endregion

    #endregion



    #region Base Class
    public abstract class Ticket
    {
        private static int counter = 0;

        public int TicketId { get; }
        public string MovieName { get; set; }

        protected decimal price;
        public decimal Price
        {
            get => price;
            set
            {
                if (value > 0)
                    price = value;
            }
        }

        public decimal PriceAfterTax => Price * 1.14m;

        protected Ticket(string movieName, decimal price)
        {
            counter++;
            TicketId = counter;
            MovieName = movieName;
            Price = price;
        }

        public static int GetTotalTickets()
        {
            return counter;
        }

        // Overload 1
        public void SetPrice(decimal newPrice)
        {
            Price = newPrice;
        }

        // Overload 2
        public void SetPrice(decimal basePrice, decimal multiplier)
        {
            Price = basePrice * multiplier;
        }

        // Virtual for polymorphism
        public virtual void PrintTicket()
        {
            Console.WriteLine($"Ticket #{TicketId} | {MovieName} | Price: {Price} EGP | After Tax: {PriceAfterTax:F2} EGP");
        }
    }
    #endregion

    #region Standard Ticket
    public sealed class StandardTicket : Ticket
    {
        public string SeatNumber { get; set; }

        public StandardTicket(string movieName, decimal price, string seatNumber)
            : base(movieName, price)
        {
            SeatNumber = seatNumber;
        }

        public override void PrintTicket()
        {
            base.PrintTicket();
            Console.WriteLine($"Seat: {SeatNumber}");
        }
    }
    #endregion

    #region VIP Ticket
    public sealed class VIPTicket : Ticket
    {
        public bool LoungeAccess { get; set; }
        public decimal ServiceFee { get; } = 50m;

        public VIPTicket(string movieName, decimal price, bool loungeAccess)
            : base(movieName, price)
        {
            LoungeAccess = loungeAccess;
        }

        public override void PrintTicket()
        {
            base.PrintTicket();
            Console.WriteLine($"Lounge: {(LoungeAccess ? "Yes" : "No")} | Service Fee: {ServiceFee} EGP");
        }
    }
    #endregion

    #region IMAX Ticket
    public sealed class IMAXTicket : Ticket
    {
        public bool Is3D { get; set; }

        public IMAXTicket(string movieName, decimal price, bool is3D)
            : base(movieName, is3D ? price + 30m : price)
        {
            Is3D = is3D;
        }

        public override void PrintTicket()
        {
            base.PrintTicket();
            Console.WriteLine($"IMAX 3D: {(Is3D ? "Yes" : "No")}");
        }
    }
    #endregion

    #region Projector
    public class Projector
    {
        public void Start()
        {
            Console.WriteLine("Projector started.");
        }

        public void Stop()
        {
            Console.WriteLine("Projector stopped.");
        }
    }
    #endregion

    #region Cinema
    public class Cinema
    {
        private Ticket[] tickets = new Ticket[20];
        private Projector projector = new Projector();

        public void AddTicket(Ticket t)
        {
            for (int i = 0; i < tickets.Length; i++)
            {
                if (tickets[i] == null)
                {
                    tickets[i] = t;
                    break;
                }
            }
        }

        public void PrintAllTickets()
        {
            Console.WriteLine("\n========== All Tickets ==========");
            foreach (var t in tickets)
            {
                if (t != null)
                    t.PrintTicket();   // polymorphism here
            }
        }

        public void OpenCinema()
        {
            Console.WriteLine("========== Cinema Opened ==========");
            projector.Start();
        }

        public void CloseCinema()
        {
            Console.WriteLine("\n========== Cinema Closed ==========");
            projector.Stop();
        }
    }
    #endregion

    #region Program
    class Program
    {
        static void ProcessTicket(Ticket t)
        {
            Console.WriteLine("\n========== Process Single Ticket ==========");
            t.PrintTicket();
        }

        static void Main()
        {
            Cinema cinema = new Cinema();

            cinema.OpenCinema();

            // Create Tickets
            StandardTicket t1 = new StandardTicket("Inception", 120m, "A-5");
            VIPTicket t2 = new VIPTicket("Avengers", 200m, true);
            IMAXTicket t3 = new IMAXTicket("Dune", 150m, false);

            // SetPrice
            Console.WriteLine("\n========== SetPrice Test ==========");
            t1.SetPrice(150m);
            Console.WriteLine("Setting price directly: 150");

            t3.SetPrice(100m, 1.5m);
            Console.WriteLine("Setting price with multiplier: 100 x 1.5 = 150");

            // Add Tickets
            cinema.AddTicket(t1);
            cinema.AddTicket(t2);
            cinema.AddTicket(t3);

            // Print All
            cinema.PrintAllTickets();

            // Process single ticket
            ProcessTicket(t2);

            cinema.CloseCinema();
        }
    }
    #endregion
}
