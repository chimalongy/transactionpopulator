using System;

internal class Program
{
    static async Task Main(string[] args)
    {
        string connectionString =
            "Host=localhost;Port=5432;Database=transactions_mock;Username=postgres;Password=1";

        const int batchSize = 10000;
        const int minutesInterval = 1;

        Console.WriteLine("=======================================");
        Console.WriteLine(" Transaction Generator Started");
        Console.WriteLine($" Batch Size: {batchSize:N0}");
        Console.WriteLine(" Interval: 1 Minutes");
        Console.WriteLine("=======================================");

        while (true)
        {
            try
            {
                Console.WriteLine(
                    $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Generating transactions...");

                var transactions =
                    TransactionGenerator.GenerateTransactions(batchSize);

                Console.WriteLine(
                    $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Inserting transactions...");

                await TransactionGenerator.InsertTransactionsAsync(
                    connectionString,
                    transactions);

                Console.WriteLine(
                    $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Successfully inserted {batchSize:N0} transactions.");
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] ERROR: {ex.Message}");
            }

            Console.WriteLine(
                $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Waiting {minutesInterval} minutes for next batch...\n");

            await Task.Delay(TimeSpan.FromMinutes(minutesInterval));
        }
    }
}