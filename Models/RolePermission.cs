namespace CUSO_FinalProject.Models
{
    public class RolePermission
    {
        public int Id { get; set; }
        public string Role { get; set; }  // Admin, Trainer, Member
        public int PermissionId { get; set; }
        public Permission Permission { get; set; }
    }
}
