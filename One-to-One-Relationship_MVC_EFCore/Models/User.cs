namespace One_to_One_Relationship_MVC_EFCore.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public UserProfile Profile { get; set; }
    }
}
