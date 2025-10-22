namespace One_to_One_Relationship_MVC_EFCore.Models
{
    public class UserProfile
    {
        public int UserId { get; set; }      // PK & FK (shared key pattern)
        public string Bio { get; set; }

        public User User { get; set; }
    }
}
