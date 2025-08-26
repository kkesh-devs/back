using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace KKESH_ROP.Models;

public class OtpCode
{
    [BsonId]
    public ObjectId _id { get; set; }

    [BsonElement("email")]
    public string Email { get; set; }
    
    [BsonElement("code")]
    public string Code { get; set; }
    
    [BsonElement("createdAt")]
    public DateTime CreatedAt { get; set; }
    
    [BsonElement("expiresAt")]
    public DateTime ExpiresAt { get; set; }
    
    [BsonElement("isUsed")]
    public bool IsUsed { get; set; } = false;
}