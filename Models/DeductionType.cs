namespace PersFinanceManager.Models
{
    /// <summary>
    /// Defines how the value of a deduction is interpreted.
    /// </summary>
    public enum DeductionType
    {
        /// <summary>Percentage of the income before any deductions.</summary>
        Percentage,

        /// <summary>Amount that is deducted every time the income is received.</summary>
        Absolute
    }
}
