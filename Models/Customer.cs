namespace MovieTicketBookingSystem.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public decimal WalletBalance { get; set; }

        public Customer()
        {
        }

        public Customer(int customerId, string customerName, decimal walletBalance)
        {
            CustomerId = customerId;
            CustomerName = customerName;
            WalletBalance = walletBalance;
        }
    }
}