# PersFinanceManager
A personal finance manager that helps getting an overview of expenses, increase savings, sets savings goals and plan on how leftover money is used.

## Where your data is stored
By default, your data is stored in a local database on your PC. **Uninstalling the app deletes it.**

To use a PostgreSQL server instead:
1. Create an empty database and a user that is allowed to create tables in it.
2. In the app, open **Settings** > **Storage** and set **Storage location** to **PostgreSQL server**.
3. Enter the connection details and select **Connect and save**.

Existing data is not moved when you switch.

Your password is stored in the Windows Credential Locker, not in the settings file. If you sign in to Windows with a Microsoft account, Windows may sync it to your other devices.

**Encryption:** Keep *Encrypted, verify certificate* if your server has a trusted certificate. Use *Encrypted, accept any certificate* for self-signed certificates, and *Not encrypted* only in a network you trust.
