namespace _bk12.Models
{
    public class MatchTicketViewModel
    {
        public int Match_ID { get; set; }
        public DateTime Schedule { get; set; }
        public string? Home_Club_Name { get; set; }
        public string? Home_Club_Logo { get; set; }
        public string? Away_Club_Name { get; set; }
        public string? Away_Club_Logo { get; set; }
        public string? Stadium_Name { get; set; }
        public string? Stadium_IMG { get; set; }
        public string? Stadium_Location { get; set; }
        public string? Map_Url { get; set; }
    }
}