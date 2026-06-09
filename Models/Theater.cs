namespace MovieTicketBookingSystem.Models
{
    public class Theater
    {
        public int TheaterId { get; set; }
        public string TheaterName { get; set; }
        public string Location { get; set; }

        public Theater()
        {
        }

        public Theater(int theaterId, string theaterName, string location)
        {
            TheaterId = theaterId;
            TheaterName = theaterName;
            Location = location;
        }
    }
}