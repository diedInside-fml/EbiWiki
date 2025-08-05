using EbiWiki5.Models.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace EbiWiki5.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //modelBuilder.Entity<Users>().HasData(
            //    //need to hash the password in the future using bcyrpt
            //    new Users { Id = 1, Email = "test@Example.com", Password = "Admin123" }
            // );
        }

        public DbSet<Users> tbl_Users { get; set; }
        public DbSet<Subscription> tbl_Subscription { get; set; }
        public DbSet<Pages> tbl_Pages { get; set; }
        public DbSet<Topic> tbl_Topic { get; set; }
        public DbSet<Category> tbl_Category { get; set; }
        public DbSet<SystemType> tbl_SystemType { get; set; }

        // here
        // Helper for getting SqlConnection
        public SqlConnection GetSqlConnection()
        {
            var conn = Database.GetDbConnection();
            if (conn is not SqlConnection sqlConn)
                throw new InvalidOperationException("Database connection is not a SqlConnection.");

            return sqlConn;
        }

        // Helper for creating stored procedure command
        public async Task<SqlCommand> CreateStoredProcedureCommandAsync(string storedProcedureName)
        {
            var sqlConn = GetSqlConnection();

            if (sqlConn.State != ConnectionState.Open)
                await sqlConn.OpenAsync();

            var cmd = new SqlCommand(storedProcedureName, sqlConn)
            {
                CommandType = CommandType.StoredProcedure
            };

            return cmd;
        }
    }
}
