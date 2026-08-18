namespace ArcheryTracker.ApplicationCore.Models
{
    public class Round
    {
        public int Id { get; set; }
        public List<End> Ends { get; set; } = new List<End>();
        public bool IsComplete { get; set; }
    }
}
