ibmtechaccount tech1 = new ibmtechaccount();
tech1.name = "huduma mens account";
tech1.yearoffoundation = 2004;
tech1.password = "@kazora2002";
tech1.members = 67;
Console.WriteLine("what is you account balance");
tech1.Balance = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("what is the company id ?");
tech1.Id = Convert.ToInt32(Console.ReadLine());
tech1.deposit(3467);
Console.WriteLine($"To the {tech1.name} ,since {tech1.yearoffoundation} the have been an increase in memebers from 34 to{tech1.members} members " +
    $"the  have been an increass of account financial to {tech1.Balance}");







class ibmtechaccount
{
    //data
    public string name;
    public int yearoffoundation;
    public string password;
    public int members;
    //property
    private double balance;
    private int id;
    public double Balance
    {
        get { return balance; }
        set { balance = value; }
    }
    public int Id
    {
        get { return id; }
        set {  id = value; }
    }
    //method
    public void deposit(double amount)
    {
        balance = amount + balance;
        if (amount >balance)
            Console.WriteLine($"you have credited {amount} in you saving account");
        return;
    }
}