using Microsoft.EntityFrameworkCore.Migrations;

namespace EfCore.AuditTrail.Migrations;

/// <summary>
/// Helper methods for creating and managing the AuditLogs database table.
/// Use these in your EF Core migrations or call UseAuditTrailMigration() on startup.
/// </summary>
public static class AuditTrailMigrationHelper
{
    /// <summary>
    /// Creates the AuditLogs table with proper indexes for query performance.
    /// Call this from your migration's Up() method.
    /// </summary>
    public static void CreateAuditLogsTable(this MigrationBuilder migrationBuilder)
    {
        ArgumentNullException.ThrowIfNull(migrationBuilder);

        migrationBuilder.CreateTable(
            name: "AuditLogs",
            columns: table => new
            {
                Id = table.Column<Guid>(
                    type: "uniqueidentifier",
                    nullable: false,
                    defaultValueSql: "NEWSEQUENTIALID()"
                ),
                TableName = table.Column<string>(
                    type: "nvarchar(128)",
                    maxLength: 128,
                    nullable: false
                ),
                PrimaryKey = table.Column<string>(
                    type: "nvarchar(512)",
                    maxLength: 512,
                    nullable: true
                ),
                Operation = table.Column<string>(
                    type: "nvarchar(10)",
                    maxLength: 10,
                    nullable: false
                ),
                OldValues = table.Column<string>(type: "nvarchar(max)", nullable: true),
                NewValues = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ChangedColumns = table.Column<string>(type: "nvarchar(max)", nullable: true),
                UserId = table.Column<string>(
                    type: "nvarchar(128)",
                    maxLength: 128,
                    nullable: true
                ),
                UserName = table.Column<string>(
                    type: "nvarchar(256)",
                    maxLength: 256,
                    nullable: true
                ),
                TenantId = table.Column<string>(
                    type: "nvarchar(128)",
                    maxLength: 128,
                    nullable: true
                ),
                IpAddress = table.Column<string>(
                    type: "nvarchar(64)",
                    maxLength: 64,
                    nullable: true
                ),
                Timestamp = table.Column<DateTime>(
                    type: "datetime2",
                    nullable: false,
                    defaultValueSql: "GETUTCDATE()"
                ),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AuditLogs", x => x.Id);
            }
        );

        // Create indexes for common queries
        migrationBuilder.CreateIndex(
            name: "IX_AuditLogs_Table_Timestamp",
            table: "AuditLogs",
            columns: new[] { "TableName", "Timestamp" }
        );

        migrationBuilder.CreateIndex(
            name: "IX_AuditLogs_UserId",
            table: "AuditLogs",
            column: "UserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AuditLogs_Timestamp",
            table: "AuditLogs",
            column: "Timestamp"
        );
    }

    /// <summary>
    /// Drops the AuditLogs table.
    /// Call this from your migration's Down() method.
    /// </summary>
    public static void DropAuditLogsTable(this MigrationBuilder migrationBuilder)
    {
        ArgumentNullException.ThrowIfNull(migrationBuilder);
        migrationBuilder.DropTable(name: "AuditLogs");
    }
}
