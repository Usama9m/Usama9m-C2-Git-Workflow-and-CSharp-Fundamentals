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
    decimal TargetAchievement = (NetSales / monthlyTarget) * 100;
    decimal CommissionRate = 0m;
    if (TargetAchievement<50)
    {
        CommissionRate = 0m;
    }
    else if (TargetAchievement >= 50 && TargetAchievement < 100)
    {
        CommissionRate = 0.02m;
    }
    else if (TargetAchievement >= 100 && TargetAchievement < 150)
    {
        CommissionRate = 0.05m;
    }
    else if (TargetAchievement >= 150)
    {
        CommissionRate = 0.8m;
    }
    decimal OriginalCommission = NetSales * CommissionRate;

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
