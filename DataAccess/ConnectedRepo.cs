using ADOEmployeesConsole.Models;
using ADOEmployeesConsole.Utils;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADOEmployeesConsole.DataAccess
{
    public class ConnectedRepo
    {
        // Create Employee
        public void AddEmployee(Employee employee)
        {
            using (SqlConnection con = new SqlConnection(DbConfig.ConnectionString))
            {
                con.Open(); // Open the sql Connection
                Console.WriteLine("Connection opened successfully");

                string query = "INSERT INTO Employees (EmployeeID, Name, Department, Email, Salary)" +
                    "VALUES (@EmployeeID, @Name, @Department, @Email, @Salary)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@EmployeeID", employee.EmployeeId);
                cmd.Parameters.AddWithValue("@Name", employee.Name);
                cmd.Parameters.AddWithValue("@Department", employee.Department);
                cmd.Parameters.AddWithValue("@Email", employee.Email);
                cmd.Parameters.AddWithValue("@Salary", employee.Salary);

                cmd.ExecuteNonQuery();
                Console.WriteLine("✅ Employee added successfully!");

                con.Close(); // Open the sql Connection
                Console.WriteLine("Connection closed successfully");
            }
        }
        


        // Read Employees
        public void GetEmployee()
        {
            using(SqlConnection con = new SqlConnection(DbConfig.ConnectionString))
            {
                con.Open(); Console.WriteLine("Connection Succesfull");

                SqlCommand cmd = new SqlCommand("SELECT * FROM Employees", con);
                SqlDataReader reader = cmd.ExecuteReader();

                Console.WriteLine("\n--- EMployee List ---");
                while (reader.Read())
                {
                    Console.WriteLine($"ID: {reader["EmployeeID"]},  Name: {reader["Name"]}, Dept: {reader["Department"]}, Email: {reader["Email"]}, Salary: {reader["Salary"]}");
                }

                reader.Close();
                Console.WriteLine("Connection Stopped succefully");
            }
        }


        // UPDATE Employee
        public void UpdateEmployee(int id, string newEmail)
        {
            using (SqlConnection con = new SqlConnection(DbConfig.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("UPDATE Employees SET Email=@Email WHERE EmployeeID=@ID", con);
                cmd.Parameters.AddWithValue("@Email", newEmail);
                cmd.Parameters.AddWithValue("@ID", id);
                cmd.ExecuteNonQuery();
                Console.WriteLine("✅ Employee updated successfully!");
            }
        }

        // DELETE Employee
        public void DeleteEmployee(int id)
        {
            using (SqlConnection con = new SqlConnection(DbConfig.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM Employees WHERE EmployeeID=@ID", con);
                cmd.Parameters.AddWithValue("@ID", id);
                cmd.ExecuteNonQuery();
                Console.WriteLine("✅ Employee deleted successfully!");
            }
        }
    }
}
