string employeeName = "Osama Mohamed";
decimal basicSalary = 8000m;
decimal grossSales = 210000m;
decimal returnedProducts = 6000m;
decimal monthlyTarget = 120000m;

bool isValid = true;
string errorMessage = "";
if (isValid)
{
    /// rule 1
    decimal NetSales = grossSales - returnedProducts;


    if(basicSalary< 0)
    {
        isValid = false;
        errorMessage = "Basic salary cannot be negative.";
    }
    else if (grossSales < 0)
    {
        isValid = false;
        errorMessage = "Gross sales cannot be negative.";
    }
    else if (returnedProducts < 0)
    {
        isValid = false;
        errorMessage = "Returned products cannot be negative.";
    }
    else if (returnedProducts > grossSales)
    {
        isValid = false;
        errorMessage = "Returned products value cannot exceed gross sales.";
    }else if (monthlyTarget <= 0)
    {
        isValid = false;
        errorMessage = "Monthly target must be greater than zero.";
    }




    Console.WriteLine("==================================================");
    Console.WriteLine("        MONTHLY SALES COMPENSATION REPORT");
    Console.WriteLine("==================================================");
    Console.WriteLine($"Employee Name          : {employeeName}");
    Console.WriteLine($"Net Sales              : {NetSales} EGP");
   
    Console.WriteLine("==================================================");

}
else
{
    Console.WriteLine($"Error: {errorMessage}");
}
