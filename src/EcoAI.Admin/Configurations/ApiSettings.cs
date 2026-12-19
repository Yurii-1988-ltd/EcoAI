namespace EcoAI.Admin.Configurations;

public sealed class ApiSettings
{
    public const string SectionName = "ApiSettings";
    public const string ApiBaseUrlKey = "ApiBaseUrl";
    public string ApiBaseUrl { get; set; } = string.Empty;
}
