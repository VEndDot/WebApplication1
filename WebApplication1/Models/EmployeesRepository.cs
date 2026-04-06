namespace WebApplication1.Models
{
    public static class EmployeesRepository
    {
        private static List<Employee> employees = new List<Employee>
        {
            new Employee(1, "John Doe", "Engineer", 60000),
            new Employee(2, "Jane Smith", "Manager", 75000),
            new Employee(3, "Sam Brown", "Technician", 50000)
        };

        public static List<Employee> GetEmployees() => employees;

        public static Employee? GetEmployeeById(int employeeId)
        {
            return employees.FirstOrDefault(x => x.Id == employeeId);
        }

        public static Employee? GetEmployeeByName(string? name)
        {
            return employees.FirstOrDefault(x => x.Name.Contains(name ?? string.Empty, StringComparison.OrdinalIgnoreCase));
        }

        public static void AddEmployee(Employee? emp)
        {
            if (emp is not null)
                employees.Add(emp);
        }

        public static bool UpdateEmployee(Employee? employee)
        {
            if (employee is not null)
            {
                var e = employees.FirstOrDefault(x => x.Id == employee.Id);

                if (e is not null)
                {
                    e.Name = employee.Name;
                    e.Salary = employee.Salary;
                    e.Position = employee.Position;

                    return true;
                }
            }

            return false;
        }

        public static bool DeleteEmployee(int employeeId)
        {
            var emp = employees.FirstOrDefault(x => x.Id == employeeId);

            if (emp is not null)
            {
                employees.Remove(emp);
                return true;
            }

            return false;
        }
    }
}
