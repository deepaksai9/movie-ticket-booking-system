using System;

namespace MovieTicketBookingSystem.Models
{
    public class Booking
    {
        public int BookingId { get; set; }
        public Customer Customer { get; set; }
        public Movie Movie { get; set; }
        public Theater Theater { get; set; }
        public Show Show { get; set; }
        public int TicketCount { get; set; }
        public decimal Amount { get; set; }
        public DateTime BookingDate { get; set; }

        public Booking()
        {
        }

        public Booking(int bookingId, Customer customer, Movie movie,
                       Theater theater, Show show, int ticketCount,
                       decimal amount, DateTime bookingDate)
        {
            BookingId = bookingId;
            Customer = customer;
            Movie = movie;
            Theater = theater;
            Show = show;
            TicketCount = ticketCount;
            Amount = amount;
            BookingDate = bookingDate;
        }
    }
}