namespace TableFoodInfo
{
    /// <summary>
    /// Textos. Os rótulos usam as chaves do próprio jogo e por isso seguem qualquer idioma dele.
    /// Só o que o jogo não traduz fica aqui: português ou, para os demais idiomas, inglês.
    /// </summary>
    internal static class Texts
    {
        internal const string Health = "$item_food_health";
        internal const string Stamina = "$item_food_stamina";
        internal const string Eitr = "$item_food_eitr";
        internal const string Healing = "$item_food_regen";
        internal const string Duration = "$item_food_duration";

        internal static string Language => Localization.instance.GetSelectedLanguage();

        internal static string PerTick
        {
            get
            {
                switch (Language)
                {
                    case "Portuguese_Brazilian": return "vida/tick";
                    case "Portuguese_European": return "saúde/tick";
                    default: return "hp/tick";
                }
            }
        }

        internal static string Localize(string text) => Localization.instance.Localize(text);

        /// <summary>4200 -> "70m" ou "1h 10m", conforme a config; 90 -> "1m 30s".</summary>
        internal static string Time(float seconds)
        {
            int total = (int)System.Math.Ceiling(seconds);
            int h = Settings.DurationFormat.Value == TimeFormat.HoursAndMinutes ? total / 3600 : 0;
            int m = (total - h * 3600) / 60, s = total % 60;

            string text = "";
            if (h > 0) text += $"{h}h ";
            if (m > 0) text += $"{m}m ";
            if (s > 0) text += $"{s}s";
            return text.TrimEnd();
        }
    }
}
