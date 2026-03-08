namespace Domain.Entites
{
    public class AuditLog
    {
        public long Id { get; set; }
        public string TableName { get; set; }
        public string Operation { get; set; } // Added, Modified, Deleted
        public string RecordData { get; set; } // Full JSON snapshot
        public string PrimaryKey { get; set; } // JSON of primary key values
        public string ChangedColumns { get; set; } // Comma separated list
        public int UserId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}