using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace amazon.dal.Migrations;

[Migration("20261125100000_AddDeliveryStatusToOrders")]
public partial class AddDeliveryStatusToOrders : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(
            "IF COL_LENGTH('Orders', 'DeliveryStatus') IS NULL ALTER TABLE [Orders] ADD [DeliveryStatus] nvarchar(32) NOT NULL CONSTRAINT [DF_Orders_DeliveryStatus] DEFAULT 'Pending';");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "DeliveryStatus",
            table: "Orders");
    }
}
