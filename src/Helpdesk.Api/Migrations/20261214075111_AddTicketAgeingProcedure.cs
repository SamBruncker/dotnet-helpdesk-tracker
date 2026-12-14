using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Helpdesk.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddTicketAgeingProcedure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                CREATE OR ALTER PROCEDURE dbo.usp_GetTicketsByStatusAndAge
                    @Status     NVARCHAR(20) = NULL,   -- optional: NULL means "any open status"
                    @MinAgeDays INT          = 0       -- optional: 0 means "any age"
                AS
                BEGIN
                    SET NOCOUNT ON;

                    SELECT
                        t.Id                AS TicketId,
                        t.Title             AS Title,
                        t.Status            AS Status,
                        t.Priority          AS Priority,
                        r.DisplayName       AS RequesterName,
                        a.DisplayName       AS AssigneeName,   -- NULL when unassigned
                        t.CreatedAt         AS CreatedAt,
                        DATEDIFF(DAY, t.CreatedAt, SYSDATETIMEOFFSET()) AS AgeDays
                    FROM dbo.Tickets AS t
                    INNER JOIN dbo.Users AS r ON r.Id = t.RequesterId
                    LEFT  JOIN dbo.Users AS a ON a.Id = t.AssigneeId
                    WHERE t.Status NOT IN (N'Resolved', N'Unresolved')
                    AND (@Status IS NULL OR t.Status = @Status)
                    AND t.CreatedAt <= DATEADD(DAY, -@MinAgeDays, SYSDATETIMEOFFSET())
                    ORDER BY t.CreatedAt ASC, t.Id ASC;
                END
            """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE dbo.usp_GetTicketsByStatusAndAge");
        }
    }
}
