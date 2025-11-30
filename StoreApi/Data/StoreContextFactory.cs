using Microsoft.EntityFrameworkCore;

namespace StoreApi.Data
{
    public class StoreContextFactory
    {
        //private const string ConnectionString = "Server=Srv2\\pupils;DataBase=StoreDataBase2;Integrated Security=SSPI;Persist Security Info=False;TrustServerCertificate=True;";
        private const string ConnectionString = "Server=EllaComputer;DataBase=StoreDataBase2;Integrated Security=SSPI;Persist Security Info=False;TrustServerCertificate=True;";

        public static StoreContext CreateContext()
        {
            var optionsBuilder = new DbContextOptionsBuilder<StoreContext>();
            optionsBuilder.UseSqlServer(ConnectionString);
            return new StoreContext(optionsBuilder.Options);
        }
    }
}
