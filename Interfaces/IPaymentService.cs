namespace MovieTicketBookingSystem.Interfaces
{
    public interface IPaymentService
    {
        void ProcessPayment(decimal amount);
    }
}