namespace PersFinanceManager.Database
{
    /// <summary>
    /// Defines how the connection to an external database is encrypted.
    /// </summary>
    public enum ConnectionEncryption
    {
        /// <summary>Encrypted, and the server has to prove its identity with a trusted certificate.</summary>
        Verified,

        /// <summary>Encrypted, but any certificate is accepted (for example a self-signed one).</summary>
        Unverified,

        /// <summary>Not encrypted.</summary>
        None
    }
}
