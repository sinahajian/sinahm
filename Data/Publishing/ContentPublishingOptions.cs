namespace SinaHM.Data.Publishing;

public sealed class ContentPublishingOptions
{
    public bool Enabled { get; set; }
    public string Repository { get; set; } = "sinahajian/sinahm";
    public string GitHubToken { get; set; } = string.Empty;
    public int QuietPeriodSeconds { get; set; } = 30;
}
