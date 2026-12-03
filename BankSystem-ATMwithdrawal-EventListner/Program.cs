namespace BankSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            BankAccount account = new BankAccount();
            account.AccountNumber = 12345;
            account.AdharNumber = "1234-5678-9012";
            account.PanNumber = "ABCDE1234F";
            account.name = "John Doe";
            account.Balance = 1000.0;
            account.Notify += NotifyThroughSMS;
            account.Notify += NotifyThroughWhatsapp;
            //account.Notify += NotifyThroughWhatsapp;
            account.ATMwithdrawal(500.0);
        }
        public static void NotifyThroughSMS(string message)
        {
            Console.WriteLine("SMS:"+message);
        }
        public static void NotifyThroughWhatsapp(string message)
        {
            Console.WriteLine("Whatsapp:" + message);
        }
    }
}
