using CommunityToolkit.Mvvm.ComponentModel;
using PersFinanceManager.UI.Dialogs;

namespace PersFinanceManager.UI.ViewModels
{
    /// <summary>
    /// View model of the expenses page. Only the data of the selected section is kept up to date.
    /// </summary>
    public sealed partial class ExpensesViewModel : ObservableObject
    {
        private bool _isActive;

        public ExpensesViewModel(IDialogService dialogs)
        {
            StaticExpenses = new StaticExpensesViewModel(dialogs);
            VariableExpenses = new VariableExpensesViewModel(StaticExpenses, dialogs);
        }

        //   ---   Properties   ---

        public StaticExpensesViewModel StaticExpenses { get; }

        public VariableExpensesViewModel VariableExpenses { get; }

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsStaticSelected))]
        [NotifyPropertyChangedFor(nameof(IsVariableSelected))]
        public partial ExpenseSection SelectedSection { get; private set; }

        public bool IsStaticSelected => SelectedSection == ExpenseSection.Static;

        public bool IsVariableSelected => SelectedSection == ExpenseSection.Variable;

        private DatabaseViewModel SelectedViewModel => IsStaticSelected ? StaticExpenses : VariableExpenses;

        //   ---   Public Methods   ---

        /// <summary>
        /// Loads the selected section. Has to be called when the page is opened.
        /// </summary>
        public Task ActivateAsync()
        {
            _isActive = true;
            return SelectedViewModel.ActivateAsync();
        }

        /// <summary>
        /// Has to be called when the page is closed.
        /// </summary>
        public void Deactivate()
        {
            _isActive = false;
            SelectedViewModel.Deactivate();
        }

        /// <summary>
        /// Displays another section. It is loaded again, as the categories could have been changed in the other one.
        /// </summary>
        public async Task SelectAsync(ExpenseSection section)
        {
            if (section == SelectedSection)
                return;

            if (_isActive)
                SelectedViewModel.Deactivate();

            SelectedSection = section;

            if (_isActive)
                await SelectedViewModel.ActivateAsync();
        }
    }
}
