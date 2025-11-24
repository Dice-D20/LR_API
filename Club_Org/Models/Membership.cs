using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Club_Org.Models
{
    public class Membership
    {
        [BsonId]
        [BsonRepresentation(BsonType.String)]
        public Guid Id { get; set; } = Guid.NewGuid();

        [BsonElement("userId")]
        [BsonRepresentation(BsonType.String)]
        public Guid UserId { get; set; }

        [BsonElement("role")]
        public MembershipRole Role { get; set; } 

        [BsonElement("joinedAt")]
        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
    }
}
