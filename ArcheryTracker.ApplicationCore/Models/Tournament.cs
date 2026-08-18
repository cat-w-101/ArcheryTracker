namespace ArcheryTracker.ApplicationCore.Models
{
    public class Tournament
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime UpdatedDate { get; set; }
        public List<Event> Events { get; set; } = new List<Event>();
    }
}
