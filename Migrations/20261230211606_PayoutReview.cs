using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SkyReferral.Migrations
{
    /// <inheritdoc />
    public partial class PayoutReview : Migration
    {
        // One statement per direction: a restart between two ALTERs would leave the
        // table without a constraint and the migration unrecorded, so every retry fails.
        // It also keeps the wider constraint if Down meets PayoutReview rows.

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder) =>
            ReplaceKindConstraint(migrationBuilder, 7);

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder) =>
            ReplaceKindConstraint(migrationBuilder, 6);

        private static void ReplaceKindConstraint(MigrationBuilder migrationBuilder, int highestKind) =>
            migrationBuilder.Sql(
                "ALTER TABLE `RewardLedger` DROP CONSTRAINT `CK_RewardLedger_Kind`, "
                + $"ADD CONSTRAINT `CK_RewardLedger_Kind` CHECK (`Kind` BETWEEN 1 AND {highestKind});");
    }
}
