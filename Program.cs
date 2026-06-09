using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using MovieTicketBookingSystem.Models;
using MovieTicketBookingSystem.Interfaces;
using MovieTicketBookingSystem.Services;
using MovieTicketBookingSystem.Exceptions;

namespace MovieTicketBookingSystem
{
    class Program
    {
        static List<Movie> movies = new List<Movie>();
        static List<Theater> theaters = new List<Theater>();
        static List<Show> shows = new List<Show>();
        static List<Customer> customers = new List<Customer>();

        static void Main(string[] args)
        {
            Console.WriteLine("Loading Data...");

            LoadMovies();
            LoadTheaters();
            LoadShows();
            LoadCustomers();

            while (true)
            {
                Console.WriteLine("\n========================================");
                Console.WriteLine("MOVIE TICKET BOOKING SYSTEM");
                Console.WriteLine("========================================");
                Console.WriteLine("1. View Movies");
                Console.WriteLine("2. View Customers");
                Console.WriteLine("3. Book Ticket");
                Console.WriteLine("4. View Booking History");
                Console.WriteLine("5. Exit");

                Console.Write("Choose Option: ");

                int choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    

    case 1:

        ViewMovies();

        break;



    case 2:

        ViewCustomers();

        break;



    case 3:

        BookTicket();

        break;



    case 4:

        ViewBookingHistory();

        break;



    case 5:

        Console.WriteLine("Application Closed");

        return;



    default:

        Console.WriteLine("Invalid Option");

        break;
                }
            }
        }
        static void BookTicket()
{
    try
    {
        ViewCustomers();

        Console.Write("\nEnter Customer Id: ");
        int customerId = Convert.ToInt32(Console.ReadLine());

        Customer customer = customers
            .FirstOrDefault(c => c.CustomerId == customerId);

        if (customer == null)
            throw new BookingException("Invalid Customer");

        ViewMovies();

        Console.Write("\nEnter Movie Id: ");
        int movieId = Convert.ToInt32(Console.ReadLine());

        Movie movie = movies
            .FirstOrDefault(m => m.MovieId == movieId);

        if (movie == null)
            throw new BookingException("Invalid Movie");

        var availableShows = shows
            .Where(s => s.MovieId == movieId)
            .ToList();

        if (availableShows.Count == 0)
            throw new BookingException("No Shows Available");

        Console.WriteLine("\nAvailable Shows:");

        foreach (var show in availableShows)
        {
            Console.WriteLine($"{show.ShowId}. {show.ShowTime}");
        }

        Console.Write("\nEnter Show Id: ");
        int showId = Convert.ToInt32(Console.ReadLine());

        Show selectedShow = availableShows
            .FirstOrDefault(s => s.ShowId == showId);

        if (selectedShow == null)
            throw new BookingException("Invalid Show");

        Console.Write("\nEnter Ticket Count: ");
        int ticketCount = Convert.ToInt32(Console.ReadLine());

        if (ticketCount <= 0)
            throw new BookingException("Invalid Ticket Count");

        decimal amount = movie.TicketPrice * ticketCount;

        Console.WriteLine($"\nMovie Price : ₹{movie.TicketPrice}");
        Console.WriteLine($"Ticket Count : {ticketCount}");
        Console.WriteLine($"Amount : ₹{amount}");

        Console.WriteLine($"\nCustomer Balance : ₹{customer.WalletBalance}");
        Console.WriteLine($"Required Amount : ₹{amount}");

        if (customer.WalletBalance < amount)
            throw new BookingException("Insufficient Balance");

        Console.WriteLine("\nSelect Payment Method");
        Console.WriteLine("1. UPI");
        Console.WriteLine("2. Card");

        Console.Write("Choose Option: ");
        int paymentChoice = Convert.ToInt32(Console.ReadLine());

        IPaymentService paymentService = null!;

switch (paymentChoice)
{
    case 1:
        paymentService = new UpiPaymentService();
        break;

    case 2:
        paymentService = new CardPaymentService();
        break;

    default:
        throw new BookingException("Invalid Payment Option");
}

paymentService.ProcessPayment(amount);

        paymentService.ProcessPayment(amount);

        customer.WalletBalance -= amount;

        INotificationService notificationService =
            new EmailNotificationService();

        notificationService.SendNotification("Booking Successful");

        Theater theater = theaters
            .FirstOrDefault(t => t.TheaterId == selectedShow.TheaterId);

        string bookingData =
$@"Customer : {customer.CustomerName}
Movie : {movie.MovieName}
Theater : {theater.TheaterName}
Show : {selectedShow.ShowTime}
Tickets : {ticketCount}
Amount : {amount}
Remaining Balance : {customer.WalletBalance}
Date : {DateTime.Now:yyyy-MM-dd}
----------------------------------";

        File.AppendAllText(
            @"Bookings\bookings.txt",
            bookingData + Environment.NewLine);

        Console.WriteLine("\nBooking Completed Successfully");
    }
    catch (BookingException ex)
    {
        Console.WriteLine($"\nBooking Failed : {ex.Message}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\nError : {ex.Message}");
    }
}

