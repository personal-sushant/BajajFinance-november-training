
using System;
using System.Data;
using Microsoft.Data.SqlClient;
namespace AssignmentOnDisconnectedArch;
 

    internal class Program
    {
        static void Main(string[] args)
        {
        string connectionString= "Server=SUSHANT96572D4\\SQLEXPRESS; Database=ecommerce;Trusted_Connection=True;TrustServerCertificate=True;";

        using (SqlConnection cn = new SqlConnection(connectionString))
        {
            using (SqlDataAdapter DA =
                new SqlDataAdapter("SELECT * FROM Employee", cn))
            {
                // Automatically generates INSERT, UPDATE and DELETE commands
                SqlCommandBuilder builder = new SqlCommandBuilder(DA);

                // Create DataSet
                DataSet DS = new DataSet();

                // Fetch records from database into DataSet
                DA.Fill(DS, "Employee");

                Console.WriteLine("All Employees:");

                foreach (DataRow row in DS.Tables["Employee"].Rows)
                {
                    Console.WriteLine(
                        $"ID: {row["EmployeeId"]}, " +
                        $"Name: {row["FirstName"]} {row["LastName"]}, " +
                        $"Email: {row["Email"]}, " +
                        $"Phone: {row["PhoneNumber"]}, " +
                        $"Salary: {row["Salary"]}, " +
                        $"Joining Date: {row["JoiningDate"]}"
                    );
                }

                // --------------------------------
                // 1. INSERT NEW EMPLOYEE
                // --------------------------------

                Console.WriteLine("\nInserting New Employee");

                DataRow newRow = DS.Tables["Employee"].NewRow();

                newRow["FirstName"] = "Ravi";
                newRow["LastName"] = "Rambo";
                newRow["Email"] = "ravi@gmail.com";
                newRow["PhoneNumber"] = "9876543210";
                newRow["Salary"] = 45000.00;
                newRow["JoiningDate"] = new DateTime(2026, 11, 18);

                DS.Tables["Employee"].Rows.Add(newRow);

                DA.Update(DS.Tables["Employee"]);

                Console.WriteLine("Employee inserted successfully!");

                // --------------------------------
                // 2. UPDATE EXISTING EMPLOYEE
                // --------------------------------

                Console.WriteLine("\nUpdating Existing Employee");

                DataRow existingRow = DS.Tables["Employee"].Rows[0];

                existingRow["Salary"] = 60000.00;
                

                DA.Update(DS.Tables["Employee"]);

                Console.WriteLine("Employee updated successfully!");

                // --------------------------------
                // 3. DELETE EXISTING EMPLOYEE
                // --------------------------------

                Console.WriteLine("\nDeleting Existing Employee");

                DS.Tables["Employee"].Rows[2].Delete();

                DA.Update(DS.Tables["Employee"]);

                Console.WriteLine("Employee deleted successfully!");
            }
        }

        }
      
    }
 
