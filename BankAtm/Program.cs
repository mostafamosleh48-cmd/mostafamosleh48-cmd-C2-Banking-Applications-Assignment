const int pin = 1234;
int remainingAttempts = 3;
bool isAuthenticated = false;
int userPin;
while (remainingAttempts > 0)
{
    Console.Write("Enter your pin: ");
    bool isPinNumber = int.TryParse(Console.ReadLine(), out userPin);
    Console.WriteLine("");
    if (isPinNumber && userPin == pin)
    {
        isAuthenticated = true;
        break;
    }
    else
    {
        remainingAttempts--;
        Console.WriteLine("Authentication failed!");
        Console.WriteLine($"your remaining attempts: {remainingAttempts}");
        if (remainingAttempts == 0) break;
        Console.WriteLine("Please try again : ");
    }
}

// Menu // 
if (isAuthenticated)
{
    decimal balance = 15000m;
    int option;
    bool isFinished = false;
    while (true && !isFinished)
    {
        Console.WriteLine("1- Check your balance ");
        Console.WriteLine("2- Withdraw Cash ");
        Console.WriteLine("3- Deposit Cash ");
        Console.WriteLine("4- Exit ");
        Console.Write("Enter your choice: ");
        int.TryParse(Console.ReadLine(), out option);
        switch (option)
        {
            case 1:
                Console.WriteLine($"Your balance is: {balance:N2} EGP");
                break;
            case 2:
                // withdreaw logic coming soon
                break;
            case 3:
                // deposit logic coming soon
                break;
            case 4:
                Console.WriteLine("Thank you, Goodbye!");
                isFinished = true;
                break;
            default:
                Console.WriteLine("Invalid option, please try again");
                break;
        }
    }
}
else
{
    Console.WriteLine("Authentication failed!");
    Console.WriteLine("access is blocked");
}