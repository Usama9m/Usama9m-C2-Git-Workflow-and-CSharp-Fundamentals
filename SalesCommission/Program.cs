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
