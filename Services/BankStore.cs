using Bank_Api.Models;

namespace Bank_Api.Services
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