using System;
using MovieTicketBookingSystem.Interfaces;

namespace MovieTicketBookingSystem.Services
{
    public class CardPaymentService : IPaymentService
    {
        public void ProcessPayment(decimal amount)
        {
            Console.WriteLine($"Card Payment Successful : ₹{amount}");
        }
    }
}