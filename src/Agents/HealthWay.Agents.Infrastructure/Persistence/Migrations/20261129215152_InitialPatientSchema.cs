using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HealthWay.Agents.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialPatientSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "patient",
                columns: table => new
                {
                    patient_id = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: false),
                    full_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    birth_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    description = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_patient", x => x.patient_id);
                });

            migrationBuilder.CreateTable(
                name: "health_data",
                columns: table => new
                {
                    health_data_id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_id = table.Column<string>(type: "character varying(9)", nullable: false),
                    measured_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    heart_rate_bpm = table.Column<int>(type: "integer", nullable: false),
                    blood_glucose_mmol_per_l = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    diastolic_mm_hg = table.Column<int>(type: "integer", nullable: false),
                    systolic_mm_hg = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_health_data", x => x.health_data_id);
                    table.ForeignKey(
                        name: "FK_health_data_patient_patient_id",
                        column: x => x.patient_id,
                        principalTable: "patient",
                        principalColumn: "patient_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "complaint",
                columns: table => new
                {
                    complaint_id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_id = table.Column<string>(type: "character varying(9)", nullable: false),
                    health_data_id = table.Column<Guid>(type: "uuid", nullable: false),
                    text = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    recorded_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_complaint", x => x.complaint_id);
                    table.ForeignKey(
                        name: "FK_complaint_health_data_health_data_id",
                        column: x => x.health_data_id,
                        principalTable: "health_data",
                        principalColumn: "health_data_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_complaint_patient_patient_id",
                        column: x => x.patient_id,
                        principalTable: "patient",
                        principalColumn: "patient_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_complaint_health_data_id",
                table: "complaint",
                column: "health_data_id");

            migrationBuilder.CreateIndex(
                name: "IX_complaint_patient_id_recorded_at",
                table: "complaint",
                columns: new[] { "patient_id", "recorded_at" },
                descending: new[] { false, true });

            migrationBuilder.CreateIndex(
                name: "IX_health_data_patient_id_measured_at",
                table: "health_data",
                columns: new[] { "patient_id", "measured_at" },
                descending: new[] { false, true });

            migrationBuilder.CreateIndex(
                name: "IX_patient_birth_name",
                table: "patient",
                column: "birth_name");

            migrationBuilder.CreateIndex(
                name: "IX_patient_full_name",
                table: "patient",
                column: "full_name");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "complaint");

            migrationBuilder.DropTable(
                name: "health_data");

            migrationBuilder.DropTable(
                name: "patient");
        }
    }
}
