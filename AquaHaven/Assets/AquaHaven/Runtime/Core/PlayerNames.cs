using System.Text;

namespace AquaHaven
{
    // Usernames on the leaderboard (#324). They are optional, and other players read them, so an unsuitable one is refused
    // when it is typed and never shown when it arrives from elsewhere. The service allows no spaces and adds "#12345".
    public static class PlayerNames
    {
        public const int Shortest = 3, Longest = 16;
        // Stands for a player without a name.
        public const string Nobody = "Player";

        // Stems in the languages of the game. Whatever slips through can be hidden and reported by the players.
        static readonly string[] Anywhere =
        {
            "fuck", "shit", "bitch", "cunt", "nigger", "nigga", "faggot", "whore", "porn", "hitler", "nazi", "rapist", "penis", "vagina",
            "pedoph", "pedofil", "mierda", "gilipoll", "cabron", "maricon", "pendej", "follar", "cazzo", "stronz", "troia", "puttana",
            "vaffan", "merda", "frocio",
        };
        // Short ones that are also part of innocent words count only by themselves.
        static readonly string[] Alone = { "ass", "sex", "fag", "cum", "dick", "cock", "puta", "puto", "polla", "culo", "tit", "tits", "rape", "slut", "kkk", "anal", "figa" };

        // As typed, without spaces around it and with single spaces inside.
        public static string Tidy(string typed) => string.Join(" ", (typed ?? "").Split(new[] { ' ', '_' }, System.StringSplitOptions.RemoveEmptyEntries));

        public static bool Letter(char c) => char.IsLetterOrDigit(c) || c == ' ' || c == '_' || c == '-';

        // A tidy name that others may see.
        public static bool Suitable(string name)
        {
            if (name == null || name.Length < Shortest || name.Length > Longest) return false;
            foreach (char c in name) if (!Letter(c)) return false;
            string plain = Plain(name, false), joined = Plain(name, true);
            foreach (string stem in Anywhere) if (joined.Contains(stem)) return false;
            foreach (string word in plain.Split(' ')) if (System.Array.IndexOf(Alone, word) >= 0) return false;
            return System.Array.IndexOf(Alone, joined) < 0;
        }

        // Lower case, without accents, with the usual digits read as letters.
        static string Plain(string name, bool joined)
        {
            var plain = new StringBuilder();
            foreach (char c in name.Normalize(NormalizationForm.FormD).ToLowerInvariant())
            {
                if (char.GetUnicodeCategory(c) == System.Globalization.UnicodeCategory.NonSpacingMark) continue;
                char read = c switch { '0' => 'o', '1' => 'i', '3' => 'e', '4' => 'a', '5' => 's', '7' => 't', '-' => ' ', '_' => ' ', _ => c };
                if (read != ' ' || !joined) plain.Append(read);
            }
            return plain.ToString();
        }

        public static string ToService(string name) => name == "" ? Nobody : name.Replace(' ', '_');

        // "Reef_Fan#12345" is "Reef Fan"; empty for nobody and for a name that should not be shown.
        public static string FromService(string name)
        {
            int mark = (name ?? "").LastIndexOf('#');
            string tidy = Tidy(mark < 0 ? name : name.Substring(0, mark));
            return tidy != Nobody && Suitable(tidy) ? tidy : "";
        }

        // The digits the service adds, to tell players without a name apart.
        public static string Digits(string name)
        {
            int mark = (name ?? "").LastIndexOf('#');
            string digits = mark < 0 ? "" : name.Substring(mark + 1);
            foreach (char c in digits) if (c < '0' || c > '9') return "";
            return digits;
        }
    }
}
