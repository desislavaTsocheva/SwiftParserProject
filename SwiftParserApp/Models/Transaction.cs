namespace SwiftParserApp.Models
{
    public class Transaction
    {
        public int Id { get; set; }
        public string? Reference { get; set; }
        public decimal Amount { get; set; }
        public string? Currency { get; set; }
        public string? SenderAccount { get; set; }
        public string? SenderNameAndAddress { get; set; }
        public string? ReceiverAccount { get; set; }
        public string? ReceiverNameAndAddress { get; set; } 
        public string? PaymentDetails { get; set; } 
        public string? ChargeDetails { get; set; } 
    }
}
