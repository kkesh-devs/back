using System.ComponentModel.DataAnnotations;
using KKESH_ROP.Enums;
using KKESH_ROP.Models;

namespace KKESH_ROP.DTO.Subscription;

// ---------- CREATE ----------
public class CreateSubscriptionDto
{
    [Required] 
    public string MedicalCenterId { get; set; } = default!;

    [Required] 
    public SubscriptionType Type { get; set; }

    public DateTime? StartsAtUtc { get; set; }

    public DateTime? ExpiresAtUtc { get; set; }

    public int? DurationDays { get; set; }

    public int? MaxRequests { get; set; }

    public DateTime? NextBillingAtUtc { get; set; }

    public string Notes { get; set; }

    public string CreatedBy { get; set; }

}

public class UpdateSubscriptionDto
{
    public SubscriptionStatus? Status { get; set; }

    public DateTime? ExpiresAtUtc { get; set; }
    
    public int? DurationDays { get; set; }
    
    public int? MaxRequests { get; set; }
    
    public int? RequestsUsed { get; set; }

    public DateTime? NextBillingAtUtc { get; set; }

    public DateTime? CanceledAtUtc { get; set; }

    [MaxLength(300)]
    public string CancelReason { get; set; }

    [MaxLength(500)]
    public string Notes { get; set; }

    [MaxLength(100)]
    public string UpdatedBy { get; set; }
}

// ---------- GET BY ID (full response) ----------
public class SubscriptionDto
{
    public string Id { get; set; }
    
    public string MedicalCenterId { get; set; }
    
    public SubscriptionType Type { get; set; }
    
    public SubscriptionStatus Status { get; set; }

    public DateTime StartsAtUtc { get; set; }
    
    public DateTime? ExpiresAtUtc { get; set; }
    
    public int? DurationDays { get; set; }

    public int? MaxRequests { get; set; }
    
    public int RequestsUsed { get; set; }

    public DateTime? NextBillingAtUtc { get; set; }

    public Timestamp Timestamp { get; set; }

    public string CreatedBy { get; set; }
    
    public string UpdatedBy { get; set; }

    public DateTime? CanceledAtUtc { get; set; }
    
    public string CancelReason { get; set; }
    
    public string Notes { get; set; }
}