namespace MovieAppWeb.Entity
{
    public class Crew
    {
        public int CrewId { get; set; }
        public Movie Movie { get; set; } // Navigation Property
        public int MovieId { get; set; }
        public Person Person { get; set; } // Navigation Property
        public int PersonId { get; set; }
        public string Job { get; set; }
    }
}
