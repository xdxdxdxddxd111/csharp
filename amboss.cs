using System;
using System.Data;
using System.Data.SqlClient;

class Program
{
    static void Main()
    {

        string connectionString = "Data Source=your_server;Initial Catalog=StoreDB;Integrated Security=True";

        try
        {

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string queryCategories = "SELECT * FROM Categories";
                string queryProducts = "SELECT * FROM Products";

                SqlDataAdapter adapterCategories = new SqlDataAdapter(queryCategories, conn);
                SqlDataAdapter adapterProducts = new SqlDataAdapter(queryProducts, conn);

                DataSet dataSet = new DataSet("StoreDB");
                adapterCategories.Fill(dataSet, "Categories");
                adapterProducts.Fill(dataSet, "Products");

                DataRelation relation = new DataRelation("FK_Products_Categories",
                    dataSet.Tables["Categories"].Columns["Id"],
                    dataSet.Tables["Products"].Columns["CategoryId"]);
                dataSet.Relations.Add(relation);

                ProcessDataInMemory(dataSet);

                SyncChangesToDatabase(adapterProducts, dataSet, "Products");

                Console.WriteLine("\nДанные успешно обновлены в базе данных!");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Произошла ошибка: {ex.Message}");
        }
        finally
        {
            Console.ReadLine();
        }
    }

    static void ProcessDataInMemory(DataSet dataSet)
    {

        AddProduct(dataSet);

        EditProduct(dataSet);

        DeleteProduct(dataSet);

        FilterAndCompute(dataSet);
    }

    static void AddProduct(DataSet dataSet)
    {
        DataRow newProductRow = dataSet.Tables["Products"].NewRow();
        newProductRow["Title"] = "Новый Товар";
        newProductRow["Price"] = 10000m;
        newProductRow["CategoryId"] = 1;
        dataSet.Tables["Products"].Rows.Add(newProductRow);
    }

    static void EditProduct(DataSet dataSet)
    {
        DataRow existingProduct = dataSet.Tables["Products"].Rows.Find("Id");
        if (existingProduct != null)
        {
            existingProduct["Price"] = 15000m;
        }
    }

    static void DeleteProduct(DataSet dataSet)
    {
        DataRow productToDelete = dataSet.Tables["Products"].Rows.Find("Id");
        if (productToDelete != null)
        {
            productToDelete.Delete();
        }
    }

    static void FilterAndCompute(DataSet dataSet)
    {
        DataView view = new DataView(dataSet.Tables["Products"]);
        view.RowFilter = "Price > 1000";

        foreach (DataRowView row in view)
        {
            Console.WriteLine($"Title: {row["Title"]}, Price: {row["Price"]}");
        }

        decimal totalPrice;
        
        object computedValue = dataSet.Tables["Products"].Compute("SUM(Price)", "");
        if (computedValue != DBNull.Value)
        {
            totalPrice = (decimal)computedValue;
        }
        else
        {
            totalPrice = 0m;
        }

        Console.WriteLine($"Общая стоимость: {totalPrice}");

    }

    static void SyncChangesToDatabase(SqlDataAdapter adapter, DataSet dataSet, string tableName)
    {
        adapter.InsertCommand = new SqlCommand("INSERT INTO " + tableName + " (Title, Price,)");
    }
}
