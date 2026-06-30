using Npgsql;

public class Transaction
{
    public string SenderName { get; set; } = string.Empty;
    public string BeneficiaryName { get; set; } = string.Empty;
}

public static class TransactionGenerator
{
    public static List<Transaction> GenerateTransactions(int count = 1000)
    {
        var transactions = new List<Transaction>();
        var random = new Random();

        string[] firstNames =
        {
            "Adebayo", "Chinedu", "Ibrahim", "Oluwaseun", "Uche",
            "Emeka", "Abubakar", "Tunde", "Kelechi", "Yakubu",
            "Femi", "Chukwuemeka", "Suleiman", "Bola",
            "Ngozi", "Amina", "Fatima", "Chisom", "Blessing", "Yetunde"
        };

        string[] lastNames =
        {
            "Okafor", "Balogun", "Mohammed", "Eze", "Akinyemi",
            "Ibrahim", "Nwankwo", "Ojo", "Danladi", "Obi",
            "Usman", "Ademola", "Okeke", "Bello",
            "Adesanya", "Chukwu", "Garba", "Lawal", "Musa", "Adeyemi"
        };

        for (int i = 0; i < count; i++)
        {
            string sender =
                $"{firstNames[random.Next(firstNames.Length)]} " +
                $"{lastNames[random.Next(lastNames.Length)]}";

            string beneficiary =
                $"{firstNames[random.Next(firstNames.Length)]} " +
                $"{lastNames[random.Next(lastNames.Length)]}";

            transactions.Add(new Transaction
            {
                SenderName = sender,
                BeneficiaryName = beneficiary
            });
        }

        return transactions;
    }

    public static async Task InsertTransactionsAsync(
        string connectionString,
        List<Transaction> transactions)
    {
        if (transactions == null || transactions.Count == 0)
            return;

        await using var conn = new NpgsqlConnection(connectionString);

        await conn.OpenAsync();

        await using var dbTransaction =
            await conn.BeginTransactionAsync();

        try
        {
            const string sql = @"
                INSERT INTO transactions
                (
                    sender_name,
                    beneficiary_name
                )
                VALUES
                (
                    @senderName,
                    @beneficiaryName
                );";

            foreach (var item in transactions)
            {
                await using var cmd =
                    new NpgsqlCommand(sql, conn, dbTransaction);

                cmd.Parameters.AddWithValue(
                    "senderName",
                    item.SenderName);

                cmd.Parameters.AddWithValue(
                    "beneficiaryName",
                    item.BeneficiaryName);

                await cmd.ExecuteNonQueryAsync();
            }

            await dbTransaction.CommitAsync();
        }
        catch
        {
            await dbTransaction.RollbackAsync();
            throw;
        }
    }
}