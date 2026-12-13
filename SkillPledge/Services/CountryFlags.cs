namespace SkillPledge.Services;

// Flag emoji for the countries of the BIP partner universities (and a few more)
public static class CountryFlags
{
    private static readonly Dictionary<string, string> Flags = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Austria"] = "🇦🇹", ["Belgium"] = "🇧🇪", ["Bulgaria"] = "🇧🇬", ["Croatia"] = "🇭🇷",
        ["Cyprus"] = "🇨🇾", ["Czechia"] = "🇨🇿", ["Czech Republic"] = "🇨🇿", ["Denmark"] = "🇩🇰",
        ["Estonia"] = "🇪🇪", ["Finland"] = "🇫🇮", ["France"] = "🇫🇷", ["Germany"] = "🇩🇪",
        ["Greece"] = "🇬🇷", ["Hungary"] = "🇭🇺", ["Ireland"] = "🇮🇪", ["Italy"] = "🇮🇹",
        ["Latvia"] = "🇱🇻", ["Lithuania"] = "🇱🇹", ["Luxembourg"] = "🇱🇺", ["Malta"] = "🇲🇹",
        ["Netherlands"] = "🇳🇱", ["Poland"] = "🇵🇱", ["Portugal"] = "🇵🇹", ["Romania"] = "🇷🇴",
        ["Serbia"] = "🇷🇸", ["Slovakia"] = "🇸🇰", ["Slovenia"] = "🇸🇮", ["Spain"] = "🇪🇸",
        ["Sweden"] = "🇸🇪", ["Turkey"] = "🇹🇷", ["Türkiye"] = "🇹🇷", ["Bosnia and Herzegovina"] = "🇧🇦",
        ["North Macedonia"] = "🇲🇰", ["Montenegro"] = "🇲🇪", ["Norway"] = "🇳🇴", ["Switzerland"] = "🇨🇭",
        ["United Kingdom"] = "🇬🇧", ["Ukraine"] = "🇺🇦"
    };

    public static string For(string? country) =>
        country is not null && Flags.TryGetValue(country.Trim(), out var flag) ? flag : "🌍";
}
