namespace MyWebAPIApp.Models
{
    public class PersonTransaction
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ActionType { get; set; }
        public string Coin { get; set; }
        public decimal Amount { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
