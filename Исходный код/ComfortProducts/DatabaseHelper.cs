using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace ComfortProducts
{
    public class DatabaseHelper
    {
        private string connectionString =
            ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        public DataTable GetProducts()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT p.Id,
                    p.Article AS [Артикул],
                    pt.TypeName AS [Тип продукции],
                    p.ProductName AS [Наименование],
                    p.MinPartnerPrice AS [Мин. стоимость],
                    mt.MaterialTypeName AS [Основной материал],
                    ISNULL((SELECT CAST(CEILING(SUM(pw.ManufacturingTime)) AS INT)
                            FROM ProductWorkshops pw WHERE pw.ProductId = p.Id), 0) AS [Время изготовления, ч]
                    FROM Products p
                    JOIN ProductTypes pt ON p.ProductTypeId = pt.Id
                    JOIN MaterialTypes mt ON p.MainMaterialId = mt.Id";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        public DataTable GetProductTypes()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter("SELECT Id, TypeName FROM ProductTypes", conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        public DataTable GetMaterialTypes()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter("SELECT Id, MaterialTypeName FROM MaterialTypes", conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        public DataRow GetProductById(int id)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM Products WHERE Id = @id", conn);
                adapter.SelectCommand.Parameters.AddWithValue("@id", id);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt.Rows.Count > 0 ? dt.Rows[0] : null;
            }
        }

        public void SaveProduct(string article, int typeId, string name, decimal price, int materialId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(@"INSERT INTO Products
                    (Article, ProductTypeId, ProductName, MinPartnerPrice, MainMaterialId)
                    VALUES (@article, @typeId, @name, @price, @materialId)", conn);
                cmd.Parameters.AddWithValue("@article", article);
                cmd.Parameters.AddWithValue("@typeId", typeId);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@price", price);
                cmd.Parameters.AddWithValue("@materialId", materialId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateProduct(int id, string article, int typeId, string name, decimal price, int materialId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(@"UPDATE Products SET
                    Article = @article, ProductTypeId = @typeId, ProductName = @name,
                    MinPartnerPrice = @price, MainMaterialId = @materialId
                    WHERE Id = @id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@article", article);
                cmd.Parameters.AddWithValue("@typeId", typeId);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@price", price);
                cmd.Parameters.AddWithValue("@materialId", materialId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable GetWorkshopsByProduct(int productId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(@"SELECT w.WorkshopName AS [Цех],
                    w.WorkerCount AS [Количество человек],
                    pw.ManufacturingTime AS [Время, ч]
                    FROM ProductWorkshops pw
                    JOIN Workshops w ON pw.WorkshopId = w.Id
                    WHERE pw.ProductId = @productId", conn);
                cmd.Parameters.AddWithValue("@productId", productId);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        // Время изготовления = сумма времени по всем цехам, целое неотрицательное
        public int CalculateManufacturingTime(int productId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT ISNULL(CEILING(SUM(ManufacturingTime)), 0) FROM ProductWorkshops WHERE ProductId = @productId", conn);
                cmd.Parameters.AddWithValue("@productId", productId);
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public double GetCoefficient(int productTypeId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT Coefficient FROM ProductTypes WHERE Id = @id", conn);
                cmd.Parameters.AddWithValue("@id", productTypeId);
                conn.Open();
                object r = cmd.ExecuteScalar();
                return r == null ? -1 : Convert.ToDouble(r);
            }
        }

        public double GetLossPercent(int materialTypeId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT LossPercent FROM MaterialTypes WHERE Id = @id", conn);
                cmd.Parameters.AddWithValue("@id", materialTypeId);
                conn.Open();
                object r = cmd.ExecuteScalar();
                return r == null ? -1 : Convert.ToDouble(r);
            }
        }
    }
}