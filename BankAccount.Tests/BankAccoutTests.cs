using fortumakov.SystemBankAccount.bankAccount;

namespace BankAccountTests
{
    [TestClass]
    public sealed class BankAccoutTests
    {
        [TestMethod]
        public void Withdrawal_ValidAmount_DecreasesBalance()
        {
            // Arrange (Подготовка)
            BankAccount account = new BankAccount(100m);

            // Act (Действие)
            var result = account.Withdrawal(40m);

            // Assert (Проверка)
            Assert.IsTrue(result);
            Assert.AreEqual(60m, account.Balance); 
        }

        [TestMethod]
        public void Withdrawal_NegativeAmount_Unchanged()
        {
            // Arrange 
            BankAccount account = new BankAccount(100m);

            // Act
            var result = account.Withdrawal(-10m);

            // Assert
            Assert.IsFalse(result);
            Assert.AreEqual(100m, account.Balance);
        }

        [TestMethod]
        public void Withdrawal_MoreThanBalance_Unchanged()
        {
            // Arrange
            var account = new BankAccount(50m);

            // Act 
            var result = account.Withdrawal(100m);

            // Assert
            Assert.IsFalse(result);
            Assert.AreEqual(50m, account.Balance);
        }

        [TestMethod]
        public void TranslationForOneSelf_ValidAmount_IncreasesBalance()
        {
            // Arrange
            var account1 = new BankAccount(100m);
            var account2 = new BankAccount(100m);

            // Act
            var result = account1.TranslationForOneSelf(account2, 50m);

            // Assert
            Assert.IsTrue(result);
            Assert.AreEqual(150m, account1.Balance);
            Assert.AreEqual(50m, account2.Balance);
        }

        [TestMethod]
        public void TranslationForOneSelf_NegativeAmount_Unchanged()
        {
            // Arrange
            var account1 = new BankAccount(100m);
            var account2 = new BankAccount(100m);

            // Act
            var result = account1.TranslationForOneSelf(account2, -10m);

            // Assert
            Assert.IsFalse(result);
            Assert.AreEqual(100m, account1.Balance);
            Assert.AreEqual(100m, account2.Balance);
        }

        [TestMethod]
        public void TranslationForOneSelf_MoreThanBalance_Unchanged()
        {
            // Arrange
            var account1 = new BankAccount(100m);
            var account2 = new BankAccount(100m);

            // Act
            var result = account1.TranslationForOneSelf(account2, 150m);

            // Assert
            Assert.IsFalse(result);
            Assert.AreEqual(100m, account1.Balance);
            Assert.AreEqual(100m, account2.Balance);
        }

        [TestMethod]
        public void BankAccountTopUp_ValidAmount_IncreasesBalance()
        {
            // Arrange
            var account = new BankAccount(100m);

            // Act
            var result = account.BankAccountTopUp(10m);

            // Assert
            Assert.IsTrue(result);
            Assert.AreEqual(110m, account.Balance);
        }

        [TestMethod]
        public void BankAccountTopUp_NegativeAmount_Unchanged()
        {
            // Arrange
            var account = new BankAccount(100m);

            // Act
            var result = account.BankAccountTopUp(-10m);

            // Assert
            Assert.IsFalse(result);
            Assert.AreEqual(100m, account.Balance);
        }

        [TestMethod]
        public void TranslationForSomeOne_ValidAmount_DecreasesBalance()
        {
            // Arrange
            var account1 = new BankAccount(100m);
            var account2 = new BankAccount(100m);

            // Act
            var result = account1.TranslationForSomeOne(account2, 50m);

            // Assert
            Assert.IsTrue(result);
            Assert.AreEqual(50m, account1.Balance);
            Assert.AreEqual(150m, account2.Balance);
        }

        [TestMethod]
        public void TranslationForSomeOne_NegativeAmount_Unchanged()
        {
            // Arrange
            var account1 = new BankAccount(100m);
            var account2 = new BankAccount(100m);

            // Act
            var result = account1.TranslationForSomeOne(account2, -50m);

            // Assert
            Assert.IsFalse(result);
            Assert.AreEqual(100m, account1.Balance);
            Assert.AreEqual(100m, account2.Balance);
        }

        [TestMethod]
        public void TranslationForSomeOne_MoreThanBalance_Unchanged()
        {
            // Arrange
            var account1 = new BankAccount(100m);
            var account2 = new BankAccount(100m);

            // Act
            var result = account1.TranslationForSomeOne(account2, 150m);

            // Assert
            Assert.IsFalse(result);
            Assert.AreEqual(100m, account1.Balance);
            Assert.AreEqual(100m, account2.Balance);
        }

        [TestMethod]
        public void Dispose_WiyhTransactions_WriteHistoryToFile()
        {
            // Arrange
            string filepath = "transactions.txt";
            if (File.Exists(filepath))
            {
                File.Delete(filepath);
            }

            var account1 = new BankAccount(100m);
            var account2 = new BankAccount(100m);
            account1.TranslationForSomeOne(account2, 50m);

            // Act
            account1.Dispose();

            //Assert
            Assert.IsTrue(File.Exists(filepath));

            string text = File.ReadAllText(filepath);
            StringAssert.Contains(text, "Выписка из банка на ");
            StringAssert.Contains(text, "Тип операции: Исходящий");
            StringAssert.Contains(text, "Сумма перевода: 50");
            StringAssert.Contains(text, "Баланс на текущий момент: 50");
        }
    }
}
