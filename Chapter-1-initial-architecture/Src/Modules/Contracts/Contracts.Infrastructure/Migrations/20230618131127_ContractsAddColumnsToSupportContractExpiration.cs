#nullable disable

namespace EvolutionaryArchitecture.Fitnet.Contracts.Infrastructure.Migrations;

using System;
using System.Diagnostics.CodeAnalysis;
using Microsoft.EntityFrameworkCore.Migrations;

[ExcludeFromCodeCoverage]
public partial class ContractsAddColumnsToSupportContractExpiration : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<TimeSpan>(
            name: "Duration",
            schema: "Contracts",
            table: "Contracts",
            type: "interval",
            nullable: false,
            defaultValue: TimeSpan.Zero);
        migrationBuilder.AddColumn<DateTimeOffset?>(
            name: "ExpiringAt",
            schema: "Contracts",
            table: "Contracts",
            type: "timestamp with time zone",
            nullable: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "Duration", schema: "Contracts", table: "Contracts");
        migrationBuilder.DropColumn(name: "ExpiringAt", schema: "Contracts", table: "Contracts");
    }
}
