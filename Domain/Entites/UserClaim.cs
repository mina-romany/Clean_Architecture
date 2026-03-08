namespace Domain.Entites
{
    public class UserClaim : BaseEntity<long>
    {
        public long UserId { get; set; }
        public User User { get; set; }
        public long ClaimId { get; set; }
        public Claim Claim { get; set; }
    }
}
