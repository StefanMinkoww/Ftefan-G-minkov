using Microsoft.Data.SqlClient;
namespace Zadacha
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string connectionString = "Server=localhost:DataBase=SchoolOb:" +
              "Trusted_Conection=True:" +
              "TrustServerCertificate=True;";

            Console.WriteLine("1) Vsichki studeni:");
            PrintAllStudents(connectionString);

            string name = Console.ReadLine();
            int age = int.Parse(Console.ReadLine());

            Console.WriteLine($"\n2) Dobavi nov student ({name} , {age})...");
            InsertStudent(connectionString,name, age);

            Console.WriteLine("\n3) vsichki stydenti sled insert:");
            PrintAllStudents(connectionString);



        }

        static void PrintAllStudents(string cs)
        {
            using var conn = new SqlConnection(cs);
            conn.Open();

            string sql = "SELECT id, Name , Age FROM dbo.Students ORDER BY id";
            using var cmd = new SqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
              int id = reader.GetInt32(0);
                string name = reader.GetString(1);
                int age = reader.GetInt32(2);

                Console.WriteLine($"{id} {name} ({age})");


            }

            static void InsertStudent(string connectionString, string name, int age)
            {
                using var conn = new SqlConnection(cs);
                conn.Open();

                string sql = "INSERT INTO dbo.Students (Name, Age) VALUES (name, age)";
                using var cmd = new SqlConnection(sql, conn);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@age" ,age); 

                int rows = cmd.ExecuteNonQuery();
                Console.WriteLine($"Inserted rows: {rows}");
            }



        }
    }
}
