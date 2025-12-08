namespace Bank_Api.DTOs
{
    public class TransferDto
    {
        public string Sender { get; set; }
        public string Receiver { get; set; }
        public decimal Amount { get; set; }
        public string TransferType { get; set; } 
    }
}
