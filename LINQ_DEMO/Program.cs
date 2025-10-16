using System;
using System.Collections.Generic;
using System.Linq;


    // --- Model Classes ---
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Department { get; set; }
        public decimal Salary { get; set; }
        public int DepartmentId { get; set; }
    }

    public class Department
    {
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            List<Employee> employees = new List<Employee>
            {
                new Employee { Id = 1, Name = "John", Department = "IT", Salary = 60000, DepartmentId = 1 },
                new Employee { Id = 2, Name = "Sarah", Department = "HR", Salary = 50000, DepartmentId = 2 },
                new Employee { Id = 3, Name = "Steve", Department = "IT", Salary = 70000, DepartmentId = 1 },
                new Employee { Id = 4, Name = "Anna", Department = "Finance", Salary = 80000, DepartmentId = 3 },
                new Employee { Id = 5, Name = "Mike", Department = "Finance", Salary = 65000, DepartmentId = 3 },
                new Employee { Id = 6, Name = "John", Department = "IT", Salary = 60000, DepartmentId = 1 } 
            };

            List<Department> departments = new List<Department>
            {
                new Department { DepartmentId = 1, DepartmentName = "IT" },
                new Department { DepartmentId = 2, DepartmentName = "HR" },
                new Department { DepartmentId = 3, DepartmentName = "Finance" }
            };

            Console.WriteLine("1️⃣ Employees with Salary > 60000:");
            var highSalary = employees.Where(e => e.Salary > 60000);
            foreach (var e in highSalary)
                Console.WriteLine($"{e.Name} - {e.Salary}");
            Console.WriteLine();

            Console.WriteLine("2️⃣ Employee Names and Salaries:");
            var nameAndSalary = employees.Select(e => new { e.Name, e.Salary });
            foreach (var e in nameAndSalary)
                Console.WriteLine($"{e.Name} - {e.Salary}");
            Console.WriteLine();

            Console.WriteLine("3️⃣ Employees Sorted by Name (Ascending):");
            var sortByName = employees.OrderBy(e => e.Name);
            foreach (var e in sortByName)
                Console.WriteLine($"{e.Name} - {e.Salary}");
            Console.WriteLine();

            Console.WriteLine("Employees Sorted by Salary (Descending):");
            var sortBySalary = employees.OrderByDescending(e => e.Salary);
            foreach (var e in sortBySalary)
                Console.WriteLine($"{e.Name} - {e.Salary}");
            Console.WriteLine();

            Console.WriteLine("4️⃣ Grouped by Department:");
            var grouped = employees.GroupBy(e => e.Department);
            foreach (var group in grouped)
            {
                Console.WriteLine($"{group.Key} Department:");
                foreach (var emp in group)
                    Console.WriteLine($" - {emp.Name}");
            }
            Console.WriteLine();

            Console.WriteLine("5️⃣ Joined Data (Employee + Department):");
            var joinResult = employees.Join(
                departments,
                e => e.DepartmentId,
                d => d.DepartmentId,
                (e, d) => new { e.Name, d.DepartmentName }
            );
            foreach (var item in joinResult)
                Console.WriteLine($"{item.Name} - {item.DepartmentName}");
            Console.WriteLine();

            // --- 5B. GroupJoin (Department + Employees) ---
            Console.WriteLine("GroupJoin: Departments and their Employees");
            var groupJoin = departments.GroupJoin(
                employees,
                d => d.DepartmentId,
                e => e.DepartmentId,
                (d, empGroup) => new { d.DepartmentName, Employees = empGroup }
            );

            foreach (var dept in groupJoin)
            {
                Console.WriteLine($"{dept.DepartmentName} Department:");
                foreach (var emp in dept.Employees)
                    Console.WriteLine($" - {emp.Name}");
                if (!dept.Employees.Any())
                    Console.WriteLine(" (No employees)");
            }
            Console.WriteLine();

            // --- 6. Distinct (Distinct) ---
            Console.WriteLine("6️⃣ Distinct Employee Names:");
            var distinctNames = employees.Select(e => e.Name).Distinct();
            Console.WriteLine(string.Join(", ", distinctNames));
            Console.WriteLine();

            // --- 7. Pagination (Skip / Take) ---
            Console.WriteLine("7️⃣ Pagination (Page 2, 2 employees per page):");
            int pageSize = 2;
            int pageNumber = 2;
            var page2 = employees.Skip((pageNumber - 1) * pageSize).Take(pageSize);
            foreach (var emp in page2)
                Console.WriteLine($"Employee {emp.Id}: {emp.Name}");
            Console.WriteLine();

            Console.WriteLine("✅ All tasks executed successfully!");
            Console.ReadLine();
        }
    }
