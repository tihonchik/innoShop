namespace Product.Service.BusinessLogicLayer.Options;

public class JwtOptions
{
    public const string SectionName = "JwtOptions";
    public string Key { get; set; } = null!;
    public string Issuer { get; set; } = null!;
    public string Audience { get; set; } = null!;
    public int LifeTimeInMins { get; set; } = 60;
}