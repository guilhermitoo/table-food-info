using System;
using System.Collections.Generic;

namespace TableFoodInfo
{
    /// <summary>
    /// Atributos além dos básicos, de duas fontes: o efeito de status aplicado ao comer e as linhas
    /// que outros mods acrescentam ao tooltip do item.
    /// </summary>
    internal static class Extras
    {
        // Linhas do tooltip do jogo que não são atributo extra (ou que já mostramos).
        private static readonly string[] KnownLabels =
        {
            Texts.Health, Texts.Stamina, Texts.Eitr, Texts.Healing, Texts.Duration,
            "$item_weight", "$item_value", "$item_quality", "$item_crafter", "$item_durability",
            "$item_repairlevel", "$item_dlc", "$item_newgameplusitem", "$item_noteleport",
            "$item_onehanded", "$item_twohanded",
        };

        internal static List<string> Read(ItemDrop food)
        {
            var lines = new List<string>();
            var seen = new HashSet<string>();
            AddStatusEffect(food.m_itemData.m_shared.m_consumeStatusEffect, lines, seen);

            try
            {
                AddTooltipLines(food, lines, seen);
            }
            catch (Exception ex)
            {
                // Um mod pode falhar ao montar o tooltip fora do inventário. O resto continua valendo.
                HoverErrors.Report(ex);
            }
            return lines;
        }

        private static void AddStatusEffect(StatusEffect effect, List<string> lines, HashSet<string> seen)
        {
            if (!effect)
                return;

            string color = Settings.Color(Settings.OtherColor);
            string name = Texts.Localize(effect.m_name ?? "").Trim();
            if (name.Length > 0)
            {
                seen.Add(RichText.Plain(name));
                string time = effect.m_ttl > 0f ? $" ({Texts.Time(effect.m_ttl)})" : "";
                lines.Add($"<color={color}>{name}</color>{time}");
            }
            AddLines(effect.GetTooltipString(), lines, seen, false);
        }

        private static void AddTooltipLines(ItemDrop food, List<string> lines, HashSet<string> seen)
        {
            // Cópia, para não alterar o item original. Alguns mods identificam a comida por m_dropPrefab.
            ItemDrop.ItemData item = food.m_itemData.Clone();
            if (!item.m_dropPrefab)
                item.m_dropPrefab = food.gameObject;

            string tooltip = item.GetTooltip();
            if (string.IsNullOrEmpty(tooltip))
                return;

            ItemDrop.ItemData.SharedData shared = item.m_shared;
            // Descrição e subtítulo podem ter várias linhas e vir traduzidos ou não.
            foreach (string text in new[] { shared.m_description, shared.m_subtitle, shared.m_name })
                foreach (string line in Split(text))
                    seen.Add(RichText.Plain(line));

            AddLines(tooltip, lines, seen, true);
        }

        private static void AddLines(string text, List<string> lines, HashSet<string> seen, bool skipKnown)
        {
            foreach (string raw in (text ?? "").Split('\n'))
            {
                if (skipKnown && Array.Exists(KnownLabels, label => raw.Contains(label)))
                    continue;

                foreach (string line in Split(raw))
                {
                    string plain = RichText.Plain(line);
                    if (plain.Length == 0 || skipKnown && IsTranslatedKnown(plain))
                        continue;
                    if (seen.Add(plain))
                        lines.Add(line.Trim());
                }
            }
        }

        /// <summary>
        /// Linha básica que outro mod já traduziu, como "Vigor: 65". O valor precisa começar com
        /// dígito: um bônus de mod pode ter o mesmo rótulo ("Vigor: +12%") e deve aparecer.
        /// </summary>
        private static bool IsTranslatedKnown(string plain)
        {
            int colon = plain.IndexOf(':');
            if (colon < 0)
                return false;
            string value = plain.Substring(colon + 1).TrimStart();
            if (value.Length == 0 || !char.IsDigit(value[0]))
                return false;
            string name = plain.Substring(0, colon).Trim();
            return Array.Exists(KnownLabels, label => Texts.Localize(label) == name);
        }

        private static string[] Split(string text)
        {
            if (string.IsNullOrEmpty(text))
                return Array.Empty<string>();
            return Texts.Localize(text).Replace("<br/>", "\n").Replace("<br>", "\n").Replace("\r", "").Split('\n');
        }
    }
}
