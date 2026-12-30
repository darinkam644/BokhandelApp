using Microsoft.EntityFrameworkCore;

namespace BokhandelApp.Data
{
    public static class DatabaseHelper
    {
        public static BokhandelContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<BokhandelContext>()
                .UseSqlServer(
                    "Server=localhost;Database=Bokhandel;Trusted_Connection=True;TrustServerCertificate=True;")
                .Options;

            return new BokhandelContext(options);
        }
    }
}