using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Electro.Infrastructure.Extensions
{
    public static class DbUpdateExceptionExtensions
    {
        public static bool ViolaUnicita(this DbUpdateException ex) =>
            ex.InnerException is SqlException { Number: 2601 or 2627 };

        public static bool ViolaRiferimento(this DbUpdateException ex) =>
            ex.InnerException is SqlException { Number: 547 };
    }
}
