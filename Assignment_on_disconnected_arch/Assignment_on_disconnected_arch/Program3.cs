using Microsoft.Data.SqlClient;
using System.Data;

namespace Assignment_on_disconnected_arch;

internal class Program3
{
    static void Main3(string[] args)
    {
        string connectionString = "Server=SUSHANT96572D4\\SQLEXPRESS; Database=ecommerce;Trusted_Connection=True;TrustServerCertificate=True;";
        using (SqlConnection cn = new SqlConnection(connectionString))
        {
            using (SqlDataAdapter DA =
                new SqlDataAdapter("SELECT * FROM Product", cn))
            {
                SqlCommandBuilder builder = new SqlCommandBuilder(DA);

                DataSet DS = new DataSet();

                // READ
                DA.Fill(DS, "Product");

                Console.WriteLine("All Products");

                foreach (DataRow row in DS.Tables["Product"].Rows)
                {
                    Console.WriteLine(
                        $"ID: {row["ProductId"]}, " +
                        $"Name: {row["ProductName"]}, " +
                        $"Price: {row["Price"]}, " +
                        $"Stock: {row["Stock"]}, " +
                        $"Category ID: {row["CategoryId"]}"
                    );
                }

                // INSERT
                Console.WriteLine("\nInserting Product");

                DataRow newRow = DS.Tables["Product"].NewRow();

                newRow["ProductName"] = "Keyboard";
                newRow["Price"] = 1200;
                newRow["Stock"] = 25;
                newRow["CategoryId"] = 1;

                DS.Tables["Product"].Rows.Add(newRow);

                DA.Update(DS.Tables["Product"]);

                Console.WriteLine("Product inserted!");

                // UPDATE
                Console.WriteLine("\nUpdating Product");

                DataRow existingRow = DS.Tables["Product"].Rows[0];

                existingRow["Price"] = 60000;
                existingRow["Stock"] = 15;

                DA.Update(DS.Tables["Product"]);

                Console.WriteLine("Product updated!");

                // DELETE
                Console.WriteLine("\nDeleting Product");

                DS.Tables["Product"].Rows[0].Delete();

                DA.Update(DS.Tables["Product"]);

                Console.WriteLine("Product deleted!");
            }
        }
    }
}
