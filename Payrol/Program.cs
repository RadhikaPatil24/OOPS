using Payrol;

internal class Program
{
    private static void Main(string[] args)
    {
        List<Employee> employees = new List<Employee>
        {
            new FullTimeEmployee(1, "Alice", 60000.08),
            new ContractEmployee(2, "Bob", 500.09, 80)
        };

        Console.WriteLine("Payroll:");
        foreach (var emp in employees)
        {
            Console.WriteLine($"{emp.empName}: {emp.calculateSalary()}");
        }
    }
}