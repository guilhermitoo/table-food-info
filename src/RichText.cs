using System.Text;
using System.Text.RegularExpressions;

namespace TableFoodInfo
{
    internal static class RichText
    {
        private static readonly Regex Tag = new Regex("<[^<>]+>");

        /// <summary>Texto sem as tags de formatação.</summary>
        internal static string Plain(string text) => Tag.Replace(text ?? "", "").Trim();

        /// <summary>Quebra em espaços, contando só os caracteres visíveis e sem cortar tags.</summary>
        internal static string Wrap(string text, int max)
        {
            if (Plain(text).Length <= max)
                return text;

            var result = new StringBuilder(text.Length + 8);
            int visible = 0, lastSpace = -1, visibleAtSpace = 0;
            bool inTag = false;
            foreach (char c in text)
            {
                if (c == '<') inTag = true;
                result.Append(c);
                if (!inTag)
                {
                    visible++;
                    if (c == ' ')
                    {
                        lastSpace = result.Length - 1;
                        visibleAtSpace = visible;
                    }
                    else if (visible > max && lastSpace >= 0)
                    {
                        result[lastSpace] = '\n';
                        visible -= visibleAtSpace;
                        lastSpace = -1;
                    }
                }
                if (c == '>') inTag = false;
            }
            return result.ToString();
        }
    }
}
