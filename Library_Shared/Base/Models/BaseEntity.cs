namespace Library_Shared.Base.Models
{
    public class BaseEntity<KeyType>
    {
        public KeyType? Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
