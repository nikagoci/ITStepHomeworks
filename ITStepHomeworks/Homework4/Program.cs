namespace Homework4 {

    class Account {
        public string AccountNumber;
        public string Currency;
        public decimal Balance { get; private set; }

        public Account(string accountNumber, string currency, decimal balance) {
            if (accountNumber.Length != 22) {
                throw new Exception("Wrong Account Number");
            }
            if (currency.Length != 3) {
                throw new Exception("Wrong Currency");
            }
            if (balance < 0) {
                throw new Exception("Wrong Balance");
            }

            AccountNumber = accountNumber;
            Currency = currency;
            Balance = balance;
        }

        public bool Deposit(decimal amount) {
            if (amount <= 0) return false;
            Balance += amount;
            return true;
        }

        public bool Withdraw(decimal amount) {
            if (amount <= 0 || amount > Balance) return false;
            Balance -= amount;
            return true;
        }

        public bool Transfer(Account target, decimal amount) {
            if (target == this || target.Currency != Currency) return false;
            if (!Withdraw(amount)) return false;
            target.Deposit(amount);
            return true;
        }


    }

    class Client {
        public string FirstName;
        public string LastName;
        public string PersonalId;
        public Account Account;

        public Client(string firstName, string lastName, string personalId, Account account) {
            if(personalId.Length != 11) {
                throw new Exception("Wrong personal Id");
            }

            FirstName = firstName;
            LastName = lastName;
            PersonalId = personalId;
            Account = account;
        }

        public void Print() {
            Console.WriteLine($"{FirstName} {LastName} ({PersonalId}) | " +
                          $"{Account.AccountNumber} | {Account.Balance} {Account.Currency}");
        }
    }


    internal class Program {
        static void Main(string[] args) {
            Client nika = new Client("Nika", "Gotsiridze", "01001012345",
                new Account("GE29NB0000000101904917", "GEL", 500));
            Client ana = new Client("Ana", "Meurmishvili", "60001098765",
                new Account("GE64TB0000000123456789", "GEL", 200));

            nika.Print();
            ana.Print();

            
            nika.Account.Withdraw(100);
            nika.Print();

            ana.Account.Deposit(500);
            ana.Print();

            nika.Account.Transfer(ana.Account, 100);
            nika.Print();
            ana.Print();
            
        }

    }
}
