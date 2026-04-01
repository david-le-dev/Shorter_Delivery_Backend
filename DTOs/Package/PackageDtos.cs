using ShorterDelivery.Api.Models;
using System.ComponentModel.DataAnnotations;
namespace ShorterDelivery.Api.DTOs.Package;


public class PackageResponseDto
{
     public string id { get; set; } = string.Empty;
    public string trackingId { get; set; } = string.Empty;
    public string name { get; set; } = string.Empty;
    public string phone { get; set; } = string.Empty;
    public string email { get; set; } = string.Empty;
    public string address { get; set; } = string.Empty;
   
   public double Latitude { get; set; }
   public double Longtitude { get; set; }
   public PackageStatus status { get; set; }

   public string etaText { get; set; } = string.Empty;
   public string notes { get; set; } = string.Empty;
}
public class CreatePackageRequestDto
{
     [Required]
     public string trackingId { get; set; } = string.Empty;
    [Required]
    public string name { get; set; } = string.Empty;
    [Required]
    [Phone]
    public string phone { get; set; } = string.Empty;
    [Required]
    [EmailAddress]
    public string email { get; set; } = string.Empty;
    [Required]
    public string address { get; set; } = string.Empty;
   
   [Range(-90, 90)]
   public double Latitude { get; set; }
   [Range(-180, 180)]
   public double Longtitude { get; set; }
   public PackageStatus status { get; set; } = PackageStatus.Unassigned;

   public string etaText { get; set; } = string.Empty;
   public string notes { get; set; } = string.Empty;
}
public class UpdatedPackageRequestDto
{
      
 [Required]
 public string trackingId { get; set; } = string.Empty;
    [Required]
    public string name { get; set; } = string.Empty;
    [Required]
    [Phone]
    public string phone { get; set; } = string.Empty;
    [Required]
    [EmailAddress]
    public string email { get; set; } = string.Empty;
    [Required]
    public string address { get; set; } = string.Empty;
   
   [Range(-90, 90)]
   public double Latitude { get; set; }
   [Range(-180, 180)]
   public double Longtitude { get; set; }
   public PackageStatus status { get; set; } = PackageStatus.Unassigned;

   public string etaText { get; set; } = string.Empty;
   public string notes { get; set; } = string.Empty;
}
