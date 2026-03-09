using System.Text;

namespace PointsBet_Backend_Online_Code_Test
{
    public class StringFormatter
    {
        public static string ToCommaSeparatedList(string[] items, string quote)
        {
            if (items == null || items.Length == 0)
                return string.Empty;

            quote = quote ?? string.Empty;

            StringBuilder builder = new StringBuilder();
            builder.Append(quote).Append(items[0]).Append(quote);

            for (int i = 1; i < items.Length; i++)
            {
                builder.Append(", ")
                       .Append(quote)
                       .Append(items[i])
                       .Append(quote);
            }

            return builder.ToString();
        }

        // Preserve original method name for compatibility
        public static string ToCommaSepatatedList(string[] items, string quote)
        {
            return ToCommaSeparatedList(items, quote);
        }
    }
}
