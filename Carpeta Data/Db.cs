using System.Data.SqlClient;

namespace Final_Inventario.Data
{
    public static class Db
    {
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(@"Server=(localdb)\MSSQLLocalDB;Database=ProyectoFinalDB2;Integrated Security=True;");
        }
    }
}
