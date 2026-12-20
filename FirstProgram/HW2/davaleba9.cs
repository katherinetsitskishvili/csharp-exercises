decimal balance = 1000m;

Console.WriteLine("1. Check balance");
Console.WriteLine("2. Deposit");
Console.WriteLine("3. Withdraw");
Console.Write("Choose operation: ");
int choice = int.Parse(Console.ReadLine());

switch (choice)
{
    case 1:
        Console.WriteLine($"Current balance: {balance} GEL");
        break;

    case 2:
        Console.Write("Enter amount: ");
        decimal depositAmount = decimal.Parse(Console.ReadLine());
        balance += depositAmount;
        Console.WriteLine($"New balance: {balance} GEL");
        break;

    case 3:
        Console.Write("Enter amount: ");
        decimal withdrawAmount = decimal.Parse(Console.ReadLine());
        if (balance >= withdrawAmount)
        {
            balance -= withdrawAmount;
            Console.WriteLine($"New balance: {balance} GEL");
        }
        else
        {
            Console.WriteLine("Insufficient balance");
        }
        break;

    default:
        Console.WriteLine("Invalid operation");
        break;
}