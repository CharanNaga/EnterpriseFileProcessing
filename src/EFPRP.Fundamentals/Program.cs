Console.WriteLine("==========================================");
Console.WriteLine(" ENTERPRISE FILE PROCESSING PLATFORM");
Console.WriteLine("       VENDOR REGISTRATION");
Console.WriteLine("==========================================");

Console.WriteLine();

// Constants
const int MaximumTransactions = 1000;
const decimal MaximumAmount = 500000m;

// Collect vendor details
Console.Write("Enter Vendor ID: ");
string vendorId = Console.ReadLine()?.Trim() ?? string.Empty;

Console.Write("Enter Vendor Name: ");
string vendorName = Console.ReadLine()?.Trim() ?? string.Empty;

Console.Write("Enter Vendor Country: ");
string vendorCountry = Console.ReadLine()?.Trim() ?? string.Empty;

Console.Write("Enter Vendor Email: ");
string vendorEmail = Console.ReadLine()?.Trim() ?? string.Empty;

Console.Write("Is Vendor Active? (true/false): ");
string activeInput = Console.ReadLine()?.Trim() ?? string.Empty;

// Validate Boolean input separately
if (!bool.TryParse(activeInput, out bool isActive))
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Error: Invalid input. Enter true or false for vendor status.");
    Console.ResetColor();
    return;
}

Console.Write("Enter Transaction Count: ");
string transactionCountInput = Console.ReadLine()?.Trim() ?? string.Empty;

if (!int.TryParse(transactionCountInput, out int transactionCount))
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Error: Transaction count must be a valid whole number.");
    Console.ResetColor();
    return;
}

Console.Write("Enter Total Transaction Amount: ");
string totalAmountInput = Console.ReadLine()?.Trim() ?? string.Empty;

if (!decimal.TryParse(totalAmountInput, out decimal totalAmount))
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Error: Total transaction amount must be a valid number.");
    Console.ResetColor();
    return;
}

// Display vendor information
Console.WriteLine();
Console.WriteLine("==========================================");
Console.WriteLine("           VENDOR DETAILS");
Console.WriteLine("==========================================");

Console.WriteLine($"Vendor ID: {vendorId}");
Console.WriteLine($"Vendor Name: {vendorName}");
Console.WriteLine($"Vendor Country: {vendorCountry}");
Console.WriteLine($"Vendor Email: {vendorEmail}");
Console.WriteLine($"Vendor Active: {isActive}");
Console.WriteLine($"Transaction Count: {transactionCount}");
Console.WriteLine($"Total Transaction Amount: {totalAmount:N2}");

// Transaction volume classification
Console.WriteLine();
Console.WriteLine("========== TRANSACTION ANALYSIS ==========");

if (transactionCount <= 0)
{
    Console.WriteLine("Transaction volume cannot be classified because the count is invalid.");
}
else if (transactionCount <= 300)
{
    Console.WriteLine("Info: Low transaction volume.");
}
else if (transactionCount <= 800)
{
    Console.WriteLine("Info: Medium transaction volume.");
}
else if (transactionCount <= MaximumTransactions)
{
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("Warning: High transaction volume. Additional monitoring may be required.");
    Console.ResetColor();
}
else
{
    Console.WriteLine("Transaction count exceeds the maximum permitted limit.");
}

// Business validations
Console.WriteLine();
Console.WriteLine("========== VENDOR VALIDATION ==========");

bool isValid = true;

// Vendor ID validation
if (string.IsNullOrWhiteSpace(vendorId))
{
    Console.WriteLine("Error: Vendor ID is required.");
    isValid = false;
}

// Vendor name validation
if (string.IsNullOrWhiteSpace(vendorName))
{
    Console.WriteLine("Error: Vendor name is required.");
    isValid = false;
}

// Country validation
if (string.IsNullOrWhiteSpace(vendorCountry))
{
    Console.WriteLine("Error: Vendor country is required.");
    isValid = false;
}

// Email validation
if(string.IsNullOrWhiteSpace(vendorEmail))
{
    Console.WriteLine("Error: Vendor email is required.");
    isValid = false;
}

else if(!vendorEmail.Contains('@') || !vendorEmail.Contains('.'))
{
    Console.WriteLine("Error: Vendor email format is invalid.");
    isValid = false;
}

// Vendor status validation
if (!isActive)
{
    Console.WriteLine("Error: Vendor is inactive.");
    isValid = false;
}

// Transaction count validation
if (transactionCount <= 0)
{
    Console.WriteLine("Error: Transaction count must be greater than zero.");
    isValid = false;
}
else if (transactionCount > MaximumTransactions)
{
    Console.WriteLine($"Error: Transaction count cannot exceed {MaximumTransactions}.");
    isValid = false;
}

// Transaction amount validation
if (totalAmount <= 0)
{
    Console.WriteLine("Error: Total transaction amount must be greater than zero.");
    isValid = false;
}
else if (totalAmount > MaximumAmount)
{
    Console.WriteLine($"Error: Total transaction amount cannot exceed {MaximumAmount:N2}.");
    isValid = false;
}

// Final registration result
Console.WriteLine();
Console.WriteLine("==========================================");
Console.WriteLine("          REGISTRATION RESULT");
Console.WriteLine("==========================================");

if (isValid)
{
    decimal averageTransactionAmount = totalAmount / transactionCount;

    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Vendor registration validation successful.");
    Console.ResetColor();

    Console.WriteLine($"Average Transaction Amount: {averageTransactionAmount:N2}");
}
else
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Vendor registration validation failed.");
    Console.ResetColor();

    Console.WriteLine("Please correct the above validation errors.");
}

Console.WriteLine();
Console.WriteLine($"Processing Timestamp (UTC): {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}");
Console.WriteLine("==========================================");

Console.WriteLine();
Console.WriteLine("Press any key to exit...");
Console.ReadKey();