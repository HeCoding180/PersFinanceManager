# PersFinanceManager
A personal finance manager that helps getting an overview of expenses, increase savings, sets savings goals and plan on how leftover money is used.

## Income streams

Open **Income Streams** and select **+** to add an income with its time period and deductions. Changes are saved automatically.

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

### Variable

Everything else, such as groceries. Export a CSV file from your bank, select **Import CSV file** and check the preview before you import it.

- **Time frame:** Import the entire file, a single month or a custom time frame. Expenses that were already imported are skipped.
- **Columns and file format:** Both are detected. If the preview is wrong, select the columns yourself or open **File format**. The settings are used again for files with the same column names.
- **Received money:** Only expenses are imported, so incomes and refunds are ignored.
- **Category:** Click the dot next to an expense. The category can be used for all expenses of the beneficiary or only for this one. Select **No category** to clear it.
- **Average:** The current month is only included if there is no other one.

To rename, recolor, reorder or delete categories, open **Settings** > **Expenses**.

## Where your data is stored
By default, your data is stored in a local database on your PC. **Uninstalling the app deletes it.**

To use a PostgreSQL server instead:
1. Create an empty database and a user that is allowed to create tables in it.
2. In the app, open **Settings** > **Storage** and set **Storage location** to **PostgreSQL server**.
3. Enter the connection details and select **Connect and save**.

Existing data is not moved when you switch.

Your password is stored in the Windows Credential Locker, not in the settings file. If you sign in to Windows with a Microsoft account, Windows may sync it to your other devices.

**Encryption:** Keep *Encrypted, verify certificate* if your server has a trusted certificate. Use *Encrypted, accept any certificate* for self-signed certificates, and *Not encrypted* only in a network you trust.
