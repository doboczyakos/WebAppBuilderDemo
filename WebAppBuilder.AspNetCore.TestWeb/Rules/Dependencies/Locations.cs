using RuLeR.Runtime.Lists;

namespace WebAppBuilder.AspNetCore.TestWeb.Rules.Dependencies
{
    public interface ILocations
    {
        List GetCountries();

        List GetCities(string? country);
    }

    public class Locations : ILocations
    {
        private static readonly Dictionary<string, string[]> Cities = new()
        {
            ["Austria"] = ["Graz", "Linz", "Salzburg", "Vienna"],
            ["Germany"] = ["Berlin", "Cologne", "Hamburg", "Munich"],
            ["Hungary"] = ["Budapest", "Debrecen", "Miskolc", "Szeged"],
            ["Italy"] = ["Florence", "Milan", "Naples", "Rome"],
            ["Slovakia"] = ["Bratislava", "Nitra", "Poprad", "Trnava"]
        };

        public List GetCountries() => CreateList(Cities.Keys);

        public List GetCities(string? country) => CreateList(Cities.GetValueOrDefault(country ?? string.Empty) ?? []);

        private static List CreateList(IEnumerable<string> values) => new() { Items = values.Select(value => new ListItem { Value = value, Text = value }).ToArray() };
    }
}
