using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlockchainDrug.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "BlockchainDrug");

            migrationBuilder.CreateTable(
                name: "Drugs",
                schema: "BlockchainDrug",
                columns: table => new
                {
                    DrugId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DrugName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Drugs", x => x.DrugId);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                schema: "BlockchainDrug",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<int>(type: "int", nullable: false),
                    CompanyName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "DrugBatches",
                schema: "BlockchainDrug",
                columns: table => new
                {
                    BatchId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DrugId = table.Column<int>(type: "int", nullable: false),
                    BatchCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ManufactureDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ManufacturerId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DrugBatches", x => x.BatchId);
                    table.ForeignKey(
                        name: "FK_DrugBatches_Drugs_DrugId",
                        column: x => x.DrugId,
                        principalSchema: "BlockchainDrug",
                        principalTable: "Drugs",
                        principalColumn: "DrugId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DrugBatches_Users_ManufacturerId",
                        column: x => x.ManufacturerId,
                        principalSchema: "BlockchainDrug",
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DrugBatches_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "BlockchainDrug",
                        principalTable: "Users",
                        principalColumn: "UserId");
                });

            migrationBuilder.CreateTable(
                name: "ActivityLogs",
                schema: "BlockchainDrug",
                columns: table => new
                {
                    ActivityId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BatchId = table.Column<int>(type: "int", nullable: false),
                    ActivityType = table.Column<int>(type: "int", nullable: false),
                    PerformedBy = table.Column<int>(type: "int", nullable: false),
                    Location = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Timestamp = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActivityLogs", x => x.ActivityId);
                    table.ForeignKey(
                        name: "FK_ActivityLogs_DrugBatches_BatchId",
                        column: x => x.BatchId,
                        principalSchema: "BlockchainDrug",
                        principalTable: "DrugBatches",
                        principalColumn: "BatchId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ActivityLogs_Users_PerformedBy",
                        column: x => x.PerformedBy,
                        principalSchema: "BlockchainDrug",
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Distributions",
                schema: "BlockchainDrug",
                columns: table => new
                {
                    DistributionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BatchId = table.Column<int>(type: "int", nullable: false),
                    DistributorId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    DispatchDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeliveryDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Distributions", x => x.DistributionId);
                    table.ForeignKey(
                        name: "FK_Distributions_DrugBatches_BatchId",
                        column: x => x.BatchId,
                        principalSchema: "BlockchainDrug",
                        principalTable: "DrugBatches",
                        principalColumn: "BatchId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Distributions_Users_DistributorId",
                        column: x => x.DistributorId,
                        principalSchema: "BlockchainDrug",
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DrugVerifications",
                schema: "BlockchainDrug",
                columns: table => new
                {
                    VerificationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BatchId = table.Column<int>(type: "int", nullable: false),
                    VerifiedBy = table.Column<int>(type: "int", nullable: false),
                    VerificationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsAuthentic = table.Column<bool>(type: "bit", nullable: false),
                    BlockchainHash = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DrugVerifications", x => x.VerificationId);
                    table.ForeignKey(
                        name: "FK_DrugVerifications_DrugBatches_BatchId",
                        column: x => x.BatchId,
                        principalSchema: "BlockchainDrug",
                        principalTable: "DrugBatches",
                        principalColumn: "BatchId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DrugVerifications_Users_VerifiedBy",
                        column: x => x.VerifiedBy,
                        principalSchema: "BlockchainDrug",
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OwnershipTransfers",
                schema: "BlockchainDrug",
                columns: table => new
                {
                    TransferId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BatchId = table.Column<int>(type: "int", nullable: false),
                    FromUserId = table.Column<int>(type: "int", nullable: false),
                    ToUserId = table.Column<int>(type: "int", nullable: false),
                    TransferDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    BlockchainHash = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OwnershipTransfers", x => x.TransferId);
                    table.ForeignKey(
                        name: "FK_OwnershipTransfers_DrugBatches_BatchId",
                        column: x => x.BatchId,
                        principalSchema: "BlockchainDrug",
                        principalTable: "DrugBatches",
                        principalColumn: "BatchId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OwnershipTransfers_Users_FromUserId",
                        column: x => x.FromUserId,
                        principalSchema: "BlockchainDrug",
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OwnershipTransfers_Users_ToUserId",
                        column: x => x.ToUserId,
                        principalSchema: "BlockchainDrug",
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PharmacyInventory",
                schema: "BlockchainDrug",
                columns: table => new
                {
                    InventoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PharmacyId = table.Column<int>(type: "int", nullable: false),
                    BatchId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    ArrivalDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PharmacyInventory", x => x.InventoryId);
                    table.ForeignKey(
                        name: "FK_PharmacyInventory_DrugBatches_BatchId",
                        column: x => x.BatchId,
                        principalSchema: "BlockchainDrug",
                        principalTable: "DrugBatches",
                        principalColumn: "BatchId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PharmacyInventory_Users_PharmacyId",
                        column: x => x.PharmacyId,
                        principalSchema: "BlockchainDrug",
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Sales",
                schema: "BlockchainDrug",
                columns: table => new
                {
                    SaleId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BatchId = table.Column<int>(type: "int", nullable: false),
                    PharmacyId = table.Column<int>(type: "int", nullable: false),
                    PatientId = table.Column<int>(type: "int", nullable: true),
                    SaleDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sales", x => x.SaleId);
                    table.ForeignKey(
                        name: "FK_Sales_DrugBatches_BatchId",
                        column: x => x.BatchId,
                        principalSchema: "BlockchainDrug",
                        principalTable: "DrugBatches",
                        principalColumn: "BatchId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Sales_Users_PharmacyId",
                        column: x => x.PharmacyId,
                        principalSchema: "BlockchainDrug",
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ActivityLogs_BatchId",
                schema: "BlockchainDrug",
                table: "ActivityLogs",
                column: "BatchId");

            migrationBuilder.CreateIndex(
                name: "IX_ActivityLogs_PerformedBy",
                schema: "BlockchainDrug",
                table: "ActivityLogs",
                column: "PerformedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Distributions_BatchId",
                schema: "BlockchainDrug",
                table: "Distributions",
                column: "BatchId");

            migrationBuilder.CreateIndex(
                name: "IX_Distributions_DistributorId",
                schema: "BlockchainDrug",
                table: "Distributions",
                column: "DistributorId");

            migrationBuilder.CreateIndex(
                name: "IX_DrugBatches_DrugId",
                schema: "BlockchainDrug",
                table: "DrugBatches",
                column: "DrugId");

            migrationBuilder.CreateIndex(
                name: "IX_DrugBatches_ManufacturerId",
                schema: "BlockchainDrug",
                table: "DrugBatches",
                column: "ManufacturerId");

            migrationBuilder.CreateIndex(
                name: "IX_DrugBatches_UserId",
                schema: "BlockchainDrug",
                table: "DrugBatches",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_DrugVerifications_BatchId",
                schema: "BlockchainDrug",
                table: "DrugVerifications",
                column: "BatchId");

            migrationBuilder.CreateIndex(
                name: "IX_DrugVerifications_VerifiedBy",
                schema: "BlockchainDrug",
                table: "DrugVerifications",
                column: "VerifiedBy");

            migrationBuilder.CreateIndex(
                name: "IX_OwnershipTransfers_BatchId",
                schema: "BlockchainDrug",
                table: "OwnershipTransfers",
                column: "BatchId");

            migrationBuilder.CreateIndex(
                name: "IX_OwnershipTransfers_FromUserId",
                schema: "BlockchainDrug",
                table: "OwnershipTransfers",
                column: "FromUserId");

            migrationBuilder.CreateIndex(
                name: "IX_OwnershipTransfers_ToUserId",
                schema: "BlockchainDrug",
                table: "OwnershipTransfers",
                column: "ToUserId");

            migrationBuilder.CreateIndex(
                name: "IX_PharmacyInventory_BatchId",
                schema: "BlockchainDrug",
                table: "PharmacyInventory",
                column: "BatchId");

            migrationBuilder.CreateIndex(
                name: "IX_PharmacyInventory_PharmacyId",
                schema: "BlockchainDrug",
                table: "PharmacyInventory",
                column: "PharmacyId");

            migrationBuilder.CreateIndex(
                name: "IX_Sales_BatchId",
                schema: "BlockchainDrug",
                table: "Sales",
                column: "BatchId");

            migrationBuilder.CreateIndex(
                name: "IX_Sales_PharmacyId",
                schema: "BlockchainDrug",
                table: "Sales",
                column: "PharmacyId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ActivityLogs",
                schema: "BlockchainDrug");

            migrationBuilder.DropTable(
                name: "Distributions",
                schema: "BlockchainDrug");

            migrationBuilder.DropTable(
                name: "DrugVerifications",
                schema: "BlockchainDrug");

            migrationBuilder.DropTable(
                name: "OwnershipTransfers",
                schema: "BlockchainDrug");

            migrationBuilder.DropTable(
                name: "PharmacyInventory",
                schema: "BlockchainDrug");

            migrationBuilder.DropTable(
                name: "Sales",
                schema: "BlockchainDrug");

            migrationBuilder.DropTable(
                name: "DrugBatches",
                schema: "BlockchainDrug");

            migrationBuilder.DropTable(
                name: "Drugs",
                schema: "BlockchainDrug");

            migrationBuilder.DropTable(
                name: "Users",
                schema: "BlockchainDrug");
        }
    }
}
