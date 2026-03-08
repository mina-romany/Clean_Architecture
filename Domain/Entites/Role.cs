namespace Domain.Entites
{
    public class Role : BaseEntity<long>
    {
        public string Name { get; set; }

        public ICollection<UserRole>? UserRoles { get; set; }
        public ICollection<RoleClaim>? RoleClaims { get; set; }
    }
}