namespace PersFinanceManager.Models
{
    /// <summary>
    /// Finds out what a variable expense belongs to.
    /// </summary>
    /// <param name="beneficiaries">All beneficiaries.</param>
    /// <param name="rules">The rules that assign beneficiaries to descriptions.</param>
    /// <param name="links">The links to what is planned already.</param>
    public sealed class ExpenseClassifier(
        IEnumerable<Beneficiary> beneficiaries, IEnumerable<BeneficiaryRule> rules, IEnumerable<PaymentLink> links)
    {
        private readonly Dictionary<Guid, Beneficiary> _beneficiaries
            = beneficiaries.ToDictionary(beneficiary => beneficiary.Id);

        private readonly List<BeneficiaryRule> _rules = [.. DescriptionFilter.OrderByPrecedence(rules)];
        private readonly List<PaymentLink> _links = [.. links];

        /// <summary>
        /// Gets the beneficiary of an expense. The one that was set for this expense only takes precedence over the rules,
        /// and these take precedence over the one that was imported.
        /// </summary>
        /// <returns>The beneficiary, or <see langword="null"/> if it is not known.</returns>
        public Beneficiary? GetBeneficiary(VariableExpense expense)
        {
            if (expense.OwnBeneficiaryId is Guid id)
                return _beneficiaries.GetValueOrDefault(id);

            return GetRule(GetText(expense)) is BeneficiaryRule rule
                ? _beneficiaries.GetValueOrDefault(rule.BeneficiaryId)
                : GetImportedBeneficiary(expense);
        }

        /// <summary>
        /// Gets the beneficiary that was contained in the file.
        /// </summary>
        public Beneficiary? GetImportedBeneficiary(VariableExpense expense)
            => expense.BeneficiaryId is Guid id ? _beneficiaries.GetValueOrDefault(id) : null;

        /// <summary>
        /// Gets whether an expense is a payment for something that is planned already, so it must not be counted a second time.
        /// </summary>
        public bool IsLinked(VariableExpense expense)
        {
            if (_links.Count == 0)
                return false;

            string text = GetText(expense);
            Guid? beneficiaryId = GetBeneficiary(expense)?.Id;

            return _links.Exists(link => link.BeneficiaryId is Guid id ? id == beneficiaryId : link.IsMatch(text));
        }

        /// <summary>
        /// Gets the text the rules and links are applied to. This is the imported beneficiary if there is no description.
        /// </summary>
        public string GetText(VariableExpense expense)
            => expense.Description.Length > 0 ? expense.Description : GetImportedBeneficiary(expense)?.Name ?? "";

        /// <summary>
        /// Gets the rule that is used for a text, or <see langword="null"/> if none matches.
        /// </summary>
        public BeneficiaryRule? GetRule(string text) => _rules.Find(rule => rule.IsMatch(text));
    }
}
