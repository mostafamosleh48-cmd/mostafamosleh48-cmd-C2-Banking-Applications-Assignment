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

if (isAuthenticated)
{
    Console.WriteLine("You have successfully authenticated!");
}
else
{
    Console.WriteLine("Authentication failed!");
    Console.WriteLine("access is blocked");
}