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
    decimal openingBalance = balance;
    int totalWithdrawal = 0;
    int totalDeposited = 0;
    int available200Notes = 20;
    int available100Notes = 30;
    const int dailyWithdrawalLimit = 10000;
    const int minimumWithdrawal = 100;
    const int maximumWithdrawal = 5000;
    const int maximumDeposit = 20000;
    bool isFinished = false;
    int option;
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
                Console.WriteLine("how many banknotes do you want to withdraw?");
                if (!int.TryParse(Console.ReadLine(), out int count) || count < 0)
                {
                    Console.WriteLine("Invalid number of notes!");
                }

                int depositTotal = 0;
                int deposited200Notes = 0;
                int deposited100Notes = 0;

                for (int i = 1; i <= count; i++)
                {
                    Console.WriteLine($"Deposit note {i}:");
                    if (!int.TryParse(Console.ReadLine(), out int depositedNote))
                    {
                        Console.WriteLine("Invalid banknote. Rejected!");
                        continue;
                    }

                    if (depositedNote != 100 && depositedNote != 200)
                    {
                        Console.WriteLine("Only 100 and 200 EGP are accepted.");
                        continue;
                    }

                    if (depositTotal + depositedNote > maximumDeposit)
                    {
                        Console.WriteLine("Deposit limit reached. Stopping deposit.");
                        break;
                    }

                    depositTotal += depositedNote;
                    if (depositedNote == 200)
                        deposited200Notes++;
                    else
                        deposited100Notes++;

                    Console.WriteLine("Banknote accepted!");
                }

                if (depositTotal == 0)
                {
                    Console.WriteLine("No deposit was made.");
                    break;
                }

                balance += depositTotal;
                totalDeposited += depositTotal;

                available200Notes += deposited200Notes;
                available100Notes += deposited100Notes;

                Console.WriteLine("Deposit completed successfully!");
                Console.WriteLine($"Accepted total: {depositTotal:N2} EGP");
                Console.WriteLine($"Remaining balance: {balance:N2} EGP");

                Console.WriteLine($"200 EGP notes deposited: {deposited200Notes}");
                Console.WriteLine($"100 EGP notes deposited: {deposited100Notes}");


                break;

            case 4:
            {
                Console.WriteLine("\n===== SESSION SUMMARY =====");

                Console.WriteLine($"Opening balance : {openingBalance:N2} EGP");
                Console.WriteLine($"Total withdrawn : {totalWithdrawal:N2} EGP");
                Console.WriteLine($"Total deposited : {totalDeposited:N2} EGP");
                Console.WriteLine($"Final balance   : {balance:N2} EGP");

                string balanceStatus;

                if (balance > openingBalance)
                    balanceStatus = "Increased";
                else if (balance < openingBalance)
                    balanceStatus = "Decreased";
                else
                    balanceStatus = "Unchanged";

                Console.WriteLine($"Balance status  : {balanceStatus}");

                Console.WriteLine("===========================");
                Console.WriteLine("Thank you, Goodbye!");

                isFinished = true;
                break;
            }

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