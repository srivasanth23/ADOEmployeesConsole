using ADOEmployeesConsole.DataAccess;
using ADOEmployeesConsole.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADOEmployeesConsole
{
    class Program
    {
        static void Main()
        {
            //Connected Architeture
            Console.WriteLine("=== Connected Architecture ===");
            ConnectedRepo connected = new ConnectedRepo(); //instance of connctedRepo class
            //connected.AddEmployee(new Models.Employee { EmployeeId = 101, Name = "John", Department = "IT", Email = "john@company.com", Salary = 50000 });
            //connected.AddEmployee(new Models.Employee { EmployeeId = 102, Name = "Srivasanth", Department = "Finance", Email = "srivasanth@company.com", Salary = 1000000 });
            //connected.AddEmployee(new Models.Employee { EmployeeId = 103, Name = "Sriram", Department = "CA", Email = "sriram@company.com", Salary = 100000 });
            connected.GetEmployee();
            connected.UpdateEmployee(101, "johnBhai@gmail.com");
            connected.DeleteEmployee(101);




            // Disconnected Architecture
            Console.WriteLine("\n=== Disconnected Architecture ===");
            DisconnectedRepo disconnected = new DisconnectedRepo();
            disconnected.AddEmployee(new Employee { EmployeeId = 104, Name = "Alice", Department = "HR", Email = "alice@company.com", Salary = 60000 });
            disconnected.GetEmloyees();
            disconnected.UpdateEmplyee(104, "alice.hr@company.com");
            disconnected.DeleteEmployee(102);
        }
    }
}
