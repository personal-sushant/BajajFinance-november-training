namespace BankSystem;

public delegate void Notification(string message);
internal class BankAccount

{
    public int AccountNumber { get; set; }
    public string name { get; set; }

    public string AdharNumber { get; set; }

    public string PanNumber { get; set; }

    private double balance;

    public double Balance
    {
        get { return balance; }
        set { balance = value; }
    }
    public event Notification? Notify = null;
    public void ATMwithdrawal(double amount)
    {
        if (amount > balance)
        {   
            if(Notify != null)
            {
                Notify("Insufficient balance");
            }
            else
            {
                Console.WriteLine("Insufficient balance");
            }
           
        }
        else
        {
            balance -= amount;
            if (Notify != null)
            {
                Notify($"Dear Customer, Rs.{amount} has been debited from your A/c  {AccountNumber}.   Available Bal: Rs.  {balance}");
            }
            else
            {
                Console.WriteLine($"Dear Customer, Rs.{amount} has been debited from your A/c  {AccountNumber}.   Available Bal: Rs.  {balance}");
            }
          
        }
    }
}
