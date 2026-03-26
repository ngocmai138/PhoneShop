using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PhoneShop.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddSalesEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RetailTransactions",
                schema: "dbo",
                columns: table => new
                {
                    TransactionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TransactionNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CustomerName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CustomerPhone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Subtotal = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    Discount = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    Tax = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    Total = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    AmountPaid = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    Change = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    PaymentMethod = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RetailTransactions", x => x.TransactionId);
                });

            migrationBuilder.CreateTable(
                name: "WholesaleOrders",
                schema: "dbo",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CustomerName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CustomerAddress = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CustomerPhone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Subtotal = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    Discount = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    Total = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WholesaleOrders", x => x.OrderId);
                });

            migrationBuilder.CreateTable(
                name: "WholesalePriceTiers",
                schema: "dbo",
                columns: table => new
                {
                    TierId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    MinQuantity = table.Column<int>(type: "int", nullable: false),
                    MaxQuantity = table.Column<int>(type: "int", nullable: true),
                    DiscountPercent = table.Column<decimal>(type: "decimal(5,4)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WholesalePriceTiers", x => x.TierId);
                    table.ForeignKey(
                        name: "FK_WholesalePriceTiers_Products_ProductId",
                        column: x => x.ProductId,
                        principalSchema: "dbo",
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RetailTransactionItems",
                schema: "dbo",
                columns: table => new
                {
                    ItemId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TransactionId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    Discount = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    Total = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    ImeiId = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RetailTransactionItems", x => x.ItemId);
                    table.ForeignKey(
                        name: "FK_RetailTransactionItems_Imeis_ImeiId",
                        column: x => x.ImeiId,
                        principalSchema: "dbo",
                        principalTable: "Imeis",
                        principalColumn: "ImeiId",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_RetailTransactionItems_Products_ProductId",
                        column: x => x.ProductId,
                        principalSchema: "dbo",
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RetailTransactionItems_RetailTransactions_TransactionId",
                        column: x => x.TransactionId,
                        principalSchema: "dbo",
                        principalTable: "RetailTransactions",
                        principalColumn: "TransactionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ReturnRequests",
                schema: "dbo",
                columns: table => new
                {
                    ReturnId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReturnNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    RetailTransactionId = table.Column<int>(type: "int", nullable: true),
                    WholesaleOrderId = table.Column<int>(type: "int", nullable: true),
                    CustomerName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CustomerPhone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Reason = table.Column<int>(type: "int", nullable: false),
                    ReasonDescription = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    RefundAmount = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    RefundMethod = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ProcessedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProcessedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReturnRequests", x => x.ReturnId);
                    table.ForeignKey(
                        name: "FK_ReturnRequests_RetailTransactions_RetailTransactionId",
                        column: x => x.RetailTransactionId,
                        principalSchema: "dbo",
                        principalTable: "RetailTransactions",
                        principalColumn: "TransactionId",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_ReturnRequests_WholesaleOrders_WholesaleOrderId",
                        column: x => x.WholesaleOrderId,
                        principalSchema: "dbo",
                        principalTable: "WholesaleOrders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "WholesaleOrderItems",
                schema: "dbo",
                columns: table => new
                {
                    ItemId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    Discount = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    Total = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WholesaleOrderItems", x => x.ItemId);
                    table.ForeignKey(
                        name: "FK_WholesaleOrderItems_Products_ProductId",
                        column: x => x.ProductId,
                        principalSchema: "dbo",
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WholesaleOrderItems_WholesaleOrders_OrderId",
                        column: x => x.OrderId,
                        principalSchema: "dbo",
                        principalTable: "WholesaleOrders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ReturnItems",
                schema: "dbo",
                columns: table => new
                {
                    ItemId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReturnId = table.Column<int>(type: "int", nullable: false),
                    RetailTransactionItemId = table.Column<int>(type: "int", nullable: true),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    Total = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    ImeiId = table.Column<int>(type: "int", nullable: true),
                    Condition = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReturnItems", x => x.ItemId);
                    table.ForeignKey(
                        name: "FK_ReturnItems_Imeis_ImeiId",
                        column: x => x.ImeiId,
                        principalSchema: "dbo",
                        principalTable: "Imeis",
                        principalColumn: "ImeiId",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_ReturnItems_Products_ProductId",
                        column: x => x.ProductId,
                        principalSchema: "dbo",
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReturnItems_RetailTransactionItems_RetailTransactionItemId",
                        column: x => x.RetailTransactionItemId,
                        principalSchema: "dbo",
                        principalTable: "RetailTransactionItems",
                        principalColumn: "ItemId");
                    table.ForeignKey(
                        name: "FK_ReturnItems_ReturnRequests_ReturnId",
                        column: x => x.ReturnId,
                        principalSchema: "dbo",
                        principalTable: "ReturnRequests",
                        principalColumn: "ReturnId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RetailTransactionItems_ImeiId",
                schema: "dbo",
                table: "RetailTransactionItems",
                column: "ImeiId");

            migrationBuilder.CreateIndex(
                name: "IX_RetailTransactionItems_ProductId",
                schema: "dbo",
                table: "RetailTransactionItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_RetailTransactionItems_TransactionId",
                schema: "dbo",
                table: "RetailTransactionItems",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_RetailTransactions_TransactionNumber",
                schema: "dbo",
                table: "RetailTransactions",
                column: "TransactionNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReturnItems_ImeiId",
                schema: "dbo",
                table: "ReturnItems",
                column: "ImeiId");

            migrationBuilder.CreateIndex(
                name: "IX_ReturnItems_ProductId",
                schema: "dbo",
                table: "ReturnItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_ReturnItems_RetailTransactionItemId",
                schema: "dbo",
                table: "ReturnItems",
                column: "RetailTransactionItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ReturnItems_ReturnId",
                schema: "dbo",
                table: "ReturnItems",
                column: "ReturnId");

            migrationBuilder.CreateIndex(
                name: "IX_ReturnRequests_RetailTransactionId",
                schema: "dbo",
                table: "ReturnRequests",
                column: "RetailTransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_ReturnRequests_ReturnNumber",
                schema: "dbo",
                table: "ReturnRequests",
                column: "ReturnNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReturnRequests_WholesaleOrderId",
                schema: "dbo",
                table: "ReturnRequests",
                column: "WholesaleOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_WholesaleOrderItems_OrderId",
                schema: "dbo",
                table: "WholesaleOrderItems",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_WholesaleOrderItems_ProductId",
                schema: "dbo",
                table: "WholesaleOrderItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_WholesaleOrders_OrderNumber",
                schema: "dbo",
                table: "WholesaleOrders",
                column: "OrderNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WholesalePriceTiers_ProductId_MinQuantity",
                schema: "dbo",
                table: "WholesalePriceTiers",
                columns: new[] { "ProductId", "MinQuantity" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ReturnItems",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "WholesaleOrderItems",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "WholesalePriceTiers",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "RetailTransactionItems",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "ReturnRequests",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "RetailTransactions",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "WholesaleOrders",
                schema: "dbo");
        }
    }
}
