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
    decimal TargetAchievement = (NetSales / monthlyTarget) * 100m;
    decimal CommissionRate = 0m;
    if (TargetAchievement<50m)
    {
        CommissionRate = 0m;
    }
    else if (TargetAchievement >= 50m && TargetAchievement < 100m)
    {
        CommissionRate = 0.02m;
    }
    else if (TargetAchievement >= 100m && TargetAchievement < 150m)
    {
        CommissionRate = 0.05m;
    }
    else if (TargetAchievement >= 150m)
    {
        CommissionRate = 0.08m;
    }
    decimal OriginalCommission = NetSales * CommissionRate;
    decimal returnRate;
    decimal commissionDeduction = 0m;

    ///Fix division by zero when gross sales is zero
    if (grossSales == 0)
    {

        returnRate = 0m;
    }else
    {
        returnRate = (returnedProducts / grossSales) * 100m;
    }

    if (returnRate > 10m)
    {
        commissionDeduction = OriginalCommission * 0.5m;
    }

    decimal FinalCommission = OriginalCommission - commissionDeduction;



    decimal performanceBonus = 0m;
    if (TargetAchievement>=150m && returnRate <=5m)
    {
        performanceBonus = 2000m;

    }
    else { 
        performanceBonus = 0m;
    }


    if (basicSalary< 0)
    {
        isValid = false;
        errorMessage = "Basic salary cannot be negative.";
    }
    else if (grossSales < 0m)
    {
        isValid = false;
        errorMessage = "Gross sales cannot be negative.";
    }
    else if (returnedProducts < 0m )
    {
        isValid = false;
        errorMessage = "Returned products cannot be negative.";
    }
    else if (returnedProducts > grossSales)
    {
        isValid = false;
        errorMessage = "Returned products value cannot exceed gross sales.";
    }else if (monthlyTarget <= 0m)
    {
        isValid = false;
        errorMessage = "Monthly target must be greater than zero.";
    }

    decimal FinalCompensation = basicSalary + FinalCommission + performanceBonus;

    string PerformanceStatus;
    if (TargetAchievement >= 150m)
    {
        PerformanceStatus = "Outstanding";
    }
    else if (TargetAchievement >= 100m && TargetAchievement < 150m)
    {
        PerformanceStatus = " Target Achieved";
    }
    else if (TargetAchievement >= 50m && TargetAchievement < 100m) 
    {
        PerformanceStatus = "Below Target ";

    }else
    {
        PerformanceStatus = "Needs Improvement";
    }


    Console.WriteLine("==================================================");
    Console.WriteLine("        MONTHLY SALES COMPENSATION REPORT");
    Console.WriteLine("==================================================");
    Console.WriteLine($"Employee Name: {employeeName}");
    Console.WriteLine($"Basic Salary: {basicSalary:N2}");
    Console.WriteLine($"Gross Sales: {grossSales:N2}");
    Console.WriteLine($"Returned Products: {returnedProducts:N2}");
    Console.WriteLine($"Net Sales: {NetSales:N2}");
    Console.WriteLine($"Monthly Target: {monthlyTarget:N2}");
    Console.WriteLine($"Target Achievement: {TargetAchievement:N2}%");
    Console.WriteLine($"Commission Rate: {CommissionRate:N2}");
    Console.WriteLine($"Return Rate: {returnRate:N2}%");
    Console.WriteLine($"Original Commission: {OriginalCommission:N2}");
    Console.WriteLine($"Commission Deduction: {commissionDeduction:N2}");
    Console.WriteLine($"Final Commission: {FinalCommission:N2}");
    Console.WriteLine($"Performance Bonus: {performanceBonus:N2}");

    Console.WriteLine("==================================================");

}
else
{
    Console.WriteLine($"Error: {errorMessage}");
}
