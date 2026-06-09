using System;
using MovieTicketBookingSystem.Interfaces;

namespace MovieTicketBookingSystem.Services
{
    public class UpiPaymentService : IPaymentService
    {
        public void ProcessPayment(decimal amount)
        {
            Console.WriteLine($"UPI Payment Successful : ₹{amount}");
        }
    }
}