namespace Bank_Api.DTOs
{
    public class CreateBankDto
    {
        public string BankName { get; set; }
        public string BankCountry { get; set; }
        public string BankAddress { get; set; }
        public string RTGSother { get; set; }
        public string IMPSother { get; set; }
    }
}
