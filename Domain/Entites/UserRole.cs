namespace Domain.Entites
{
    public class UserRole : BaseEntity<long>
    {
        public long UserId { get; set; }
        public User User { get; set; }
        public long RoleId { get; set; }
        public Role Role { get; set; }
    }
}
