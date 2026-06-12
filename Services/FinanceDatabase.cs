using FinansApp2.Model;

namespace FinansApp2.Services
{
    public class FinanceDatabase
    {
        SQLiteAsyncConnection Database;

        async Task Init()
        {
            if (Database is not null) return;
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "Finance.db3");
            Database = new SQLiteAsyncConnection(dbPath);
            await Database.CreateTableAsync<Transaction>();
        }

        public async Task<List<Transaction>> GetTransactionsAsync()
        {
            await Init();
            return await Database.Table<Transaction>().OrderByDescending(x => x.Date).ToListAsync();
        }
        public async Task<int> SaveAsync(Transaction item)
        {
            await Init();
            return item.Id != 0 ? await Database.UpdateAsync(item) :
                await Database.InsertAsync(item);
        }
        public async Task<int> DeleteAsync(Transaction item)
        {
            await Init();
            return await Database.DeleteAsync(item);
        }

        // Toplam bakiyeyi hesaplayan fonksiyon
        public async Task<double> GetTotalBalanceAsync()
        {
            await Init();
            var all = await Database.Table<Transaction>().ToListAsync();
            var income = all.Where(x => x.IsIncome).Sum(x => x.Amount);
            var expense = all.Where(x => !x.IsIncome).Sum(x => x.Amount);
            return income - expense;
        }
    }
}
