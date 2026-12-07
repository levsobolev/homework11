using System;
using fortumakov.SystemBankAccount.transactionType;

namespace fortumakov.SystemBankAccount.bankTransaction
{
    public class BankTransaction
    {
        public DateTime DateTransaction {  get; }
        public decimal Amount {  get; }
        public TransactionType TransactionType { get; }

        internal BankTransaction(decimal amount, TransactionType transactionType)
        {
            DateTransaction = DateTime.Now;
            Amount = amount;
            TransactionType = transactionType;
        }
    }
}