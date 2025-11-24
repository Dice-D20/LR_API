using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Club_Org.Models
{
    public class Category
    {
        [BsonId]
        [BsonRepresentation(BsonType.String)] 
        public Guid Id { get; set; } = Guid.NewGuid();

        [BsonElement("name")]
        public string Name { get; set; }

        [BsonElement("description")]
        public string? Description { get; set; }
    }
}