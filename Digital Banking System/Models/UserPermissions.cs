namespace Digital_Banking_System.Models
{
    public class UserPermissions
    {
        public int UserId { get; set; }
        public Users User { get; set; } = null!;
        public int PermissionId { get; set; }
        public Permissions Permission { get; set; } = null!;
    }
}
