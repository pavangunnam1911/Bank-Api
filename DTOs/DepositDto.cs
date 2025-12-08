namespace Bank_Api.DTOs
{
    public class DepositDto
    {
        public string Username { get; set; }
        public string Currency { get; set; }
        public decimal Amount { get; set; }
    }
}
