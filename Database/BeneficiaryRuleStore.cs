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
        /// <param name="changedExpense">An expense to update, as it doesn't have its own beneficiary anymore.</param>
        public static Task AddAsync(
            BeneficiaryRule rule, Beneficiary? newBeneficiary, BeneficiaryRule? replacedRule, VariableExpense? changedExpense)
            => DatabaseQueue.RunAsync(context =>
            {
                if (newBeneficiary is not null)
                    context.Add(newBeneficiary);

                if (replacedRule is not null)
                    context.Remove(replacedRule);

                if (changedExpense is not null)
                    context.Update(changedExpense);

                context.Add(rule);
                return context.SaveChangesAsync();
            });

        /// <summary>
        /// Updates a beneficiary and replaces all of its rules.
        /// </summary>
        public static Task UpdateBeneficiaryAsync(Beneficiary beneficiary, IReadOnlyCollection<BeneficiaryRule> rules)
            => DatabaseQueue.RunAsync(async context =>
            {
                List<BeneficiaryRule> existingRules = await context.BeneficiaryRules
                    .Where(rule => rule.BeneficiaryId == beneficiary.Id)
                    .ToListAsync();

                foreach (BeneficiaryRule existing in existingRules)
                {
                    if (rules.FirstOrDefault(rule => rule.Id == existing.Id) is BeneficiaryRule changed)
                        context.Entry(existing).CurrentValues.SetValues(changed);
                    else
                        context.Remove(existing);
                }

                context.AddRange(rules.Where(rule => !existingRules.Exists(existing => existing.Id == rule.Id)));
                context.Update(beneficiary);
                return await context.SaveChangesAsync();
            });
    }
}
