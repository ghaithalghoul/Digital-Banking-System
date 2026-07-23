namespace Digital_Banking_System.Models
{
    public class Permissions
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public ICollection<UserPermissions> UserPermissions { get; set; } = [];
    }
}