        static void LoadMovies()
        {
            string[] lines = File.ReadAllLines(@"Data\movies.txt");

            foreach (string line in lines)
            {
                string[] data = line.Split('|');

                movies.Add(new Movie
                {
                    MovieId = int.Parse(data[0]),
                    MovieName = data[1],
                    Language = data[2],
                    Duration = int.Parse(data[3]),
                    TicketPrice = decimal.Parse(data[4])
                });
            }
        }
        static void ViewBookingHistory()
{
    try
    {
        string path = @"Bookings\bookings.txt";

        if (!File.Exists(path))
        {
            Console.WriteLine("\nNo Booking History Found");
            return;
        }

        string history = File.ReadAllText(path);

        if (string.IsNullOrWhiteSpace(history))
        {
            Console.WriteLine("\nNo Bookings Available");
            return;
        }

        Console.WriteLine("\n========================================");
        Console.WriteLine("BOOKING HISTORY");
        Console.WriteLine("========================================");

        Console.WriteLine(history);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\nError : {ex.Message}");
    }
}

        static void LoadTheaters()
        {
            string[] lines = File.ReadAllLines(@"Data\theaters.txt");

            foreach (string line in lines)
            {
                string[] data = line.Split('|');

                theaters.Add(new Theater
                {
                    TheaterId = int.Parse(data[0]),
                    TheaterName = data[1],
                    Location = data[2]
                });
            }
        }

        static void LoadShows()
        {
            string[] lines = File.ReadAllLines(@"Data\shows.txt");

            foreach (string line in lines)
            {
                string[] data = line.Split('|');

                shows.Add(new Show
                {
                    ShowId = int.Parse(data[0]),
                    MovieId = int.Parse(data[1]),
                    TheaterId = int.Parse(data[2]),
                    ShowTime = data[3]
                });
            }
        }

        static void LoadCustomers()
        {
            string[] lines = File.ReadAllLines(@"Data\customers.txt");

            foreach (string line in lines)
            {
                string[] data = line.Split('|');

                customers.Add(new Customer
                {
                    CustomerId = int.Parse(data[0]),
                    CustomerName = data[1],
                    WalletBalance = decimal.Parse(data[2])
                });
            }
        }

        static void ViewMovies()
        {
            foreach (Movie movie in movies)
            {
                Console.WriteLine($"\nMovie Id : {movie.MovieId}");
                Console.WriteLine($"Movie Name : {movie.MovieName}");
                Console.WriteLine($"Language : {movie.Language}");
                Console.WriteLine($"Duration : {movie.Duration}");
                Console.WriteLine($"Ticket Price : ₹{movie.TicketPrice}");
            }
        }

        static void ViewCustomers()
        {
            foreach (Customer customer in customers)
            {
                Console.WriteLine($"\nCustomer Id : {customer.CustomerId}");
                Console.WriteLine($"Customer Name : {customer.CustomerName}");
                Console.WriteLine($"Wallet Balance : ₹{customer.WalletBalance}");
            }
        }
    }
}