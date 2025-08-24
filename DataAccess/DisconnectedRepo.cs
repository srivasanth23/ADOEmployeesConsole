using ADOEmployeesConsole.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADOEmployeesConsole.DataAccess
{
    public class DisconnectedRepo
    {
        SqlDataAdapter _adapter; // does the CRUD operations
        DataSet _dataSet; // keeps a copy of database for offline use

        // Here we are reading the database and copying in DataSet()
        public DisconnectedRepo()
        {
            SqlConnection con = new SqlConnection(Utils.DbConfig.ConnectionString);
            _adapter = new SqlDataAdapter("SELECT * FROM EMployees", con);
            _dataSet = new DataSet();
            _adapter.Fill(_dataSet, "Employees");

            SqlCommandBuilder sqlCommandBuilder = new SqlCommandBuilder(_adapter);
        }


        //Read employees
        public void GetEmloyees()
        {
            Console.WriteLine("\n--- Employee List (Disconnected) ---");
            foreach (DataRow row in _dataSet.Tables["Employees"].Rows)
            {
                Console.WriteLine($"ID: {row["EmployeeID"]}, Name: {row["Name"]}, Dept: {row["Department"]}, Email: {row["Email"]}, Salary: {row["Salary"]}");
            }
        }


        // CREATe Employee
        public void AddEmployee(Employee emp)
        {
            DataRow newRow = _dataSet.Tables["Employees"].NewRow();
            newRow["EmployeeID"] = emp.EmployeeId;
            newRow["Name"] = emp.Name;
            newRow["Department"] = emp.Department;
            newRow["Email"] = emp.Email;
            newRow["Salary"] = emp.Salary;
            _dataSet.Tables["Employees"].Rows.Add(newRow);
            _adapter.Update(_dataSet, "Employees");
            Console.WriteLine("✅ Employee added (Disconnected)!");
        }


        // Update Employee
        public void UpdateEmplyee(int id, string newEmail)
        {
            foreach (DataRow row in _dataSet.Tables["Employees"].Rows)
            {
                if ((int)row["EmployeeId"] == id)
                {
                    row["Email"] = newEmail;
                    break;
                }

                _adapter.Update(_dataSet, "Employees");
                Console.WriteLine("Employee updated (Diconnected)");
            }
        }

        // DELETE Employee
        public void DeleteEmployee(int id)
        {
            foreach (DataRow row in _dataSet.Tables["Employees"].Rows)
            {
                if ((int)row["EmployeeID"] == id)
                {
                    row.Delete();
                    break;
                }
            }
            _adapter.Update(_dataSet, "Employees");
            Console.WriteLine("✅ Employee deleted (Disconnected)!");
        }

    }
}
