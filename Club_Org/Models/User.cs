using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Club_Org.Models
{
    public class User
    {
        [BsonId] 
        [BsonRepresentation(BsonType.String)] 
        public Guid Id { get; set; } = Guid.NewGuid();
        [BsonElement("fullName")]
        public string FullName { get; set; }
        [BsonElement("email")]
        public string Email { get; set; }
        [BsonElement("phone")]
        public string? Phone { get; set; }
        [BsonElement("role")]
        public UserRole Role { get; set; } = UserRole.Member;
    }
}
