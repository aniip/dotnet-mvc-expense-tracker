using dotnet_mvc_expense_tracker.Models;

namespace dotnet_mvc_expense_tracker.Data
{
    public class InMemoryData
    {
        public List<Kategori> Kategoris { get; set; }
        public List<Budget> Budgets { get; set; }

        public InMemoryData()
        {
            // Dummy data awal
            Kategoris = new List<Kategori>
            {
                new Kategori { Id = 1, Tipe = "Income", Nama = "Gaji", Deskripsi = "Gaji bulanan", Status = "Active" },
                new Kategori { Id = 2, Tipe = "Expense", Nama = "Makan", Deskripsi = "Biaya makan", Status = "Active" }
            };

            Budgets = new List<Budget>
            {
                new Budget { Id = 1, Kategori = "Makan", Nama = "Budget Makan", Deskripsi = "Untuk makan sebulan", TotalBudget = 2000000, StartDate = DateTime.Now, EndDate = DateTime.Now.AddMonths(1), IsRepeat = true, Status = "Active" }
            };
        }
    }
}
