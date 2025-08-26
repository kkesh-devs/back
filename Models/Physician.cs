using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using KKESH_ROP.Enums;

namespace KKESH_ROP.Models;

public class Physician
{
    [BsonId]
    public ObjectId _id { get; set; }

    [BsonElement("firstName")]
    public string FirstName { get; set; }
    
    [BsonElement("middleName")]
    public string MiddleName { get; set; }
    
    [BsonElement("lastName")]
    public string LastName { get; set; }

    [BsonElement("mobile")]
    public string Mobile { get; set; }
    
    [BsonElement("country")]
    public string Country { get; set; }
    
    [BsonElement("city")]
    public string City { get; set; }
    
    [BsonElement("hospitalName")]
    public string HospitalName { get; set; }
    
    [BsonElement("userId")]
    public string UserId { get; set; }
    
    [BsonElement("status")]
    public PhysicianStatus Status { get; set; }
    
    
    [BsonElement("isAvailable")]
    public bool isAvailable { get; set; }
    
    [BsonElement("maxRequestsReached")]
    public bool MaxRequestsReached { get; set; }
    
    [BsonElement("succeededRequests")]
    public int SucceededRequests { get; set; }
    
    [BsonElement("allowedRequests")]
    public int AllowedRequests { get; set; }
    
    [BsonElement("lastAssignedDate")]
    public DateTime LastAssignedDate { get; set; }
}