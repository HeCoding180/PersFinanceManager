using Microsoft.EntityFrameworkCore;
using PersFinanceManager.Models;

namespace PersFinanceManager.Database
{
    /// <summary>
    /// Loads and saves the rules that assign beneficiaries to descriptions.
    /// </summary>
    internal static class BeneficiaryRuleStore
    {
        /// <summary>
        /// Loads all rules.
        /// </summary>
        public static Task<List<BeneficiaryRule>> LoadAsync()
            => DatabaseQueue.RunAsync(context => context.BeneficiaryRules.AsNoTracking().ToListAsync());

        /// <summary>
        /// Adds a rule.
        /// </summary>
        /// <param name="rule">The rule to add.</param>
        /// <param name="newBeneficiary">The beneficiary of the rule if it doesn't exist yet.</param>
        /// <param name="replacedRule">An existing rule to delete.</param>
        public static Task AddAsync(BeneficiaryRule rule, Beneficiary? newBeneficiary, BeneficiaryRule? replacedRule)
            => DatabaseQueue.RunAsync(context =>
            {
                if (newBeneficiary is not null)
                    context.Add(newBeneficiary);

                if (replacedRule is not null)
                    context.Remove(replacedRule);

                context.Add(rule);
                return context.SaveChangesAsync();
            });
    }
}
