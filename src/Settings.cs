using System.Text.RegularExpressions;
using BepInEx.Configuration;

namespace TableFoodInfo
{
    /// <summary>Os nomes aparecem no .cfg e no config manager.</summary>
    internal enum TimeFormat
    {
        Minutes,
        HoursAndMinutes,
    }

    internal static class Settings
    {
        internal static ConfigEntry<bool> Enabled;

        internal static ConfigEntry<bool> Feasts;
        internal static ConfigEntry<bool> SimpleFoods;
        internal static ConfigEntry<bool> DroppedFoods;

        internal static ConfigEntry<bool> ShowHealing;
        internal static ConfigEntry<bool> ShowDuration;
        internal static ConfigEntry<bool> ShowExtras;
        internal static ConfigEntry<TimeFormat> DurationFormat;
        internal static ConfigEntry<int> TextSize;
        internal static ConfigEntry<int> MaxLineLength;

        internal static ConfigEntry<string> HealthColor;
        internal static ConfigEntry<string> StaminaColor;
        internal static ConfigEntry<string> EitrColor;
        internal static ConfigEntry<string> OtherColor;

        private static readonly Regex HexColor = new Regex("^#([0-9A-Fa-f]{6}|[0-9A-Fa-f]{8})$");

        internal static void Bind(ConfigFile config)
        {
            Enabled = config.Bind("0 - General", "Enabled", true,
                "Turns the whole mod on or off. / Ativa ou desativa o mod inteiro.");

            const string where = "1 - Where";
            Feasts = config.Bind(where, "Feasts", true,
                "Show attributes on placed feasts. / Mostra os atributos nos banquetes colocados.");
            SimpleFoods = config.Bind(where, "SimpleFoods", true,
                "Show attributes on foods and drinks placed with the serving tray. / Mostra os atributos em comidas e bebidas colocadas com a bandeja.");
            DroppedFoods = config.Bind(where, "DroppedFoods", false,
                "Show attributes on foods lying on the ground. / Mostra os atributos em comidas soltas no chão.");

            const string display = "2 - Display";
            ShowHealing = config.Bind(display, "ShowHealing", true, "Show healing per tick. / Mostra a cura por tick.");
            ShowDuration = config.Bind(display, "ShowDuration", true, "Show food duration. / Mostra a duração.");
            ShowExtras = config.Bind(display, "ShowExtras", true,
                "Show status effects and attributes added by other mods. / Mostra efeitos e atributos adicionados por outros mods.");
            DurationFormat = config.Bind(display, "DurationFormat", TimeFormat.Minutes,
                "Minutes: 70m, like the game. HoursAndMinutes: 1h 10m. / Minutes: 70m, como no jogo. HoursAndMinutes: 1h 10m.");
            TextSize = config.Bind(display, "TextSize", 100, new ConfigDescription(
                "Text size, in percent. 100 = same as the food name. / Tamanho do texto, em porcentagem. 100 = igual ao nome da comida.",
                new AcceptableValueRange<int>(50, 150)));
            MaxLineLength = config.Bind(display, "MaxLineLength", 60, new ConfigDescription(
                "Longer lines are wrapped. / Linhas maiores que isso são quebradas.",
                new AcceptableValueRange<int>(20, 200)));

            const string colors = "3 - Colors";
            HealthColor = config.Bind(colors, "Health", "#FF8080", "#RRGGBB");
            StaminaColor = config.Bind(colors, "Stamina", "#FFFF80", "#RRGGBB");
            EitrColor = config.Bind(colors, "Eitr", "#9090FF", "#RRGGBB");
            OtherColor = config.Bind(colors, "Other", "#FFA500", "Healing, duration / Cura, duração. #RRGGBB");
        }

        /// <summary>Cor da config, ou o padrão se o valor digitado for inválido.</summary>
        internal static string Color(ConfigEntry<string> entry)
        {
            string value = (entry.Value ?? "").Trim();
            return HexColor.IsMatch(value) ? value : (string)entry.DefaultValue;
        }
    }
}
