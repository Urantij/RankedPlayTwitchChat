using System.Text.Json;
using System.Text.Json.Serialization;
using RankedPlayTwitchChat.Tosu;

namespace RankedPlayTwitchChat.Utils;

public class FlagData
{
    [JsonPropertyName("iso")] public string Iso { get; }
    [JsonPropertyName("flag")] public string Flag { get; }

    public FlagData(string iso, string flag)
    {
        Iso = iso;
        Flag = flag;
    }
}

[JsonSerializable(typeof(FlagData[]))]
partial class FlagContext : JsonSerializerContext
{
}

public class Symbols
{
    private static readonly Dictionary<string, string> IsoToFlagDict = JsonSerializer.Deserialize<FlagData[]>(Data,
            new JsonSerializerOptions()
            {
                TypeInfoResolver = FlagContext.Default
            })
        .ToDictionary(k => k.Iso, v => v.Flag, StringComparer.OrdinalIgnoreCase);

    public static string? FindFlag(CountryCode code)
    {
        try
        {
            string? name = Enum.GetName(code);
            if (name == null)
                return null;

            try
            {
                var a = IsoToFlagDict.Count;
            }
            catch (Exception e)
            {
                throw;
            }

            if (IsoToFlagDict.TryGetValue(name, out string? flag))
                return flag;

            return null;
        }
        catch
        {
            return null;
        }
    }

