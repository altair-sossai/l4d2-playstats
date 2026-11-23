using System.Globalization;

namespace L4D2PlayStats.Extensions;

public static class QueueExtensions
{
    // The plugin always writes "-1443" and "11629.93", whatever the server's language, so the values are read with the
    // invariant culture and no thousands separator: "11629,93" fails instead of quietly becoming 1162993.
    private const NumberStyles IntegerStyle = NumberStyles.AllowLeadingSign;
    private const NumberStyles DecimalStyle = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;

    extension(Queue<string> queue)
    {
        public char DequeueAsChar()
        {
            return queue.Dequeue().First();
        }

        public int DequeueAsInt()
        {
            return int.Parse(queue.Dequeue(), IntegerStyle, CultureInfo.InvariantCulture);
        }

        public decimal DequeueAsDecimal()
        {
            return decimal.Parse(queue.Dequeue(), DecimalStyle, CultureInfo.InvariantCulture);
        }

        public DateTime? DequeueAsDateTime()
        {
            return queue.DequeueAsLong().ToDateTime();
        }

        private long DequeueAsLong()
        {
            return long.Parse(queue.Dequeue(), IntegerStyle, CultureInfo.InvariantCulture);
        }
    }
}