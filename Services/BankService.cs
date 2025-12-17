using Bank_Api.Models;

namespace Bank_Api.Services
{
    public class BankService
    {
        private readonly Bank bank;
        private readonly Dictionary<string, Bank> allBanks;

        decimal SameBankRTGS;
        decimal SameBankIMPS;
        decimal OtherBankRTGS;
        decimal OtherBankIMPS;

        public BankService(Bank bank, Dictionary<string, Bank> allBanks)
        {
            this.bank = bank;
            this.allBanks = allBanks;

            SameBankRTGS = bank.sameBankRTGS;
            SameBankIMPS = bank.sameBankIMPS;
            OtherBankRTGS = bank.otherBankRTGS;
            OtherBankIMPS = bank.otherBankIMPS;
        }

        public (bool, string) CreateStaff(string username, string password)
        {
            if (bank.Staff.ContainsKey(username))
            {
                return (false, "Staff already exists");
            }

            bank.Staff.Add(username, password);
            return (true, "Staff created successfully");
        }

        public bool ValidateStaff(string username, string password)
        {
            return bank.Staff.ContainsKey(username) && bank.Staff[username] == password;
        }

        public (bool, string) CreateAccountHolder(string bankName, string username, string password)
        {
            username = username.ToLower();

            if (bank.AccountHolders.ContainsKey(username))
            {
                return (false, "Account Holder already exists");
            }

            Account acc = new Account(bankName, username, password);
            bank.AccountHolders.Add(username, acc);

            return (true, "Account Holder created");
        }

        public bool ValidateAccountHolder(string username, string password)
        {
            username = username.ToLower();
            return bank.AccountHolders.ContainsKey(username) && bank.AccountHolders[username].Password == password;
        }

        public (bool, string) UpdateAccount(string oldUsername, string newUsername, string newPassword)
        {
            oldUsername = oldUsername.ToLower();
            newUsername = newUsername.ToLower();

            if (!bank.AccountHolders.ContainsKey(oldUsername))
            {
                return (false, "User not found");
            }

            if (bank.AccountHolders.ContainsKey(newUsername))
            {
                return (false, "Username already exists");
            }

            Account acc = bank.AccountHolders[oldUsername];
            bank.AccountHolders.Remove(oldUsername);

            acc.Username = newUsername;
            acc.Password = newPassword;

            bank.AccountHolders.Add(newUsername, acc);

            return (true, "Account updated");
        }

        public (bool, string) DeleteAccount(string username)
        {
            username = username.ToLower();

            if (!bank.AccountHolders.ContainsKey(username))
            {
                return (false, "User not found");
            }

            bank.AccountHolders.Remove(username);
            return (true, "Account deleted");
        }

        public (bool, string) Deposit(string username, string currency, decimal amount)
        {
            currency = currency.ToUpper();

            if (!bank.AccountHolders.TryGetValue(username, out var acc))
            {
                return (false, "User not found");
            }

            if (!bank.CurrencyRates.TryGetValue(currency, out var rate))
            {
                return (false, "Currency not supported");
            }

            decimal inr = amount * rate;
            acc.Balance += inr;

            AddTransaction(username, "Bank", inr, "Deposit");
            return (true, "Amount deposited");
        }

        public (bool, string) Withdraw(string username, decimal amount)
        {
            if (!bank.AccountHolders.TryGetValue(username, out var acc))
                return (false, "User not found");

            if (acc.Balance < amount)
                return (false, "Insufficient funds");

            acc.Balance -= amount;

            AddTransaction(username, "Bank", amount, "Withdraw");
            return (true, "Amount withdrawn");
        }

        public (bool, string) Transfer(string senderUsername, string receiverUsername, decimal amt, string type)
        {
            if (!bank.AccountHolders.TryGetValue(senderUsername, out var sender))
                return (false, "Sender not found");

            Account receiver = null;
            Bank receiverBank = null;

            foreach (var b in allBanks.Values)
            {
                if (b.AccountHolders.ContainsKey(receiverUsername))
                {
                    receiver = b.AccountHolders[receiverUsername];
                    receiverBank = b;
                    break;
                }
            }

            if (receiver == null)
                return (false, "Receiver not found");

            decimal charge = 0;
            bool sameBank = sender.BankName == receiver.BankName;

            if (type == "IMPS")
                charge = sameBank ? SameBankIMPS : OtherBankIMPS;
            else if (type == "RTGS")
                charge = sameBank ? SameBankRTGS : OtherBankRTGS;
            else
                return (false, "Invalid transfer type");

            decimal total = amt + (amt * charge / 100);

            if (sender.Balance < total)
                return (false, "Insufficient funds");

            sender.Balance -= total;
            receiver.Balance += amt;

            AddTransaction(senderUsername, receiverUsername, amt, "Transfer");

            return (true, "Transfer successful");
        }

        public List<Transaction> GetUserTransactions(string username)
        {
            if (!bank.AccountHolders.TryGetValue(username, out var acc))
                return new List<Transaction>();

            return acc.Transactions;
        }

        private void AddTransaction(string sender, string receiver, decimal amount, string type)
        {
            var senderAcc = bank.AccountHolders[sender];

            Transaction txn = new Transaction(senderAcc.BankID, senderAcc.AccountId, sender, receiver, amount, type);

            senderAcc.Transactions.Add(txn);

            foreach (var b in allBanks.Values)
            {
                if (b.AccountHolders.ContainsKey(receiver))
                {
                    var recAcc = b.AccountHolders[receiver];
                    Transaction rtxn = new Transaction(recAcc.BankID, recAcc.AccountId, sender, receiver, amount, type);
                    recAcc.Transactions.Add(rtxn);
                }
            }
        }
    }
}
