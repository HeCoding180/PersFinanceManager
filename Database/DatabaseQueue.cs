namespace PersFinanceManager.Database
{
    /// <summary>
    /// Runs database operations in the background, one after the other in the order they were started.
    /// This way, a change can't be overwritten by an older one that took longer to save.
    /// </summary>
    /// <remarks>
    /// Must only be used from the UI thread.
    /// </remarks>
    internal static class DatabaseQueue
    {
        private static Task _last = Task.CompletedTask;

        /// <summary>
        /// Runs an operation after all previously started ones. It uses the database that is selected at the time of the call.
        /// </summary>
        /// <param name="operation">The operation. It runs on a background thread, so it must not access the UI.</param>
        public static async Task<T> RunAsync<T>(Func<AppDbContext, Task<T>> operation)
        {
            AppDbContext context = DatabaseManager.CreateContext();
            Task previous = _last;

            Task<T> current = Task.Run(async () =>
            {
                await using (context)
                {
                    // The caller of the previous operation handles its errors.
                    await previous.ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
                    return await operation(context);
                }
            });

            _last = current;
            return await current;
        }

        /// <summary>
        /// Blocks until all operations are completed, so no changes are lost when the app is closed.
        /// </summary>
        /// <param name="timeout">Maximum time to wait.</param>
        public static void WaitForCompletion(TimeSpan timeout)
            => Task.WhenAny(_last).Wait(timeout);
    }
}
