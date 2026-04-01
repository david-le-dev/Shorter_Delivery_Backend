using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ShorterDelivery.Api.Models;

public enum PackageStatus
{
    Unassigned, Assigned, PickedUp, Delivered, Issue

}

public class PackageItem
{
    [BsonId]
    [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
    public string id { get; set; } = string.Empty;
    public string trackingId { get; set; } = string.Empty;
    public string name { get; set; } = string.Empty;
    public string phone { get; set; } = string.Empty;
    public string email { get; set; } = string.Empty;
    public string address { get; set; } = string.Empty;
   
   public double Latitude { get; set; }
   public double Longtitude { get; set; }
   public PackageStatus status { get; set; } = PackageStatus.Unassigned;
   public string etaText { get; set; } = string.Empty;
   public string notes { get; set; } = string.Empty;
}

