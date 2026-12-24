using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace TableFoodInfo
{
    /// <summary>Monta o bloco de atributos que vai abaixo do texto de hover.</summary>
    internal static class FoodInfo
    {
        // Só um item fica sob a mira por vez, então basta lembrar o último.
        private const float CacheSeconds = 1f;
        private static ItemDrop.ItemData.SharedData _cachedFor;
        private static string _cachedLanguage;
        private static float _cachedUntil;
        private static string _cachedText = "";

        /// <summary>Texto já traduzido, começando com quebra de linha, ou vazio se não for comida.</summary>
        internal static string For(ItemDrop drop)
        {
            ItemDrop.ItemData.SharedData key = drop.m_itemData?.m_shared;
            if (key == null)
                return "";

            string language = Texts.Language;
            float now = Time.unscaledTime;
            if (ReferenceEquals(key, _cachedFor) && language == _cachedLanguage && now < _cachedUntil)
                return _cachedText;

            // Guardado antes de montar: se falhar, tenta de novo só daqui a um segundo.
            _cachedFor = key;
            _cachedLanguage = language;
            _cachedUntil = now + CacheSeconds;
            _cachedText = "";
            _cachedText = Build(drop);
            return _cachedText;
        }

        private static string Build(ItemDrop drop)
        {
            ItemDrop food = Resolve(drop);
            if (food == null)
                return "";

            ItemDrop.ItemData.SharedData shared = food.m_itemData.m_shared;
            var lines = new List<string>();

            var main = new List<string>();
            Add(main, Texts.Health, shared.m_food, Settings.HealthColor);
            Add(main, Texts.Stamina, shared.m_foodStamina, Settings.StaminaColor);
            Add(main, Texts.Eitr, shared.m_foodEitr, Settings.EitrColor);
            if (main.Count > 0)
                lines.Add(string.Join("   ", main));

            if (HasStats(shared))
            {
                var second = new List<string>();
                if (Settings.ShowHealing.Value)
                    Add(second, Texts.Healing, shared.m_foodRegen, Settings.OtherColor, " " + Texts.PerTick);
                if (Settings.ShowDuration.Value && shared.m_foodBurnTime > 0f)
                    second.Add(Pair(Texts.Duration, Texts.Time(shared.m_foodBurnTime), Settings.Color(Settings.OtherColor)));
                if (second.Count > 0)
                    lines.Add(string.Join("   ", second));
            }

            if (Settings.ShowExtras.Value)
                lines.AddRange(Extras.Read(food));

            if (lines.Count == 0)
                return "";

            var text = new StringBuilder();
            foreach (string line in lines)
                text.Append('\n').Append(RichText.Wrap(line, Settings.MaxLineLength.Value));

            int size = Settings.TextSize.Value;
            return size == 100 ? text.ToString() : $"<size={size}%>{text}</size>";
        }

        /// <summary>
        /// O item que tem os valores. O banquete ainda não colocado (Feast..._Material) vem zerado
        /// e aponta para a comida de verdade em m_appendToolTip.
        /// </summary>
        private static ItemDrop Resolve(ItemDrop drop)
        {
            ItemDrop.ItemData.SharedData shared = drop.m_itemData.m_shared;
            if (HasStats(shared))
                return drop;

            ItemDrop linked = shared.m_appendToolTip;
            if (linked && linked.m_itemData?.m_shared != null && HasStats(linked.m_itemData.m_shared))
                return linked;

            bool drinkable = shared.m_itemType == ItemDrop.ItemData.ItemType.Consumable && shared.m_consumeStatusEffect;
            return drinkable ? drop : null;
        }

        private static bool HasStats(ItemDrop.ItemData.SharedData shared) =>
            shared.m_food > 0f || shared.m_foodStamina > 0f || shared.m_foodEitr > 0f;

        private static void Add(List<string> target, string label, float value,
            BepInEx.Configuration.ConfigEntry<string> color, string unit = "")
        {
            if (value > 0f)
                target.Add(Pair(label, value.ToString("0.#") + unit, Settings.Color(color)));
        }

        private static string Pair(string label, string value, string color) =>
            $"{Texts.Localize(label)}: <color={color}>{value}</color>";
    }
}
