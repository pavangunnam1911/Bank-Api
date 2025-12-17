namespace Bank_Api.Models
{
    public class BankStore
    {
        public Dictionary<string, Bank> AllBanks { get; set; } 

        public BankStore()
        {
            AllBanks = new Dictionary<string, Bank>();
        }
    }
}