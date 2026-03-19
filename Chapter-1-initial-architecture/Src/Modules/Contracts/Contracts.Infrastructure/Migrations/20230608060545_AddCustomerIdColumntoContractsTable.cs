#nullable disable

namespace EvolutionaryArchitecture.Fitnet.Contracts.Infrastructure.Migrations;

using System;
using System.Diagnostics.CodeAnalysis;
using Microsoft.EntityFrameworkCore.Migrations;

[ExcludeFromCodeCoverage]
public partial class AddCustomerIdColumntoContractsTable : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) =>
        migrationBuilder.AddColumn<Guid>(
            name: "CustomerId",
            schema: "Contracts",
            table: "Contracts",
            type: "uuid",
            nullable: false,
            defaultValue: Guid.Empty);

    protected override void Down(MigrationBuilder migrationBuilder) =>
        migrationBuilder.DropColumn(name: "CustomerId", schema: "Contracts", table: "Contracts");
}
