namespace Domain.Entites
{
    public class User : BaseEntity<long>
    {
        public int EmployeeNumber { get; set; }

        public ICollection<UserRole>? UserRoles { get; set; }
        public ICollection<UserClaim>? UserClaims { get; set; }
    }
}