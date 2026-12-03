using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Assignment_on_disconnected_arch
{
    internal class Program2
    {
        static void Main1(String[] args)
        {

            string connectionString = "Server=SUSHANT96572D4\\SQLEXPRESS; Database=ecommerce;Trusted_Connection=True;TrustServerCertificate=True;";
            using (SqlConnection cn = new SqlConnection(connectionString))
            {
                using (SqlDataAdapter DA =
                    new SqlDataAdapter("SELECT * FROM Categories", cn))
                {
                    SqlCommandBuilder builder = new SqlCommandBuilder(DA);

                    DataSet DS = new DataSet();

                    // READ
                    DA.Fill(DS, "Categories");

                    Console.WriteLine("All Categories");

                    foreach (DataRow row in DS.Tables["Categories"].Rows)
                    {
                        Console.WriteLine(
                            $"ID: {row["CategoryId"]}, " +
                            $"Name: {row["CategoryName"]}, " +
                            $"Description: {row["Description"]}"
                        );
                    }

                    // INSERT
                    Console.WriteLine("\nInserting Category");

                    DataRow newRow = DS.Tables["Categories"].NewRow();

                    newRow["CategoryName"] = "Sports";
                    newRow["Description"] = "Sports Equipment";

                    DS.Tables["Categories"].Rows.Add(newRow);

                    DA.Update(DS.Tables["Categories"]);

                    Console.WriteLine("Category inserted!");

                    // UPDATE
                    Console.WriteLine("\nUpdating Category");

                    DataRow existingRow = DS.Tables["Categories"].Rows[0];

                    existingRow["CategoryName"] = "Updated Electronics";

                    DA.Update(DS.Tables["Categories"]);

                    Console.WriteLine("Category updated!");

                    // DELETE
                    Console.WriteLine("\nDeleting Category");

                    // Use only a category that has no associated products.
                    DS.Tables["Categories"].Rows[3].Delete();
                    DA.Update(DS.Tables["Categories"]);

                    Console.WriteLine("Delete operation demonstrated.");
                }
            }
        }
    }
}
