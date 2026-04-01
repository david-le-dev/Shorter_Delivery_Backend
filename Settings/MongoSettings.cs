namespace ShorterDelivery.Api.Settings;

public class MongoSettings
{
    public string ConnectionString {get; set;} = string.Empty;
    public string DatabaseName{get; set;} = string.Empty;
    public string UsersCollection {get; set;} = "Users";
    public string PackagesCollection { get; set; } = string.Empty;
}