namespace MovieAppWeb.Entity
{
    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string ImageUrl { get; set; }
        
        public Person Persons { get; set; }
    }
   
}
