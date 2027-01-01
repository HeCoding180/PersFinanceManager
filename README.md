![Personal Finance Manager](docs/images/banner.png)

<h1 align="center">PersFinanceManager</h1>

<p align="center">
  <a href="#dashboard">Dashboard</a> ·
  <a href="#income-streams">Income streams</a> ·
  <a href="#expenses">Expenses</a> ·
  <a href="#savings">Savings</a> ·
  <a href="#where-your-data-is-stored">Data storage</a>
</p>

A personal finance manager that helps getting an overview of expenses, increase savings, sets savings goals and plan on how leftover money is used.

## Dashboard

Shows where your income comes from and what it is used for in an average month. The higher a bar, the larger the amount. Point at a bar to see its yearly amount, its share of the income and everything it is connected to.

Click a bar with an arrow to see what it consists of:

- **Expenses:** Categories, with static and variable expenses combined.
- **Static expenses:** Categories and each expense.
- **Variable expenses:** Beneficiaries.
- **Savings:** Each saving.
- **A category:** All of its static expenses and beneficiaries.

To go back, use the path above the diagram, or click the same bar again. **Other** combines the smallest amounts, click it to see all of them.

Clicking a bar also shows more about it below the diagram, for example how much you spent per month or when an expense is due next. Months that don't count for the average are lighter.

If you use more than you receive, the missing part is shown in red as **Not covered**.

## Income streams

Open **Income Streams** and select **+** to add an income with its time period and deductions. Changes are saved automatically.

![Income Streams with the details of a section of the breakdown bar](docs/images/income-streams.png)

- **Irregular incomes:** Set **Time period** to **Custom**, for example for every 6 weeks.
- **Deductions:** A percentage is taken from the full amount. A fixed amount is deducted every time you receive the income.
- **Totals:** All totals are after deductions and are averages, so a weekly income counts 365 / 7 times per year.
- **Breakdown bar:** Appears with two or more incomes. Point at a section to see its share, or click it to jump to that income.

Use the **...** menus to rename, move or delete entries. For deductions, it appears when you point at them.

## Expenses

### Static

Costs that stay about the same, such as an insurance, a tax or a subscription. Select **+** to add one and enter the amount as a positive number. Totals, breakdown bar and menus work as for income streams, but show negative amounts.

- **Due date:** Pick any date on which the expense is due. The next one is calculated using the time period.
- **Category:** Select an existing category, or **+** next to the list to create one.
- **Monthly and yearly cost:** Shown next to the name for every time period.
- **Order and colors:** The largest expenses come first. Only the 5 largest expenses have their own color, the rest is combined as **Other**. You can change this number in **Settings** > **Expenses**.

### Variable

Everything else, such as groceries. Export a CSV file from your bank, select **Import CSV file** and check the preview before you import it.

- **Time frame:** Import the entire file, a single month or a custom time frame. Expenses that were already imported are skipped.
- **Columns and file format:** Both are detected. If the preview is wrong, select the columns yourself or open **File format**. The settings are used again for files with the same column names.
- **Received money:** Only expenses are imported, so incomes and refunds are ignored.
- **Beneficiary:** Many files only contain a description. Select **...** > **Set beneficiary** to name the beneficiary of all expenses with the same or a similar description, including the ones you import later. If the description says too little, select **Only for this expense** instead.
- **Category:** Click the dot or icon next to an expense. The category can be used for all expenses of the beneficiary or only for this one. Select **No category** to clear it.
- **Payments for static expenses:** Select **...** > **Link to static expense**, so they are hidden and not counted twice. To create the static expense at the same time, select **Create static expense**. Links are listed and removed in the card of the static expense.
- **Transfers to savings:** Select **...** > **Link to saving**. The amount saved already doesn't change.
- **Average:** The current month is only included if there is no other one.

To rename, reorder or delete categories, or to change their color and icon, open **Settings** > **Expenses**. Expand a category to see its beneficiaries, change their rules or remove them from the category.

![A category in the settings with its beneficiaries](docs/images/category-filters.png)

## Savings

Open **Savings** and select **+** to add an amount that you save regularly. Totals, breakdown bar and menus work as for income streams.

![Savings with a target amount and an endless saving](docs/images/savings.png)

- **Left per time period:** What remains of your income after all expenses and the other savings. It is red and negative if you already use more than you receive. Variable expenses count with their monthly average.
- **Target amount:** Shows how long it takes to reach an amount.
- **Endless:** Shows how much you will have saved over the next 5 to 50 years, without interest.
- **Already saved:** The amount you start with. It doesn't increase on its own, so update it from time to time.

## Dark and light mode

The app uses the mode that is set in Windows under **Settings** > **Personalization** > **Colors**.

| Dark | Light |
| --- | --- |
| ![Savings in dark mode](docs/images/savings.png) | ![Savings in light mode](docs/images/savings-light.png) |

## Where your data is stored
By default, your data is stored in a local database on your PC. **Uninstalling the app deletes it.**

To use a PostgreSQL server instead:
1. Create an empty database and a user that is allowed to create tables in it.
2. In the app, open **Settings** > **Storage** and set **Storage location** to **PostgreSQL server**.
3. Enter the connection details and select **Connect and save**.

![Storage settings with the connection details of a PostgreSQL server](docs/images/storage-settings.png)

Existing data is not moved when you switch.

Your password is stored in the Windows Credential Locker, not in the settings file. If you sign in to Windows with a Microsoft account, Windows may sync it to your other devices.

**Encryption:** Keep *Encrypted, verify certificate* if your server has a trusted certificate. Use *Encrypted, accept any certificate* for self-signed certificates, and *Not encrypted* only in a network you trust.
