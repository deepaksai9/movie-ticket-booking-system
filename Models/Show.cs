namespace MovieTicketBookingSystem.Models
{
    public class Show
    {
        public int ShowId { get; set; }
        public int MovieId { get; set; }
        public int TheaterId { get; set; }
        public string ShowTime { get; set; }

        public Show()
        {
        }

        public Show(int showId, int movieId, int theaterId, string showTime)
        {
            ShowId = showId;
            MovieId = movieId;
            TheaterId = theaterId;
            ShowTime = showTime;
        }
    }
}