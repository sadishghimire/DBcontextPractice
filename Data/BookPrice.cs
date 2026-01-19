namespace DBcontextpractice.Data
{
    public class BookPrice
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public decimal Amount { get; set; }
        public decimal CurrencyId { get; set; }
    }
}
