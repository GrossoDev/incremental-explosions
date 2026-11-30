using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Shared.Model
{
    public class GameSerializer
    {
        private static readonly Regex JsonIntFieldRegex = new Regex(
            "\"(?<key>[A-Za-z0-9_]+)\"\\s*:\\s*(?<value>-?\\d+)",
            RegexOptions.Compiled
        );

        public string Serialize(Game game)
        {
            if (game == null)
                throw new ArgumentNullException(nameof(game));

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("{");
            sb.AppendLine($"  \"currentLevel\": {game.GetCurrentLevel()},");
            sb.AppendLine($"  \"totalCoins\": {game.GetTotalCoins()},");
            sb.AppendLine($"  \"nextTax\": {game.GetNextTax()},");

            IReadOnlyList<Stat> stats = game.GetStats();
            for (int i = 0; i < stats.Count; i++)
            {
                Stat stat = stats[i];
                string comma = i < stats.Count - 1 ? "," : string.Empty;
                sb.AppendLine($"  \"{stat.SaveKey}\": {stat.GetLevel()}{comma}");
            }

            sb.Append("}");
            return sb.ToString();
        }

        public void Deserialize(Game game, string serialized)
        {
            if (game == null)
                throw new ArgumentNullException(nameof(game));

            if (string.IsNullOrWhiteSpace(serialized))
                throw new ArgumentException("Saved game data is empty.", nameof(serialized));

            string trimmed = serialized.Trim();
            if (!trimmed.StartsWith("{") || !trimmed.EndsWith("}"))
                throw new FormatException("Saved game data is not a valid JSON object.");

            Dictionary<string, int> fields = ParseJsonIntFields(trimmed);

            game.NewGame();
            game.SetCurrentLevel(Math.Max(1, ReadRequiredInt(fields, "currentLevel")));
            game.SetTotalCoins(Math.Max(0, ReadRequiredInt(fields, "totalCoins")));
            game.SetNextTax(Math.Max(0, ReadOptionalInt(fields, "nextTax", game.GetNextTax())));
            game.SetBattleCoins(0);

            foreach (Stat stat in game.GetStats())
            {
                int savedLevel = stat.IsRequiredInSave
                    ? ReadRequiredInt(fields, stat.SaveKey)
                    : ReadOptionalInt(fields, stat.SaveKey, stat.DefaultSavedLevel);

                stat.SetLevel(savedLevel);
            }
        }

        private static Dictionary<string, int> ParseJsonIntFields(string json)
        {
            var fields = new Dictionary<string, int>();

            foreach (Match match in JsonIntFieldRegex.Matches(json))
            {
                string key = match.Groups["key"].Value;
                if (int.TryParse(match.Groups["value"].Value, out int value))
                    fields[key] = value;
            }

            return fields;
        }

        private static int ReadRequiredInt(Dictionary<string, int> fields, string key)
        {
            if (!fields.TryGetValue(key, out int value))
                throw new FormatException($"Missing required save field '{key}'.");

            return value;
        }

        private static int ReadOptionalInt(Dictionary<string, int> fields, string key, int defaultValue)
        {
            return fields.TryGetValue(key, out int value) ? value : defaultValue;
        }
    }
}
