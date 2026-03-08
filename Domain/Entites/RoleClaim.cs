namespace Domain.Entites
{
    public class RoleClaim
    {
        public long ClaimId { get; set; }
        public Claim Claim { get; set; }
        public long RoleId { get; set; }
        public Role Role { get; set; }
    }
}