namespace Domain.Entites
{
    public class Claim : BaseEntity<long>
    {
        public string Name { get; set; }
        public string Value { get; set; }

        public ICollection<RoleClaim>? RoleClaims { get; set; }
        public ICollection<UserClaim>? UserClaims { get; set; }
    }
}
