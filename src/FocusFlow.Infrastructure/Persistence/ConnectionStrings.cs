using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FocusFlow.Infrastructure.Persistence;

/// <summary>
/// Centralized connection strings for the application.
/// </summary>
public static class ConnectionStrings
{
    // SQLite (local development / mobile testing)
    public const string Sqlite = "Data Source=focusflow.db";

    // Example SQL Server (for cloud/production later)
    public const string SqlServer =
        "Server=(localdb)\\MSSQLLocalDB;Database=FocusFlowDb;Trusted_Connection=True;MultipleActiveResultSets=true";
}
