using System;

namespace RealEstateManagement
{
    public static class DatabaseConfig
    {
        // One central place for your database connection!
        // If your SQL Server name changes, you only need to update it here.
       public static readonly string ConnectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=RealEstateDB;Integrated Security=True";
    }
}
