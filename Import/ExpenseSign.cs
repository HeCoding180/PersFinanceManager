namespace PersFinanceManager.Import
{
    /// <summary>
    /// Defines which amounts of a file are expenses. All others are money that was received.
    /// </summary>
    public enum ExpenseSign
    {
        /// <summary>Money spent is negative, which is common for bank accounts.</summary>
        Negative,

        /// <summary>Money spent is positive, which is common for credit cards and separate debit columns.</summary>
        Positive
    }
}
