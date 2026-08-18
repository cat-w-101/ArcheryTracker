using ArcheryTracker.ApplicationCore.Enums;

namespace ArcheryTracker.ApplicationCore.Entities
{
    public class Archer
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string HomeState { get; set; }
        public Gender Gender { get; set; }
        public DateTime DateOfBirth { get; set; }
    }
}
