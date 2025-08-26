using System.ComponentModel.DataAnnotations;
using KKESH_ROP.Enums;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace KKESH_ROP.Models;

public class Subscription
{
    [BsonId] 
    public ObjectId _id { get; set; }

    [Required] 
    public string MedicalCenterId { get; set; }

    [Required] 
    public SubscriptionType Type { get; set; }

    [Required] 
    public SubscriptionStatus Status { get; set; } = SubscriptionStatus.Active;

    public DateTime StartsAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime? ExpiresAtUtc { get; set; }

    public int? DurationDays { get; set; }

    public int? MaxRequests { get; set; }

    public int RequestsUsed { get; set; } = 0;

    public DateTime? NextBillingAtUtc { get; set; }

    public Timestamp Timestamp { get; set; }

    public string CreatedBy { get; set; }

    public string UpdatedBy { get; set; }

    public DateTime? CanceledAtUtc { get; set; }

    public string CancelReason { get; set; }

    public string Notes { get; set; }
}

