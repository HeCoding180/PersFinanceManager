namespace PersFinanceManager.Models
{
    /// <summary>
    /// Finds out what a variable expense belongs to.
    /// </summary>
    /// <param name="beneficiaries">All beneficiaries.</param>
    /// <param name="rules">The rules that assign beneficiaries to descriptions.</param>
    public sealed class ExpenseClassifier(IEnumerable<Beneficiary> beneficiaries, IEnumerable<BeneficiaryRule> rules)
    {
        private readonly Dictionary<Guid, Beneficiary> _beneficiaries
            = beneficiaries.ToDictionary(beneficiary => beneficiary.Id);

        private readonly List<BeneficiaryRule> _rules = [.. DescriptionFilter.OrderByPrecedence(rules)];

        /// <summary>
        /// Gets the beneficiary of an expense. The rules take precedence over the beneficiary that was imported.
        /// </summary>
        /// <returns>The beneficiary, or <see langword="null"/> if it is not known.</returns>
        public Beneficiary? GetBeneficiary(VariableExpense expense)
            => GetRule(GetText(expense)) is BeneficiaryRule rule
                ? _beneficiaries.GetValueOrDefault(rule.BeneficiaryId)
                : GetImportedBeneficiary(expense);

        /// <summary>
        /// Gets the beneficiary that was contained in the file.
        /// </summary>
        public Beneficiary? GetImportedBeneficiary(VariableExpense expense)
            => expense.BeneficiaryId is Guid id ? _beneficiaries.GetValueOrDefault(id) : null;

        /// <summary>
        /// Gets the text the rules are applied to. This is the imported beneficiary if there is no description.
        /// </summary>
        public string GetText(VariableExpense expense)
            => expense.Description.Length > 0 ? expense.Description : GetImportedBeneficiary(expense)?.Name ?? "";

        /// <summary>
        /// Gets the rule that is used for a text, or <see langword="null"/> if none matches.
        /// </summary>
        public BeneficiaryRule? GetRule(string text) => _rules.Find(rule => rule.IsMatch(text));
    }
}
