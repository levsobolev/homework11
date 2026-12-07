using System.Collections;
using fortumakov.SystemBankAccount.transactionType;
using fortumakov.SystemBankAccount.bankTransaction;
using fortumakov.SystemBankAccount.bankAccountType;
using System.Diagnostics;

namespace fortumakov.SystemBankAccount.bankAccount
{
    public class BankAccount
    {
        private Queue _transaction = new Queue();

        public int NumberBankAccount { get; }
        public decimal Balance { get; private set; }
        public BankAccountType BankAccountType { get; }
        public string? AccountHolder { get; set; }
        public BankTransaction this[int index]
        {
            get
            {
                return (BankTransaction)_transaction.ToArray()[index];
            }
        }

        //Статические поле и метод для генерации номера банковского счета в порядке очереди
        private static int _nextNumberBankAccount = 0;
        private static int GeneratedNumberBankAccount()
        {
            return ++_nextNumberBankAccount;
        }

        //Пустой конструктор
        public BankAccount()
        {
            NumberBankAccount = GeneratedNumberBankAccount();
        }

        public BankAccount(BankAccountType bankAccountType)
        {
            NumberBankAccount = GeneratedNumberBankAccount();
            BankAccountType = bankAccountType;
        }

        public BankAccount(decimal balance)
        {
            NumberBankAccount = GeneratedNumberBankAccount();
            Balance = balance;
        }
        //Конструктор со всеми полями
        public BankAccount(decimal balance, BankAccountType typeforBankAccount, string accountHolder)
        {
            NumberBankAccount = GeneratedNumberBankAccount();
            Balance = balance;
            BankAccountType = typeforBankAccount;
            AccountHolder = accountHolder;
        }

        //Печать информации об аккаунте
        public void PrintInfo()
        {
            Console.WriteLine($"Номер счета - {NumberBankAccount}\nТип счета - {BankAccountType}\nБаланс - {Balance}");
        }

        //Операция внесения депозита
        public bool BankAccountTopUp(decimal amount)
        {
            if (amount > 0)
            {
                Balance += amount;
                Console.WriteLine($"Сумма успешно внесена! Новый баланс : {Balance}");
                return true;
            }
            else
            {
                Console.WriteLine("Операция не прошла: сумма должна быть положительнойю");
                return false;
            }
        }

        //Операция снятия со счета
        public bool Withdrawal(decimal amount)
        {
            if (amount < 0)
            {
                Console.WriteLine("Сумма снятия должна быть положительной.");
                return false;
            }

            if (Balance >= amount)
            {
                Balance -= amount;
                Console.WriteLine($"Снятие прошло успешно. Текущий баланс: {Balance}");
                return true;
            }
            else
            {
                Console.WriteLine("Операция не выполнена, недостаточно средств.");
                return false;
            }

        }

        /// <summary>
        /// Производит операцию перевода на текущий счет с указанного в методе
        /// </summary>
        /// <param name="bankaccount">Счет, с которого переводят</param>
        /// <param name="amount">Сумма, которую пытаются перевести</param>
        /// <returns>успешная операция или нет</returns>
        public bool TranslationForOneSelf(BankAccount bankaccount, decimal amount)
        {
            if (amount <= 0) return false;
            if (bankaccount.Balance >= amount)
            {
                bankaccount.Balance -= amount;
                Balance += amount;
                Console.WriteLine("Операция прошла успешно");
                BankTransaction bankTransaction1 = new BankTransaction(amount, TransactionType.Входящий);
                BankTransaction bankTransaction2 = new BankTransaction(amount, TransactionType.Исходящий);
                _transaction.Enqueue(bankTransaction1);
                bankaccount._transaction.Enqueue(bankTransaction2);
                return true;
            }
            else
            {
                Console.WriteLine("На счете недостаточно средств");
                return false;
            }
        }

        public bool TranslationForSomeOne(BankAccount bankaccount, decimal amount)
        {
            if (amount <= 0) return false;
            if (Balance >= amount)
            {
                Balance -= amount;
                bankaccount.Balance += amount;
                Console.WriteLine("Операция прошла успешно");
                BankTransaction bankTransaction1 = new BankTransaction(amount, TransactionType.Входящий);
                BankTransaction bankTransaction2 = new BankTransaction(amount, TransactionType.Исходящий);
                _transaction.Enqueue(bankTransaction2);
                bankaccount._transaction.Enqueue(bankTransaction1);
                return true;
            }
            else
            {
                Console.WriteLine("На счете недостаточно средств");
                return false;
            }
        }

        public void Dispose()
        {
            string filepath = "transactions.txt";

            using (StreamWriter sw = new StreamWriter(filepath, append: true))
            {
                sw.WriteLine($"Выписка из банка на {DateTime.Now}:");

                while (_transaction.Count > 0)
                {
                    BankTransaction bankTransaction = (BankTransaction)_transaction.Dequeue();
                    sw.WriteLine($"Тип операции: {bankTransaction.TransactionType}, Сумма перевода: {bankTransaction.Amount}");
                }
                sw.WriteLine($"Баланс на текущий момент: {Balance}\n");
            }
            GC.SuppressFinalize(this);
        }
        [Conditional("DEBUG_ACCOUNT")]
        public void DumpToScreen()
        {
            Console.WriteLine($"[DEBUG] Детали счета: Номер = { NumberBankAccount}, Баланс = {Balance}, Тип = {BankAccountType}, Держатель счета = {AccountHolder}");
        }
    }
}