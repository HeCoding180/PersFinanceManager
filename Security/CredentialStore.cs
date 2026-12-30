using System.Runtime.InteropServices;
using Windows.Security.Credentials;

namespace PersFinanceManager.Security
{
    /// <summary>
    /// Stores the database password in the Windows Credential Locker, which encrypts it for the current Windows user.
    /// </summary>
    internal static class CredentialStore
    {
        private const string RESOURCE_NAME = "PersFinanceManager.Database";

        /// <summary>
        /// HRESULT of <c>ERROR_NOT_FOUND</c>, which the Credential Locker returns if there is no matching entry.
        /// </summary>
        private const int ELEMENT_NOT_FOUND = unchecked((int)0x80070490);

        /// <summary>
        /// Gets a saved password.
        /// </summary>
        /// <param name="name">Name the password was saved with.</param>
        /// <returns>The password or <see langword="null"/> if none was saved.</returns>
        public static string? GetPassword(string name)
        {
            try
            {
                return new PasswordVault().Retrieve(RESOURCE_NAME, name).Password;
            }
            catch (COMException ex) when (ex.HResult == ELEMENT_NOT_FOUND)
            {
                return null;
            }
        }

        /// <summary>
        /// Saves a password and removes the previously saved ones.
        /// </summary>
        /// <param name="name">Name used to find the password again.</param>
        /// <param name="password">The password. Must not be empty.</param>
        public static void SavePassword(string name, string password)
        {
            PasswordVault vault = new();
            vault.Add(new PasswordCredential(RESOURCE_NAME, name, password));

            foreach (PasswordCredential credential in vault.FindAllByResource(RESOURCE_NAME))
            {
                if (credential.UserName != name)
                    vault.Remove(credential);
            }
        }
    }
}
