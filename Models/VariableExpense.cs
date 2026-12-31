namespace PersFinanceManager.Models
{
    /// <summary>
    /// A single expense that is not predictable, for example a purchase in a grocery store.
    /// </summary>
    public sealed class VariableExpense
    {
        public Guid Id { get; init; } = Guid.NewGuid();

        /// <summary>
        /// Gets the id of the <see cref="Beneficiary"/> that was imported, or <see langword="null"/> if it is not known.
        /// </summary>
        /// <remarks>
        /// This must not be changed, as it is needed to recognize the expense when the file is imported again.
        /// </remarks>
        public Guid? BeneficiaryId { get; init; }

        /// <summary>
        /// Gets the id of the <see cref="Beneficiary"/> the user has set for this expense only,
        /// or <see langword="null"/> if there is none.
        /// </summary>
        public Guid? OwnBeneficiaryId { get; init; }

        public string Description { get; init; } = "";

        /// <summary>
        /// Gets the amount spent. This is a positive number.
        /// </summary>
        public decimal Amount { get; init; }

        public DateOnly Date { get; init; }

        /// <summary>
        /// Gets the time, or <see langword="null"/> if it is not known.
        /// </summary>
        public TimeOnly? Time { get; init; }

        /// <summary>
        /// Gets whether <see cref="CategoryId"/> is used instead of the category of the beneficiary.
        /// </summary>
        public bool HasOwnCategory { get; init; }

        /// <summary>
        /// Gets the id of the <see cref="ExpenseCategory"/>, or <see langword="null"/> if there is none.
        /// Only used if <see cref="HasOwnCategory"/> is set.
        /// </summary>
        public Guid? CategoryId { get; init; }

        /// <summary>
        /// Gets the id of the category the expense belongs to, or <see langword="null"/> if there is none.
        /// </summary>
        /// <param name="beneficiary">The beneficiary of this expense.</param>
        public Guid? GetEffectiveCategoryId(Beneficiary? beneficiary)
            => HasOwnCategory ? CategoryId : beneficiary?.CategoryId;
    }
}
