#define DEBUG_ACCOUNT

using fortumakov.Attributes;
using fortumakov.rationalNumbers;
using fortumakov.SystemBankAccount.bankAccount;
using fortumakov.SystemBuild.building;

namespace fortumakov
{
    public class Programm
    {
        public static void Task131()
        {

        }

        public static void Task132()
        {

        }

        public static void Task131Home()
        {

        }

        public static void Task132Home()
        {

        }

        public static void Task141()
        {
            BankAccount account = new BankAccount();
            account.DumpToScreen();
        }

        public static void Task142()
        {
            Console.WriteLine("Метаданные класса RationalNumbers:");

            Type type = typeof(RationalNumbers);
            object[] attributes = type.GetCustomAttributes(typeof(DevelopreInfoAttribute), false);

             foreach(DevelopreInfoAttribute attribute in attributes)
            {
                Console.WriteLine($"Разработчик: {attribute.Developer}, дата: {attribute.DevelopmentDate}");
            }
        }

        public static void Task141Home()
        {
            Console.WriteLine("Метаданные класса Building:");

            Type type = typeof(Building);
            object[] attributes = type.GetCustomAttributes(typeof(DevelopreInfo2Attribute), false);

            foreach(DevelopreInfo2Attribute attribute in attributes)
            {
                Console.WriteLine($"Разработчик - {attribute.Developer}, Организация - {attribute.Organization}");
            }
        }

        public static void Main(string[] args)
        {
            Task131();
            Task132();
            Task131Home();
            Task132Home();
            Task141();
            Task142();
            Task141Home();
        }
    }
}