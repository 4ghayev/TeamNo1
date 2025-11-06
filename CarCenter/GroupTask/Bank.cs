namespace GroupTask
{
    public class Bank
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Balance { get; set; }

        List<Bank> banks = new List<Bank>();


        public void CreateAccount()
        {
            Console.WriteLine("Enter your name: ");
            string name = Console.ReadLine();

            Console.WriteLine("Enter your account's balance;");
            if (double.TryParse(Console.ReadLine(), out double balance))
            {
                int id = banks.Count + 1;
                Bank newAccount = new Bank
                {
                    Id = id,
                    Name = name,
                    Balance = balance
                };

                banks.Add(newAccount);
                Console.WriteLine("Account yarandi");
            }

        }

        public Bank ExistAccount()
        {

            Console.WriteLine("Enter your name: ");
            string name = Console.ReadLine();
            if (string.IsNullOrEmpty(name))
            {
                Console.WriteLine("Bos ola bilmez");
                return null;
            }

            Bank account = banks.Find(x => x.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

            if (account != null)
            {
                //Console.WriteLine( account.Name);
                return account;
            }

            Console.WriteLine("Bele bir account yoxdur.");
            return null;
        }
        public void DisplayAllAccounts()
        {
            if (banks.Count == 0)
            {
                Console.WriteLine("Hec bir account yoxdur.");
                return;
            }

            foreach (var bank in banks)
            {
                Console.WriteLine($"Account sahibinin adi {bank.Name}/ Accountun balanci {bank.Balance} ");
            }
        }

        public void DepositMoney()
        {
            Bank bank = ExistAccount();
            if (bank == null)
            {
                //Console.WriteLine("Bele bir account yoxdur.");
                return;
            }
            Console.WriteLine("Ne qeder pul yatiracaqsinizsa, please daxil edin.");
            if (double.TryParse(Console.ReadLine(), out double amount) && amount > 0)
            {
                bank.Deposit(amount);
                Console.WriteLine($"Siz pulu kocurduz, balansiniz -  {bank.Balance}");

            }
            else
            {
                Console.WriteLine("Meblegi duz tertib etmemisiz.");
            }
        }

        public void WithdrawMoney()
        {
            Console.WriteLine("Pul cixarmaq burdadir.");
            Bank bank = ExistAccount();
            if (bank == null)
            {
                Console.WriteLine("Bele bir account teessuf ki tapilmadi.");
                return;
            }
            Console.WriteLine("Zehmet olmasa cixaracaginiz pulun miqdarini yazin.");
            double some = Convert.ToDouble(Console.ReadLine());

            if (bank.Balance >= some)
            {
                bank.Withdraw(some);
                Console.WriteLine($"Balansinizdan pul cixdi, indi balansiniz -  {bank.Balance}");
            }
            else
            {
                Console.WriteLine("Sizin accountun balansinda bu qeder pul yoxdur.");
            }
        }

        public void Deposit(double amount)
        {
            Balance += amount;
        }

        public bool Withdraw(double amount)
        {
            if (amount > Balance)
            {
                return false;
            }
            else
            {
                Balance -= amount;
                return true;
            }
        }

    }
}

