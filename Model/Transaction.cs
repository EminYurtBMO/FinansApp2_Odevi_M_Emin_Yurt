namespace FinansApp2.Model
{
    public class Transaction
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string? Description { get; set; } // Harcama açıklaması
        public double Amount { get; set; }      // Tutar
        public DateTime Date { get; set; }      // İşlem tarihi
        public string? Category { get; set; }    // Mutfak, Kira, Maaş vb.
        public bool IsIncome { get; set; }      // True ise Gelir, False ise Gider
    }
}
