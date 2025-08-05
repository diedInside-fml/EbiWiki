using EbiWiki5.Data;
using EbiWiki5.Models.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace EbiWiki5.Services
{
    public class SubscriptionService : ISubscriptionService
    {
        private readonly IDbContextFactory<AppDbContext> _contextFactory;

        public SubscriptionService(IDbContextFactory<AppDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<bool> AddSubscription(string email)
        {
            using var context = _contextFactory.CreateDbContext();

            // Check if email already exists
            bool exists = await context.tbl_Subscription.AnyAsync(s => s.email == email);
            if (exists)
            {
                return false; // Do not insert if email exists
            }

            // Prepare stored procedure parameters
            //the current stored procedure allows both new and edit
            var idParam = new SqlParameter("@SubscriptionID", DBNull.Value); // No ID, new entry
            var emailParam = new SqlParameter("@Email", email);
            var isActiveParam = new SqlParameter("@IsActive", true);
            var newParam = new SqlParameter("@new", true);

            var newIdParam = new SqlParameter
            {
                ParameterName = "@new_id",
                SqlDbType = System.Data.SqlDbType.Char,
                Size = 15,
                Direction = System.Data.ParameterDirection.Output
            };

            var rowChanges = await context.Database.ExecuteSqlRawAsync(
                "EXEC usp_Subscription_save @SubscriptionID, @Email, @IsActive, @new_id OUTPUT, @new",
                idParam, emailParam, isActiveParam, newIdParam, newParam
            );

            //return true when success
            return rowChanges > 0;
        }

        public async Task<List<Subscription>> GetSubscriptions(int pageIndex, int pageSize, string searchTerm)
        {
            using var context = _contextFactory.CreateDbContext();

            var subscriptions = await context.tbl_Subscription
                .FromSqlRaw("EXEC usp_GetSubscriptions @p0, @p1, @p2", pageIndex, pageSize, searchTerm ?? (object)DBNull.Value)
                .ToListAsync();

            return subscriptions;
        }

        public async Task<int> GetTotalSubscriptions(string searchTerm)
        {
            using var context = _contextFactory.CreateDbContext();

            var searchTermParam = new SqlParameter("@SearchTerm", searchTerm ?? string.Empty);

            var totalParam = new SqlParameter
            {
                ParameterName = "@Total",
                SqlDbType = System.Data.SqlDbType.Int,
                Direction = System.Data.ParameterDirection.Output
            };

            await context.Database.ExecuteSqlRawAsync(
                "EXEC usp_Subscription_CountByEmailSearch @SearchTerm, @Total OUTPUT",
                searchTermParam, totalParam
            );

            return (int)totalParam.Value;
        }

        public async Task<bool> SwitchSubscriptionState(string id)
        {
            using var context = _contextFactory.CreateDbContext();

            var idParam = new SqlParameter("@SubscriptionID", id);

            var successParam = new SqlParameter
            {
                ParameterName = "@Success",
                SqlDbType = System.Data.SqlDbType.Bit,
                Direction = System.Data.ParameterDirection.Output
            };

            await context.Database.ExecuteSqlRawAsync(
                "EXEC usp_Subscription_SwitchState @SubscriptionID, @Success OUTPUT",
                idParam, successParam
            );

            return (bool)successParam.Value;
        }

        public async Task<List<Subscription>> GetActiveSubscribers()
        {
            using var context = _contextFactory.CreateDbContext();

            return await context.tbl_Subscription
                .FromSqlRaw("EXEC usp_Subscription_GetActive")
                .ToListAsync();
        }
    }
}
