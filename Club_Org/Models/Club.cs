using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Club_Org.Models
{
    public class Club
    {
        [BsonId]
        [BsonRepresentation(BsonType.String)] 
        public Guid Id { get; set; } = Guid.NewGuid();

        [BsonElement("title")]
        public string Title { get; set; }

        [BsonElement("description")]
        public string? Description { get; set; }

        [BsonElement("type")]
        public string Type { get; set; }

        [BsonElement("maxMembers")]
        public int MaxMembers { get; set; } = 50;

        [BsonElement("categoryId")]
        [BsonRepresentation(BsonType.String)]
        public Guid? CategoryId { get; set; }
    }
}
