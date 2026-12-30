namespace PersFinanceManager.UI.Controls
{
    /// <summary>
    /// Splits a width into whole pixels.
    /// </summary>
    public static class PixelWidths
    {
        /// <summary>
        /// Splits <paramref name="total"/> according to the shares. The widths always add up to the total, unless there
        /// is not enough space for the minimum widths.
        /// </summary>
        /// <param name="shares">Shares of the parts, in relation to each other.</param>
        /// <param name="total">Number of pixels to split.</param>
        /// <param name="minimum">Minimum width of every part in pixels.</param>
        public static int[] Split(IReadOnlyList<double> shares, int total, int minimum)
        {
            bool[] isMinimum = new bool[shares.Count];
            double remainingWidth = total;
            double remainingShare = shares.Sum();
            bool hasChanged;

            // Widening the small parts leaves less space for the others, which can make those too small as well.
            do
            {
                hasChanged = false;

                for (int i = 0; i < shares.Count; i++)
                {
                    if (isMinimum[i] || shares[i] * remainingWidth > minimum * remainingShare)
                        continue;

                    isMinimum[i] = true;
                    remainingWidth -= minimum;
                    remainingShare -= shares[i];
                    hasChanged = true;
                }
            }
            while (hasChanged);

            int[] widths = new int[shares.Count];
            double exactEnd = 0;
            int end = 0;

            // Rounding the ends instead of the widths keeps the rounding errors from adding up.
            for (int i = 0; i < shares.Count; i++)
            {
                exactEnd += isMinimum[i] ? minimum : shares[i] / remainingShare * remainingWidth;

                int roundedEnd = (int)Math.Round(exactEnd, MidpointRounding.AwayFromZero);
                widths[i] = roundedEnd - end;
                end = roundedEnd;
            }

            return widths;
        }
    }
}