    // https://gist.githubusercontent.com/filipemeneses/5a7d04a8198bfb1a756060c08d081805/raw/7665c1e80a4d5d6d3715570e0017b24827018146/countries.json
    private const string Data = """
                                [
                                  {
                                    "iso": "AD",
                                    "name": "Andorra",
                                    "unicode": "U+1F1E6 U+1F1E9",
                                    "flag": "🇦🇩"
                                  },
                                  {
                                    "iso": "AE",
                                    "name": "United Arab Emirates",
                                    "unicode": "U+1F1E6 U+1F1EA",
                                    "flag": "🇦🇪"
                                  },
                                  {
                                    "iso": "AF",
                                    "name": "Afghanistan",
                                    "unicode": "U+1F1E6 U+1F1EB",
                                    "flag": "🇦🇫"
                                  },
                                  {
                                    "iso": "AG",
                                    "name": "Antigua and Barbuda",
                                    "unicode": "U+1F1E6 U+1F1EC",
                                    "flag": "🇦🇬"
                                  },
                                  {
                                    "iso": "AI",
                                    "name": "Anguilla",
                                    "unicode": "U+1F1E6 U+1F1EE",
                                    "flag": "🇦🇮"
                                  },
                                  {
                                    "iso": "AL",
                                    "name": "Albania",
                                    "unicode": "U+1F1E6 U+1F1F1",
                                    "flag": "🇦🇱"
                                  },
                                  {
                                    "iso": "AM",
                                    "name": "Armenia",
                                    "unicode": "U+1F1E6 U+1F1F2",
                                    "flag": "🇦🇲"
                                  },
                                  {
                                    "iso": "AO",
                                    "name": "Angola",
                                    "unicode": "U+1F1E6 U+1F1F4",
                                    "flag": "🇦🇴"
                                  },
                                  {
                                    "iso": "AQ",
                                    "name": "Antarctica",
                                    "unicode": "U+1F1E6 U+1F1F6",
                                    "flag": "🇦🇶"
                                  },
                                  {
                                    "iso": "AR",
                                    "name": "Argentina",
                                    "unicode": "U+1F1E6 U+1F1F7",
                                    "flag": "🇦🇷"
                                  },
                                  {
                                    "iso": "AS",
                                    "name": "American Samoa",
                                    "unicode": "U+1F1E6 U+1F1F8",
                                    "flag": "🇦🇸"
                                  },
                                  {
                                    "iso": "AT",
                                    "name": "Austria",
                                    "unicode": "U+1F1E6 U+1F1F9",
                                    "flag": "🇦🇹"
                                  },
                                  {
                                    "iso": "AU",
                                    "name": "Australia",
                                    "unicode": "U+1F1E6 U+1F1FA",
                                    "flag": "🇦🇺"
                                  },
                                  {
                                    "iso": "AW",
                                    "name": "Aruba",
                                    "unicode": "U+1F1E6 U+1F1FC",
                                    "flag": "🇦🇼"
                                  },
                                  {
                                    "iso": "AX",
                                    "name": "Åland Islands",
                                    "unicode": "U+1F1E6 U+1F1FD",
                                    "flag": "🇦🇽"
                                  },
                                  {
                                    "iso": "AZ",
                                    "name": "Azerbaijan",
                                    "unicode": "U+1F1E6 U+1F1FF",
                                    "flag": "🇦🇿"
                                  },
                                  {
                                    "iso": "BA",
                                    "name": "Bosnia and Herzegovina",
                                    "unicode": "U+1F1E7 U+1F1E6",
                                    "flag": "🇧🇦"
                                  },
                                  {
                                    "iso": "BB",
                                    "name": "Barbados",
                                    "unicode": "U+1F1E7 U+1F1E7",
                                    "flag": "🇧🇧"
                                  },
                                  {
                                    "iso": "BD",
                                    "name": "Bangladesh",
                                    "unicode": "U+1F1E7 U+1F1E9",
                                    "flag": "🇧🇩"
                                  },
                                  {
                                    "iso": "BE",
                                    "name": "Belgium",
                                    "unicode": "U+1F1E7 U+1F1EA",
                                    "flag": "🇧🇪"
                                  },
                                  {
                                    "iso": "BF",
                                    "name": "Burkina Faso",
                                    "unicode": "U+1F1E7 U+1F1EB",
                                    "flag": "🇧🇫"
                                  },
                                  {
                                    "iso": "BG",
                                    "name": "Bulgaria",
                                    "unicode": "U+1F1E7 U+1F1EC",
                                    "flag": "🇧🇬"
                                  },
                                  {
                                    "iso": "BH",
                                    "name": "Bahrain",
                                    "unicode": "U+1F1E7 U+1F1ED",
                                    "flag": "🇧🇭"
                                  },
                                  {
                                    "iso": "BI",
                                    "name": "Burundi",
                                    "unicode": "U+1F1E7 U+1F1EE",
                                    "flag": "🇧🇮"
                                  },
                                  {
                                    "iso": "BJ",
                                    "name": "Benin",
                                    "unicode": "U+1F1E7 U+1F1EF",
                                    "flag": "🇧🇯"
                                  },
                                  {
                                    "iso": "BL",
                                    "name": "Saint Barthélemy",
                                    "unicode": "U+1F1E7 U+1F1F1",
                                    "flag": "🇧🇱"
                                  },
                                  {
                                    "iso": "BM",
                                    "name": "Bermuda",
                                    "unicode": "U+1F1E7 U+1F1F2",
                                    "flag": "🇧🇲"
                                  },
                                  {
                                    "iso": "BN",
                                    "name": "Brunei Darussalam",
                                    "unicode": "U+1F1E7 U+1F1F3",
                                    "flag": "🇧🇳"
                                  },
                                  {
                                    "iso": "BO",
                                    "name": "Bolivia",
                                    "unicode": "U+1F1E7 U+1F1F4",
                                    "flag": "🇧🇴"
                                  },
                                  {
                                    "iso": "BQ",
                                    "name": "Bonaire, Sint Eustatius and Saba",
                                    "unicode": "U+1F1E7 U+1F1F6",
                                    "flag": "🇧🇶"
                                  },
                                  {
                                    "iso": "BR",
                                    "name": "Brazil",
                                    "unicode": "U+1F1E7 U+1F1F7",
                                    "flag": "🇧🇷"
                                  },
                                  {
                                    "iso": "BS",
                                    "name": "Bahamas",
                                    "unicode": "U+1F1E7 U+1F1F8",
                                    "flag": "🇧🇸"
                                  },
                                  {
                                    "iso": "BT",
                                    "name": "Bhutan",
                                    "unicode": "U+1F1E7 U+1F1F9",
                                    "flag": "🇧🇹"
                                  },
                                  {
                                    "iso": "BV",
                                    "name": "Bouvet Island",
                                    "unicode": "U+1F1E7 U+1F1FB",
                                    "flag": "🇧🇻"
                                  },
                                  {
                                    "iso": "BW",
                                    "name": "Botswana",
                                    "unicode": "U+1F1E7 U+1F1FC",
                                    "flag": "🇧🇼"
                                  },
                                  {
                                    "iso": "BY",
                                    "name": "Belarus",
                                    "unicode": "U+1F1E7 U+1F1FE",
                                    "flag": "🇧🇾"
                                  },
                                  {
                                    "iso": "BZ",
                                    "name": "Belize",
                                    "unicode": "U+1F1E7 U+1F1FF",
                                    "flag": "🇧🇿"
                                  },
                                  {
                                    "iso": "CA",
                                    "name": "Canada",
                                    "unicode": "U+1F1E8 U+1F1E6",
                                    "flag": "🇨🇦"
                                  },
                                  {
                                    "iso": "CC",
                                    "name": "Cocos (Keeling) Islands",
                                    "unicode": "U+1F1E8 U+1F1E8",
                                    "flag": "🇨🇨"
                                  },
                                  {
                                    "iso": "CD",
                                    "name": "Congo",
                                    "unicode": "U+1F1E8 U+1F1E9",
                                    "flag": "🇨🇩"
                                  },
                                  {
                                    "iso": "CF",
                                    "name": "Central African Republic",
                                    "unicode": "U+1F1E8 U+1F1EB",
                                    "flag": "🇨🇫"
                                  },
                                  {
                                    "iso": "CG",
                                    "name": "Congo",
                                    "unicode": "U+1F1E8 U+1F1EC",
                                    "flag": "🇨🇬"
                                  },
                                  {
                                    "iso": "CH",
                                    "name": "Switzerland",
                                    "unicode": "U+1F1E8 U+1F1ED",
                                    "flag": "🇨🇭"
                                  },
                                  {
                                    "iso": "CI",
                                    "name": "Côte D'Ivoire",
                                    "unicode": "U+1F1E8 U+1F1EE",
                                    "flag": "🇨🇮"
                                  },
                                  {
                                    "iso": "CK",
                                    "name": "Cook Islands",
                                    "unicode": "U+1F1E8 U+1F1F0",
                                    "flag": "🇨🇰"
                                  },
                                  {
                                    "iso": "CL",
                                    "name": "Chile",
                                    "unicode": "U+1F1E8 U+1F1F1",
                                    "flag": "🇨🇱"
                                  },
                                  {
                                    "iso": "CM",
                                    "name": "Cameroon",
                                    "unicode": "U+1F1E8 U+1F1F2",
                                    "flag": "🇨🇲"
                                  },
                                  {
                                    "iso": "CN",
                                    "name": "China",
                                    "unicode": "U+1F1E8 U+1F1F3",
                                    "flag": "🇨🇳"
                                  },
                                  {
                                    "iso": "CO",
                                    "name": "Colombia",
                                    "unicode": "U+1F1E8 U+1F1F4",
                                    "flag": "🇨🇴"
                                  },
                                  {
                                    "iso": "CR",
                                    "name": "Costa Rica",
                                    "unicode": "U+1F1E8 U+1F1F7",
                                    "flag": "🇨🇷"
                                  },
                                  {
                                    "iso": "CU",
                                    "name": "Cuba",
                                    "unicode": "U+1F1E8 U+1F1FA",
                                    "flag": "🇨🇺"
                                  },
                                  {
                                    "iso": "CV",
                                    "name": "Cape Verde",
                                    "unicode": "U+1F1E8 U+1F1FB",
                                    "flag": "🇨🇻"
                                  },
                                  {
                                    "iso": "CW",
                                    "name": "Curaçao",
                                    "unicode": "U+1F1E8 U+1F1FC",
                                    "flag": "🇨🇼"
                                  },
                                  {
                                    "iso": "CX",
                                    "name": "Christmas Island",
                                    "unicode": "U+1F1E8 U+1F1FD",
                                    "flag": "🇨🇽"
                                  },
                                  {
                                    "iso": "CY",
                                    "name": "Cyprus",
                                    "unicode": "U+1F1E8 U+1F1FE",
                                    "flag": "🇨🇾"
                                  },
                                  {
                                    "iso": "CZ",
                                    "name": "Czech Republic",
                                    "unicode": "U+1F1E8 U+1F1FF",
                                    "flag": "🇨🇿"
                                  },
                                  {
                                    "iso": "DE",
                                    "name": "Germany",
                                    "unicode": "U+1F1E9 U+1F1EA",
                                    "flag": "🇩🇪"
                                  },
                                  {
                                    "iso": "DJ",
                                    "name": "Djibouti",
                                    "unicode": "U+1F1E9 U+1F1EF",
                                    "flag": "🇩🇯"
                                  },
                                  {
                                    "iso": "DK",
                                    "name": "Denmark",
                                    "unicode": "U+1F1E9 U+1F1F0",
                                    "flag": "🇩🇰"
                                  },
                                  {
                                    "iso": "DM",
                                    "name": "Dominica",
                                    "unicode": "U+1F1E9 U+1F1F2",
                                    "flag": "🇩🇲"
                                  },
                                  {
                                    "iso": "DO",
                                    "name": "Dominican Republic",
                                    "unicode": "U+1F1E9 U+1F1F4",
                                    "flag": "🇩🇴"
                                  },
                                  {
                                    "iso": "DZ",
                                    "name": "Algeria",
                                    "unicode": "U+1F1E9 U+1F1FF",
                                    "flag": "🇩🇿"
                                  },
                                  {
                                    "iso": "EC",
                                    "name": "Ecuador",
                                    "unicode": "U+1F1EA U+1F1E8",
                                    "flag": "🇪🇨"
                                  },
                                  {
                                    "iso": "EE",
                                    "name": "Estonia",
                                    "unicode": "U+1F1EA U+1F1EA",
                                    "flag": "🇪🇪"
                                  },
                                  {
                                    "iso": "EG",
                                    "name": "Egypt",
                                    "unicode": "U+1F1EA U+1F1EC",
                                    "flag": "🇪🇬"
                                  },
                                  {
                                    "iso": "EH",
                                    "name": "Western Sahara",
                                    "unicode": "U+1F1EA U+1F1ED",
                                    "flag": "🇪🇭"
                                  },
                                  {
                                    "iso": "ER",
                                    "name": "Eritrea",
                                    "unicode": "U+1F1EA U+1F1F7",
                                    "flag": "🇪🇷"
                                  },
                                  {
                                    "iso": "ES",
                                    "name": "Spain",
                                    "unicode": "U+1F1EA U+1F1F8",
                                    "flag": "🇪🇸"
                                  },
                                  {
                                    "iso": "ET",
                                    "name": "Ethiopia",
                                    "unicode": "U+1F1EA U+1F1F9",
                                    "flag": "🇪🇹"
                                  },
                                  {
                                    "iso": "FI",
                                    "name": "Finland",
                                    "unicode": "U+1F1EB U+1F1EE",
                                    "flag": "🇫🇮"
                                  },
                                  {
                                    "iso": "FJ",
                                    "name": "Fiji",
                                    "unicode": "U+1F1EB U+1F1EF",
                                    "flag": "🇫🇯"
                                  },
                                  {
                                    "iso": "FK",
                                    "name": "Falkland Islands (Malvinas)",
                                    "unicode": "U+1F1EB U+1F1F0",
                                    "flag": "🇫🇰"
                                  },
                                  {
                                    "iso": "FM",
                                    "name": "Micronesia",
                                    "unicode": "U+1F1EB U+1F1F2",
                                    "flag": "🇫🇲"
                                  },
                                  {
                                    "iso": "FO",
                                    "name": "Faroe Islands",
                                    "unicode": "U+1F1EB U+1F1F4",
                                    "flag": "🇫🇴"
                                  },
                                  {
                                    "iso": "FR",
                                    "name": "France",
                                    "unicode": "U+1F1EB U+1F1F7",
                                    "flag": "🇫🇷"
                                  },
                                  {
                                    "iso": "GA",
                                    "name": "Gabon",
                                    "unicode": "U+1F1EC U+1F1E6",
                                    "flag": "🇬🇦"
                                  },
                                  {
                                    "iso": "GB",
                                    "name": "United Kingdom",
                                    "unicode": "U+1F1EC U+1F1E7",
                                    "flag": "🇬🇧"
                                  },
                                  {
                                    "iso": "GD",
                                    "name": "Grenada",
                                    "unicode": "U+1F1EC U+1F1E9",
                                    "flag": "🇬🇩"
                                  },
                                  {
                                    "iso": "GE",
                                    "name": "Georgia",
                                    "unicode": "U+1F1EC U+1F1EA",
                                    "flag": "🇬🇪"
                                  },
                                  {
                                    "iso": "GF",
                                    "name": "French Guiana",
                                    "unicode": "U+1F1EC U+1F1EB",
                                    "flag": "🇬🇫"
                                  },
                                  {
                                    "iso": "GG",
                                    "name": "Guernsey",
                                    "unicode": "U+1F1EC U+1F1EC",
                                    "flag": "🇬🇬"
                                  },
                                  {
                                    "iso": "GH",
                                    "name": "Ghana",
                                    "unicode": "U+1F1EC U+1F1ED",
                                    "flag": "🇬🇭"
                                  },
                                  {
                                    "iso": "GI",
                                    "name": "Gibraltar",
                                    "unicode": "U+1F1EC U+1F1EE",
                                    "flag": "🇬🇮"
                                  },
                                  {
                                    "iso": "GL",
                                    "name": "Greenland",
                                    "unicode": "U+1F1EC U+1F1F1",
                                    "flag": "🇬🇱"
                                  },
                                  {
                                    "iso": "GM",
                                    "name": "Gambia",
                                    "unicode": "U+1F1EC U+1F1F2",
                                    "flag": "🇬🇲"
                                  },
                                  {
                                    "iso": "GN",
                                    "name": "Guinea",
                                    "unicode": "U+1F1EC U+1F1F3",
                                    "flag": "🇬🇳"
                                  },
                                  {
                                    "iso": "GP",
                                    "name": "Guadeloupe",
                                    "unicode": "U+1F1EC U+1F1F5",
                                    "flag": "🇬🇵"
                                  },
                                  {
                                    "iso": "GQ",
                                    "name": "Equatorial Guinea",
                                    "unicode": "U+1F1EC U+1F1F6",
                                    "flag": "🇬🇶"
                                  },
                                  {
                                    "iso": "GR",
                                    "name": "Greece",
                                    "unicode": "U+1F1EC U+1F1F7",
                                    "flag": "🇬🇷"
                                  },
                                  {
                                    "iso": "GS",
                                    "name": "South Georgia",
                                    "unicode": "U+1F1EC U+1F1F8",
                                    "flag": "🇬🇸"
                                  },
                                  {
                                    "iso": "GT",
                                    "name": "Guatemala",
                                    "unicode": "U+1F1EC U+1F1F9",
                                    "flag": "🇬🇹"
                                  },
                                  {
                                    "iso": "GU",
                                    "name": "Guam",
                                    "unicode": "U+1F1EC U+1F1FA",
                                    "flag": "🇬🇺"
                                  },
                                  {
                                    "iso": "GW",
                                    "name": "Guinea-Bissau",
                                    "unicode": "U+1F1EC U+1F1FC",
                                    "flag": "🇬🇼"
                                  },
                                  {
                                    "iso": "GY",
                                    "name": "Guyana",
                                    "unicode": "U+1F1EC U+1F1FE",
                                    "flag": "🇬🇾"
                                  },
                                  {
                                    "iso": "HK",
                                    "name": "Hong Kong",
                                    "unicode": "U+1F1ED U+1F1F0",
                                    "flag": "🇭🇰"
                                  },
                                  {
                                    "iso": "HM",
                                    "name": "Heard Island and Mcdonald Islands",
                                    "unicode": "U+1F1ED U+1F1F2",
                                    "flag": "🇭🇲"
                                  },
                                  {
                                    "iso": "HN",
                                    "name": "Honduras",
                                    "unicode": "U+1F1ED U+1F1F3",
                                    "flag": "🇭🇳"
                                  },
                                  {
                                    "iso": "HR",
                                    "name": "Croatia",
                                    "unicode": "U+1F1ED U+1F1F7",
                                    "flag": "🇭🇷"
                                  },
                                  {
                                    "iso": "HT",
                                    "name": "Haiti",
                                    "unicode": "U+1F1ED U+1F1F9",
                                    "flag": "🇭🇹"
                                  },
                                  {
                                    "iso": "HU",
                                    "name": "Hungary",
                                    "unicode": "U+1F1ED U+1F1FA",
                                    "flag": "🇭🇺"
                                  },
                                  {
                                    "iso": "ID",
                                    "name": "Indonesia",
                                    "unicode": "U+1F1EE U+1F1E9",
                                    "flag": "🇮🇩"
                                  },
                                  {
                                    "iso": "IE",
                                    "name": "Ireland",
                                    "unicode": "U+1F1EE U+1F1EA",
                                    "flag": "🇮🇪"
                                  },
                                  {
                                    "iso": "IL",
                                    "name": "Israel",
                                    "unicode": "U+1F1EE U+1F1F1",
                                    "flag": "🇮🇱"
                                  },
                                  {
                                    "iso": "IM",
                                    "name": "Isle of Man",
                                    "unicode": "U+1F1EE U+1F1F2",
                                    "flag": "🇮🇲"
                                  },
                                  {
                                    "iso": "IN",
                                    "name": "India",
                                    "unicode": "U+1F1EE U+1F1F3",
                                    "flag": "🇮🇳"
                                  },
                                  {
                                    "iso": "IO",
                                    "name": "British Indian Ocean Territory",
                                    "unicode": "U+1F1EE U+1F1F4",
                                    "flag": "🇮🇴"
                                  },
                                  {
                                    "iso": "IQ",
                                    "name": "Iraq",
                                    "unicode": "U+1F1EE U+1F1F6",
                                    "flag": "🇮🇶"
                                  },
                                  {
                                    "iso": "IR",
                                    "name": "Iran",
                                    "unicode": "U+1F1EE U+1F1F7",
                                    "flag": "🇮🇷"
                                  },
                                  {
                                    "iso": "IS",
                                    "name": "Iceland",
                                    "unicode": "U+1F1EE U+1F1F8",
                                    "flag": "🇮🇸"
                                  },
                                  {
                                    "iso": "IT",
                                    "name": "Italy",
                                    "unicode": "U+1F1EE U+1F1F9",
                                    "flag": "🇮🇹"
                                  },
                                  {
                                    "iso": "JE",
                                    "name": "Jersey",
                                    "unicode": "U+1F1EF U+1F1EA",
                                    "flag": "🇯🇪"
                                  },
                                  {
                                    "iso": "JM",
                                    "name": "Jamaica",
                                    "unicode": "U+1F1EF U+1F1F2",
                                    "flag": "🇯🇲"
                                  },
                                  {
                                    "iso": "JO",
                                    "name": "Jordan",
                                    "unicode": "U+1F1EF U+1F1F4",
                                    "flag": "🇯🇴"
                                  },
                                  {
                                    "iso": "JP",
                                    "name": "Japan",
                                    "unicode": "U+1F1EF U+1F1F5",
                                    "flag": "🇯🇵"
                                  },
                                  {
                                    "iso": "KE",
                                    "name": "Kenya",
                                    "unicode": "U+1F1F0 U+1F1EA",
                                    "flag": "🇰🇪"
                                  },
                                  {
                                    "iso": "KG",
                                    "name": "Kyrgyzstan",
                                    "unicode": "U+1F1F0 U+1F1EC",
                                    "flag": "🇰🇬"
                                  },
                                  {
                                    "iso": "KH",
                                    "name": "Cambodia",
                                    "unicode": "U+1F1F0 U+1F1ED",
                                    "flag": "🇰🇭"
                                  },
                                  {
                                    "iso": "KI",
                                    "name": "Kiribati",
                                    "unicode": "U+1F1F0 U+1F1EE",
                                    "flag": "🇰🇮"
                                  },
                                  {
                                    "iso": "KM",
                                    "name": "Comoros",
                                    "unicode": "U+1F1F0 U+1F1F2",
                                    "flag": "🇰🇲"
                                  },
                                  {
                                    "iso": "KN",
                                    "name": "Saint Kitts and Nevis",
                                    "unicode": "U+1F1F0 U+1F1F3",
                                    "flag": "🇰🇳"
                                  },
                                  {
                                    "iso": "KP",
                                    "name": "North Korea",
                                    "unicode": "U+1F1F0 U+1F1F5",
                                    "flag": "🇰🇵"
                                  },
                                  {
                                    "iso": "KR",
                                    "name": "South Korea",
                                    "unicode": "U+1F1F0 U+1F1F7",
                                    "flag": "🇰🇷"
                                  },
                                  {
                                    "iso": "KW",
                                    "name": "Kuwait",
                                    "unicode": "U+1F1F0 U+1F1FC",
                                    "flag": "🇰🇼"
                                  },
                                  {
                                    "iso": "KY",
                                    "name": "Cayman Islands",
                                    "unicode": "U+1F1F0 U+1F1FE",
                                    "flag": "🇰🇾"
                                  },
                                  {
                                    "iso": "KZ",
                                    "name": "Kazakhstan",
                                    "unicode": "U+1F1F0 U+1F1FF",
                                    "flag": "🇰🇿"
                                  },
                                  {
                                    "iso": "LA",
                                    "name": "Lao People's Democratic Republic",
                                    "unicode": "U+1F1F1 U+1F1E6",
                                    "flag": "🇱🇦"
                                  },
                                  {
                                    "iso": "LB",
                                    "name": "Lebanon",
                                    "unicode": "U+1F1F1 U+1F1E7",
                                    "flag": "🇱🇧"
                                  },
                                  {
                                    "iso": "LC",
                                    "name": "Saint Lucia",
                                    "unicode": "U+1F1F1 U+1F1E8",
                                    "flag": "🇱🇨"
                                  },
                                  {
                                    "iso": "LI",
                                    "name": "Liechtenstein",
                                    "unicode": "U+1F1F1 U+1F1EE",
                                    "flag": "🇱🇮"
                                  },
                                  {
                                    "iso": "LK",
                                    "name": "Sri Lanka",
                                    "unicode": "U+1F1F1 U+1F1F0",
                                    "flag": "🇱🇰"
                                  },
                                  {
                                    "iso": "LR",
                                    "name": "Liberia",
                                    "unicode": "U+1F1F1 U+1F1F7",
                                    "flag": "🇱🇷"
                                  },
                                  {
                                    "iso": "LS",
                                    "name": "Lesotho",
                                    "unicode": "U+1F1F1 U+1F1F8",
                                    "flag": "🇱🇸"
                                  },
                                  {
                                    "iso": "LT",
                                    "name": "Lithuania",
                                    "unicode": "U+1F1F1 U+1F1F9",
                                    "flag": "🇱🇹"
                                  },
                                  {
                                    "iso": "LU",
                                    "name": "Luxembourg",
                                    "unicode": "U+1F1F1 U+1F1FA",
                                    "flag": "🇱🇺"
                                  },
                                  {
                                    "iso": "LV",
                                    "name": "Latvia",
                                    "unicode": "U+1F1F1 U+1F1FB",
                                    "flag": "🇱🇻"
                                  },
                                  {
                                    "iso": "LY",
                                    "name": "Libya",
                                    "unicode": "U+1F1F1 U+1F1FE",
                                    "flag": "🇱🇾"
                                  },
                                  {
                                    "iso": "MA",
                                    "name": "Morocco",
                                    "unicode": "U+1F1F2 U+1F1E6",
                                    "flag": "🇲🇦"
                                  },
                                  {
                                    "iso": "MC",
                                    "name": "Monaco",
                                    "unicode": "U+1F1F2 U+1F1E8",
                                    "flag": "🇲🇨"
                                  },
                                  {
                                    "iso": "MD",
                                    "name": "Moldova",
                                    "unicode": "U+1F1F2 U+1F1E9",
                                    "flag": "🇲🇩"
                                  },
                                  {
                                    "iso": "ME",
                                    "name": "Montenegro",
                                    "unicode": "U+1F1F2 U+1F1EA",
                                    "flag": "🇲🇪"
                                  },
                                  {
                                    "iso": "MF",
                                    "name": "Saint Martin (French Part)",
                                    "unicode": "U+1F1F2 U+1F1EB",
                                    "flag": "🇲🇫"
                                  },
                                  {
                                    "iso": "MG",
                                    "name": "Madagascar",
                                    "unicode": "U+1F1F2 U+1F1EC",
                                    "flag": "🇲🇬"
                                  },
                                  {
                                    "iso": "MH",
                                    "name": "Marshall Islands",
                                    "unicode": "U+1F1F2 U+1F1ED",
                                    "flag": "🇲🇭"
                                  },
                                  {
                                    "iso": "MK",
                                    "name": "Macedonia",
                                    "unicode": "U+1F1F2 U+1F1F0",
                                    "flag": "🇲🇰"
                                  },
                                  {
                                    "iso": "ML",
                                    "name": "Mali",
                                    "unicode": "U+1F1F2 U+1F1F1",
                                    "flag": "🇲🇱"
                                  },
                                  {
                                    "iso": "MM",
                                    "name": "Myanmar",
                                    "unicode": "U+1F1F2 U+1F1F2",
                                    "flag": "🇲🇲"
                                  },
                                  {
                                    "iso": "MN",
                                    "name": "Mongolia",
                                    "unicode": "U+1F1F2 U+1F1F3",
                                    "flag": "🇲🇳"
                                  },
                                  {
                                    "iso": "MO",
                                    "name": "Macao",
                                    "unicode": "U+1F1F2 U+1F1F4",
                                    "flag": "🇲🇴"
                                  },
                                  {
                                    "iso": "MP",
                                    "name": "Northern Mariana Islands",
                                    "unicode": "U+1F1F2 U+1F1F5",
                                    "flag": "🇲🇵"
                                  },
                                  {
                                    "iso": "MQ",
                                    "name": "Martinique",
                                    "unicode": "U+1F1F2 U+1F1F6",
                                    "flag": "🇲🇶"
                                  },
                                  {
                                    "iso": "MR",
                                    "name": "Mauritania",
                                    "unicode": "U+1F1F2 U+1F1F7",
                                    "flag": "🇲🇷"
                                  },
                                  {
                                    "iso": "MS",
                                    "name": "Montserrat",
                                    "unicode": "U+1F1F2 U+1F1F8",
                                    "flag": "🇲🇸"
                                  },
                                  {
                                    "iso": "MT",
                                    "name": "Malta",
                                    "unicode": "U+1F1F2 U+1F1F9",
                                    "flag": "🇲🇹"
                                  },
                                  {
                                    "iso": "MU",
                                    "name": "Mauritius",
                                    "unicode": "U+1F1F2 U+1F1FA",
                                    "flag": "🇲🇺"
                                  },
                                  {
                                    "iso": "MV",
                                    "name": "Maldives",
                                    "unicode": "U+1F1F2 U+1F1FB",
                                    "flag": "🇲🇻"
                                  },
                                  {
                                    "iso": "MW",
                                    "name": "Malawi",
                                    "unicode": "U+1F1F2 U+1F1FC",
                                    "flag": "🇲🇼"
                                  },
                                  {
                                    "iso": "MX",
                                    "name": "Mexico",
                                    "unicode": "U+1F1F2 U+1F1FD",
                                    "flag": "🇲🇽"
                                  },
                                  {
                                    "iso": "MY",
                                    "name": "Malaysia",
                                    "unicode": "U+1F1F2 U+1F1FE",
                                    "flag": "🇲🇾"
                                  },
                                  {
                                    "iso": "MZ",
                                    "name": "Mozambique",
                                    "unicode": "U+1F1F2 U+1F1FF",
                                    "flag": "🇲🇿"
                                  },
                                  {
                                    "iso": "NA",
                                    "name": "Namibia",
                                    "unicode": "U+1F1F3 U+1F1E6",
                                    "flag": "🇳🇦"
                                  },
                                  {
                                    "iso": "NC",
                                    "name": "New Caledonia",
                                    "unicode": "U+1F1F3 U+1F1E8",
                                    "flag": "🇳🇨"
                                  },
                                  {
                                    "iso": "NE",
                                    "name": "Niger",
                                    "unicode": "U+1F1F3 U+1F1EA",
                                    "flag": "🇳🇪"
                                  },
                                  {
                                    "iso": "NF",
                                    "name": "Norfolk Island",
                                    "unicode": "U+1F1F3 U+1F1EB",
                                    "flag": "🇳🇫"
                                  },
                                  {
                                    "iso": "NG",
                                    "name": "Nigeria",
                                    "unicode": "U+1F1F3 U+1F1EC",
                                    "flag": "🇳🇬"
                                  },
                                  {
                                    "iso": "NI",
                                    "name": "Nicaragua",
                                    "unicode": "U+1F1F3 U+1F1EE",
                                    "flag": "🇳🇮"
                                  },
                                  {
                                    "iso": "NL",
                                    "name": "Netherlands",
                                    "unicode": "U+1F1F3 U+1F1F1",
                                    "flag": "🇳🇱"
                                  },
                                  {
                                    "iso": "NO",
                                    "name": "Norway",
                                    "unicode": "U+1F1F3 U+1F1F4",
                                    "flag": "🇳🇴"
                                  },
                                  {
                                    "iso": "NP",
                                    "name": "Nepal",
                                    "unicode": "U+1F1F3 U+1F1F5",
                                    "flag": "🇳🇵"
                                  },
                                  {
                                    "iso": "NR",
                                    "name": "Nauru",
                                    "unicode": "U+1F1F3 U+1F1F7",
                                    "flag": "🇳🇷"
                                  },
                                  {
                                    "iso": "NU",
                                    "name": "Niue",
                                    "unicode": "U+1F1F3 U+1F1FA",
                                    "flag": "🇳🇺"
                                  },
                                  {
                                    "iso": "NZ",
                                    "name": "New Zealand",
                                    "unicode": "U+1F1F3 U+1F1FF",
                                    "flag": "🇳🇿"
                                  },
                                  {
                                    "iso": "OM",
                                    "name": "Oman",
                                    "unicode": "U+1F1F4 U+1F1F2",
                                    "flag": "🇴🇲"
                                  },
                                  {
                                    "iso": "PA",
                                    "name": "Panama",
                                    "unicode": "U+1F1F5 U+1F1E6",
                                    "flag": "🇵🇦"
                                  },
                                  {
                                    "iso": "PE",
                                    "name": "Peru",
                                    "unicode": "U+1F1F5 U+1F1EA",
                                    "flag": "🇵🇪"
                                  },
                                  {
                                    "iso": "PF",
                                    "name": "French Polynesia",
                                    "unicode": "U+1F1F5 U+1F1EB",
                                    "flag": "🇵🇫"
                                  },
                                  {
                                    "iso": "PG",
                                    "name": "Papua New Guinea",
                                    "unicode": "U+1F1F5 U+1F1EC",
                                    "flag": "🇵🇬"
                                  },
                                  {
                                    "iso": "PH",
                                    "name": "Philippines",
                                    "unicode": "U+1F1F5 U+1F1ED",
                                    "flag": "🇵🇭"
                                  },
                                  {
                                    "iso": "PK",
                                    "name": "Pakistan",
                                    "unicode": "U+1F1F5 U+1F1F0",
                                    "flag": "🇵🇰"
                                  },
                                  {
                                    "iso": "PL",
                                    "name": "Poland",
                                    "unicode": "U+1F1F5 U+1F1F1",
                                    "flag": "🇵🇱"
                                  },
                                  {
                                    "iso": "PM",
                                    "name": "Saint Pierre and Miquelon",
                                    "unicode": "U+1F1F5 U+1F1F2",
                                    "flag": "🇵🇲"
                                  },
                                  {
                                    "iso": "PN",
                                    "name": "Pitcairn",
                                    "unicode": "U+1F1F5 U+1F1F3",
                                    "flag": "🇵🇳"
                                  },
                                  {
                                    "iso": "PR",
                                    "name": "Puerto Rico",
                                    "unicode": "U+1F1F5 U+1F1F7",
                                    "flag": "🇵🇷"
                                  },
                                  {
                                    "iso": "PS",
                                    "name": "Palestinian Territory",
                                    "unicode": "U+1F1F5 U+1F1F8",
                                    "flag": "🇵🇸"
                                  },
                                  {
                                    "iso": "PT",
                                    "name": "Portugal",
                                    "unicode": "U+1F1F5 U+1F1F9",
                                    "flag": "🇵🇹"
                                  },
                                  {
                                    "iso": "PW",
                                    "name": "Palau",
                                    "unicode": "U+1F1F5 U+1F1FC",
                                    "flag": "🇵🇼"
                                  },
                                  {
                                    "iso": "PY",
                                    "name": "Paraguay",
                                    "unicode": "U+1F1F5 U+1F1FE",
                                    "flag": "🇵🇾"
                                  },
                                  {
                                    "iso": "QA",
                                    "name": "Qatar",
                                    "unicode": "U+1F1F6 U+1F1E6",
                                    "flag": "🇶🇦"
                                  },
                                  {
                                    "iso": "RE",
                                    "name": "Réunion",
                                    "unicode": "U+1F1F7 U+1F1EA",
                                    "flag": "🇷🇪"
                                  },
                                  {
                                    "iso": "RO",
                                    "name": "Romania",
                                    "unicode": "U+1F1F7 U+1F1F4",
                                    "flag": "🇷🇴"
                                  },
                                  {
                                    "iso": "RS",
                                    "name": "Serbia",
                                    "unicode": "U+1F1F7 U+1F1F8",
                                    "flag": "🇷🇸"
                                  },
                                  {
                                    "iso": "RU",
                                    "name": "Russia",
                                    "unicode": "U+1F1F7 U+1F1FA",
                                    "flag": "🇷🇺"
                                  },
                                  {
                                    "iso": "RW",
                                    "name": "Rwanda",
                                    "unicode": "U+1F1F7 U+1F1FC",
                                    "flag": "🇷🇼"
                                  },
                                  {
                                    "iso": "SA",
                                    "name": "Saudi Arabia",
                                    "unicode": "U+1F1F8 U+1F1E6",
                                    "flag": "🇸🇦"
                                  },
                                  {
                                    "iso": "SB",
                                    "name": "Solomon Islands",
                                    "unicode": "U+1F1F8 U+1F1E7",
                                    "flag": "🇸🇧"
                                  },
                                  {
                                    "iso": "SC",
                                    "name": "Seychelles",
                                    "unicode": "U+1F1F8 U+1F1E8",
                                    "flag": "🇸🇨"
                                  },
                                  {
                                    "iso": "SD",
                                    "name": "Sudan",
                                    "unicode": "U+1F1F8 U+1F1E9",
                                    "flag": "🇸🇩"
                                  },
                                  {
                                    "iso": "SE",
                                    "name": "Sweden",
                                    "unicode": "U+1F1F8 U+1F1EA",
                                    "flag": "🇸🇪"
                                  },
                                  {
                                    "iso": "SG",
                                    "name": "Singapore",
                                    "unicode": "U+1F1F8 U+1F1EC",
                                    "flag": "🇸🇬"
                                  },
                                  {
                                    "iso": "SH",
                                    "name": "Saint Helena, Ascension and Tristan Da Cunha",
                                    "unicode": "U+1F1F8 U+1F1ED",
                                    "flag": "🇸🇭"
                                  },
                                  {
                                    "iso": "SI",
                                    "name": "Slovenia",
                                    "unicode": "U+1F1F8 U+1F1EE",
                                    "flag": "🇸🇮"
                                  },
                                  {
                                    "iso": "SJ",
                                    "name": "Svalbard and Jan Mayen",
                                    "unicode": "U+1F1F8 U+1F1EF",
                                    "flag": "🇸🇯"
                                  },
                                  {
                                    "iso": "SK",
                                    "name": "Slovakia",
                                    "unicode": "U+1F1F8 U+1F1F0",
                                    "flag": "🇸🇰"
                                  },
                                  {
                                    "iso": "SL",
                                    "name": "Sierra Leone",
                                    "unicode": "U+1F1F8 U+1F1F1",
                                    "flag": "🇸🇱"
                                  },
                                  {
                                    "iso": "SM",
                                    "name": "San Marino",
                                    "unicode": "U+1F1F8 U+1F1F2",
                                    "flag": "🇸🇲"
                                  },
                                  {
                                    "iso": "SN",
                                    "name": "Senegal",
                                    "unicode": "U+1F1F8 U+1F1F3",
                                    "flag": "🇸🇳"
                                  },
                                  {
                                    "iso": "SO",
                                    "name": "Somalia",
                                    "unicode": "U+1F1F8 U+1F1F4",
                                    "flag": "🇸🇴"
                                  },
                                  {
                                    "iso": "SR",
                                    "name": "Suriname",
                                    "unicode": "U+1F1F8 U+1F1F7",
                                    "flag": "🇸🇷"
                                  },
                                  {
                                    "iso": "SS",
                                    "name": "South Sudan",
                                    "unicode": "U+1F1F8 U+1F1F8",
                                    "flag": "🇸🇸"
                                  },
                                  {
                                    "iso": "ST",
                                    "name": "Sao Tome and Principe",
                                    "unicode": "U+1F1F8 U+1F1F9",
                                    "flag": "🇸🇹"
                                  },
                                  {
                                    "iso": "SV",
                                    "name": "El Salvador",
                                    "unicode": "U+1F1F8 U+1F1FB",
                                    "flag": "🇸🇻"
                                  },
                                  {
                                    "iso": "SX",
                                    "name": "Sint Maarten (Dutch Part)",
                                    "unicode": "U+1F1F8 U+1F1FD",
                                    "flag": "🇸🇽"
                                  },
                                  {
                                    "iso": "SY",
                                    "name": "Syrian Arab Republic",
                                    "unicode": "U+1F1F8 U+1F1FE",
                                    "flag": "🇸🇾"
                                  },
                                  {
                                    "iso": "SZ",
                                    "name": "Swaziland",
                                    "unicode": "U+1F1F8 U+1F1FF",
                                    "flag": "🇸🇿"
                                  },
                                  {
                                    "iso": "TC",
                                    "name": "Turks and Caicos Islands",
                                    "unicode": "U+1F1F9 U+1F1E8",
                                    "flag": "🇹🇨"
                                  },
                                  {
                                    "iso": "TD",
                                    "name": "Chad",
                                    "unicode": "U+1F1F9 U+1F1E9",
                                    "flag": "🇹🇩"
                                  },
                                  {
                                    "iso": "TF",
                                    "name": "French Southern Territories",
                                    "unicode": "U+1F1F9 U+1F1EB",
                                    "flag": "🇹🇫"
                                  },
                                  {
                                    "iso": "TG",
                                    "name": "Togo",
                                    "unicode": "U+1F1F9 U+1F1EC",
                                    "flag": "🇹🇬"
                                  },
                                  {
                                    "iso": "TH",
                                    "name": "Thailand",
                                    "unicode": "U+1F1F9 U+1F1ED",
                                    "flag": "🇹🇭"
                                  },
                                  {
                                    "iso": "TJ",
                                    "name": "Tajikistan",
                                    "unicode": "U+1F1F9 U+1F1EF",
                                    "flag": "🇹🇯"
                                  },
                                  {
                                    "iso": "TK",
                                    "name": "Tokelau",
                                    "unicode": "U+1F1F9 U+1F1F0",
                                    "flag": "🇹🇰"
                                  },
                                  {
                                    "iso": "TL",
                                    "name": "Timor-Leste",
                                    "unicode": "U+1F1F9 U+1F1F1",
                                    "flag": "🇹🇱"
                                  },
                                  {
                                    "iso": "TM",
                                    "name": "Turkmenistan",
                                    "unicode": "U+1F1F9 U+1F1F2",
                                    "flag": "🇹🇲"
                                  },
                                  {
                                    "iso": "TN",
                                    "name": "Tunisia",
                                    "unicode": "U+1F1F9 U+1F1F3",
                                    "flag": "🇹🇳"
                                  },
                                  {
                                    "iso": "TO",
                                    "name": "Tonga",
                                    "unicode": "U+1F1F9 U+1F1F4",
                                    "flag": "🇹🇴"
                                  },
                                  {
                                    "iso": "TR",
                                    "name": "Turkey",
                                    "unicode": "U+1F1F9 U+1F1F7",
                                    "flag": "🇹🇷"
                                  },
                                  {
                                    "iso": "TT",
                                    "name": "Trinidad and Tobago",
                                    "unicode": "U+1F1F9 U+1F1F9",
                                    "flag": "🇹🇹"
                                  },
                                  {
                                    "iso": "TV",
                                    "name": "Tuvalu",
                                    "unicode": "U+1F1F9 U+1F1FB",
                                    "flag": "🇹🇻"
                                  },
                                  {
                                    "iso": "TW",
                                    "name": "Taiwan",
                                    "unicode": "U+1F1F9 U+1F1FC",
                                    "flag": "🇹🇼"
                                  },
                                  {
                                    "iso": "TZ",
                                    "name": "Tanzania",
                                    "unicode": "U+1F1F9 U+1F1FF",
                                    "flag": "🇹🇿"
                                  },
                                  {
                                    "iso": "UA",
                                    "name": "Ukraine",
                                    "unicode": "U+1F1FA U+1F1E6",
                                    "flag": "🇺🇦"
                                  },
                                  {
                                    "iso": "UG",
                                    "name": "Uganda",
                                    "unicode": "U+1F1FA U+1F1EC",
                                    "flag": "🇺🇬"
                                  },
                                  {
                                    "iso": "UM",
                                    "name": "United States Minor Outlying Islands",
                                    "unicode": "U+1F1FA U+1F1F2",
                                    "flag": "🇺🇲"
                                  },
                                  {
                                    "iso": "US",
                                    "name": "United States",
                                    "unicode": "U+1F1FA U+1F1F8",
                                    "flag": "🇺🇸"
                                  },
                                  {
                                    "iso": "UY",
                                    "name": "Uruguay",
                                    "unicode": "U+1F1FA U+1F1FE",
                                    "flag": "🇺🇾"
                                  },
                                  {
                                    "iso": "UZ",
                                    "name": "Uzbekistan",
                                    "unicode": "U+1F1FA U+1F1FF",
                                    "flag": "🇺🇿"
                                  },
                                  {
                                    "iso": "VA",
                                    "name": "Vatican City",
                                    "unicode": "U+1F1FB U+1F1E6",
                                    "flag": "🇻🇦"
                                  },
                                  {
                                    "iso": "VC",
                                    "name": "Saint Vincent and The Grenadines",
                                    "unicode": "U+1F1FB U+1F1E8",
                                    "flag": "🇻🇨"
                                  },
                                  {
                                    "iso": "VE",
                                    "name": "Venezuela",
                                    "unicode": "U+1F1FB U+1F1EA",
                                    "flag": "🇻🇪"
                                  },
                                  {
                                    "iso": "VG",
                                    "name": "Virgin Islands, British",
                                    "unicode": "U+1F1FB U+1F1EC",
                                    "flag": "🇻🇬"
                                  },
                                  {
                                    "iso": "VI",
                                    "name": "Virgin Islands, U.S.",
                                    "unicode": "U+1F1FB U+1F1EE",
                                    "flag": "🇻🇮"
                                  },
                                  {
                                    "iso": "VN",
                                    "name": "Viet Nam",
                                    "unicode": "U+1F1FB U+1F1F3",
                                    "flag": "🇻🇳"
                                  },
                                  {
                                    "iso": "VU",
                                    "name": "Vanuatu",
                                    "unicode": "U+1F1FB U+1F1FA",
                                    "flag": "🇻🇺"
                                  },
                                  {
                                    "iso": "WF",
                                    "name": "Wallis and Futuna",
                                    "unicode": "U+1F1FC U+1F1EB",
                                    "flag": "🇼🇫"
                                  },
                                  {
                                    "iso": "WS",
                                    "name": "Samoa",
                                    "unicode": "U+1F1FC U+1F1F8",
                                    "flag": "🇼🇸"
                                  },
                                  {
                                    "iso": "XK",
                                    "name": "Kosovo",
                                    "unicode": "U+1F1FD U+1F1F0",
                                    "flag": "🇽🇰"
                                  },
                                  {
                                    "iso": "YE",
                                    "name": "Yemen",
                                    "unicode": "U+1F1FE U+1F1EA",
                                    "flag": "🇾🇪"
                                  },
                                  {
                                    "iso": "YT",
                                    "name": "Mayotte",
                                    "unicode": "U+1F1FE U+1F1F9",
                                    "flag": "🇾🇹"
                                  },
                                  {
                                    "iso": "ZA",
                                    "name": "South Africa",
                                    "unicode": "U+1F1FF U+1F1E6",
                                    "flag": "🇿🇦"
                                  },
                                  {
                                    "iso": "ZM",
                                    "name": "Zambia",
                                    "unicode": "U+1F1FF U+1F1F2",
                                    "flag": "🇿🇲"
                                  },
                                  {
                                    "iso": "ZW",
                                    "name": "Zimbabwe",
                                    "unicode": "U+1F1FF U+1F1FC",
                                    "flag": "🇿🇼"
                                  },
                                  {
                                    "iso": "GB-ENG",
                                    "name": "England",
                                    "unicode": "U+1F3F4 U+E0067 U+E0062 U+E0065 U+E006E U+E0067 U+E007F",
                                    "flag": "🏴󠁧󠁢󠁥󠁮󠁧󠁿"
                                  },
                                  {
                                    "iso": "GB-SCT",
                                    "name": "Scotland",
                                    "unicode": "U+1F3F4 U+E0067 U+E0062 U+E0073 U+E0063 U+E0074 U+E007F",
                                    "flag": "🏴󠁧󠁢󠁳󠁣󠁴󠁿"
                                  },
                                  {
                                    "iso": "GB-WLS",
                                    "name": "Wales",
                                    "unicode": "U+1F3F4 U+E0067 U+E0062 U+E0077 U+E006C U+E0073 U+E007F",
                                    "flag": "🏴󠁧󠁢󠁷󠁬󠁳󠁿"
                                  }
                                ]
                                """;
}