using Microsoft.EntityFrameworkCore;
using StoreApi.Models;

namespace StoreApi.Data
{
    public class StoreContext:DbContext
    {
        public StoreContext(DbContextOptions<StoreContext> options) : base(options)
        {
        }
        //יצירת טבלאות
        public DbSet<Product> product => Set<Product>();
        public DbSet<Category> categories => Set<Category>();

    }
}
