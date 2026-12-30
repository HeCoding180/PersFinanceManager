namespace PersFinanceManager.Models
{
    /// <summary>
    /// Defines how a <see cref="Saving"/> works.
    /// </summary>
    public enum SavingType
    {
        /// <summary>
        /// Money is saved until a target amount is reached.
        /// </summary>
        Target,

        /// <summary>
        /// Money is saved without a target.
        /// </summary>
        Endless
    }
}
