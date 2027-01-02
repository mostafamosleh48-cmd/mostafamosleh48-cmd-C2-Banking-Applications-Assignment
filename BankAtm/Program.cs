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
    decimal totalWithdrawal = 0m;
    const decimal dailyWithdrawalLimit = 10000m;
    int available200Notes = 20;
    int available100Notes = 30;
    const int minimumWithdrawal = 100;
    const int maximumWithdrawal = 5000;
    while (!isFinished)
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
                
                Console.WriteLine("Enter amount to withdraw: ");
                if (!int.TryParse(Console.ReadLine(), out int amount))
                {
                    Console.WriteLine("Invalid amount!");
                    break;
                }

                // 1. Minimum withdrawal
                if (amount < minimumWithdrawal)
                {
                    Console.WriteLine("Minimum withdrawal is 100 EGP.");
                    break;
                }

                // 2. Maximum withdrawal
                if (amount > maximumWithdrawal)
                {
                    Console.WriteLine("Maximum withdrawal is 5000 EGP.");
                    break;
                }

                // 3. Amount must be a multiple of 100
                if (amount % 100 != 0)
                {
                    Console.WriteLine("Amount must be a multiple of 100.");
                    break;
                }

                // 4. Check customer balance
                if (amount > balance)
                {
                    Console.WriteLine("Insufficient balance.");
                    break;
                }

                if (amount > dailyWithdrawalLimit - totalWithdrawal)
                {
                    Console.WriteLine("Daily withdrawal limit exceeded.");
                    break;
                }

                int notes200 = Math.Min(amount / 200, available200Notes);
                int remainingAmount = amount - (notes200 * 200);
                int notes100 = remainingAmount / 100;
                if (notes100 > available100Notes)
                {
                    Console.WriteLine("ATM cannot dispense the exact amount.");
                    break;
                }

                balance -= amount;
                totalWithdrawal += amount;
                available200Notes -= notes200;
                available100Notes -= notes100;
                Console.WriteLine("Withdrawal successful!");
                Console.WriteLine($"200 EGP notes: {notes200}");
                Console.WriteLine($"100 EGP notes: {notes100}");
                Console.WriteLine($"Withdrawn amount: {amount:N2} EGP");
                Console.WriteLine($"Remaining balance: {balance:N2} EGP");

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