using System.Data;
using System.Data.Entity;

namespace DevJr.Infrastruture
{
    public class DevJrTransaction
    {
        private DevJrTransaction()
        {
        }

        public static DbContextTransaction CreateDbContextTransaction(DevJrContext dbContext)
        {
            return dbContext.Database.BeginTransaction(IsolationLevel.ReadUncommitted);
        }
    }
}
