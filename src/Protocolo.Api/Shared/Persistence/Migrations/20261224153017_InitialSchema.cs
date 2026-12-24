using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Protocolo.Api.Shared.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "document_types",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    lead_time_days = table.Column<int>(type: "integer", nullable: false),
                    day_count_mode = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_document_types", x => x.id);
                    table.CheckConstraint("ck_document_types_day_count_mode", "day_count_mode IN ('BusinessDays', 'CalendarDays')");
                    table.CheckConstraint("ck_document_types_lead_time_days", "lead_time_days >= 0");
                });

            migrationBuilder.CreateTable(
                name: "roles",
                columns: table => new
                {
                    id = table.Column<short>(type: "smallint", nullable: false),
                    name = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_roles", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "segments",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:IdentitySequenceOptions", "'100', '1', '', '', 'False', '1'")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    requires_supervision = table.Column<bool>(type: "boolean", nullable: false),
                    sort_order = table.Column<int>(type: "integer", nullable: false),
                    legacy_code = table.Column<int>(type: "integer", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_segments", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "subjects",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_subjects", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "units",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:IdentitySequenceOptions", "'100', '1', '', '', 'False', '1'")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    abbreviation = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    legacy_code = table.Column<int>(type: "integer", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_units", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    email = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: false),
                    sso_identifier = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    legacy_id = table.Column<int>(type: "integer", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_users", x => x.id);
                    table.CheckConstraint("ck_users_email_lowercase", "email = lower(email)");
                });

            migrationBuilder.CreateTable(
                name: "grades",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    segment_id = table.Column<int>(type: "integer", nullable: false),
                    name = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    requires_supervision = table.Column<bool>(type: "boolean", nullable: true),
                    sort_order = table.Column<int>(type: "integer", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_grades", x => x.id);
                    table.ForeignKey(
                        name: "fk_grades_segments_segment_id",
                        column: x => x.segment_id,
                        principalTable: "segments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "holidays",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    date = table.Column<DateOnly>(type: "date", nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    unit_id = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_holidays", x => x.id);
                    table.ForeignKey(
                        name: "fk_holidays_units_unit_id",
                        column: x => x.unit_id,
                        principalTable: "units",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "user_roles",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    user_id = table.Column<int>(type: "integer", nullable: false),
                    role_id = table.Column<short>(type: "smallint", nullable: false),
                    unit_id = table.Column<int>(type: "integer", nullable: true),
                    segment_id = table.Column<int>(type: "integer", nullable: true),
                    subject_id = table.Column<int>(type: "integer", nullable: true),
                    job_title = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_user_roles", x => x.id);
                    table.ForeignKey(
                        name: "fk_user_roles_roles_role_id",
                        column: x => x.role_id,
                        principalTable: "roles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_user_roles_segments_segment_id",
                        column: x => x.segment_id,
                        principalTable: "segments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_user_roles_subjects_subject_id",
                        column: x => x.subject_id,
                        principalTable: "subjects",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_user_roles_units_unit_id",
                        column: x => x.unit_id,
                        principalTable: "units",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_user_roles_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "document_requests",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    document_type_id = table.Column<int>(type: "integer", nullable: false),
                    unit_id = table.Column<int>(type: "integer", nullable: false),
                    segment_id = table.Column<int>(type: "integer", nullable: false),
                    grade_id = table.Column<int>(type: "integer", nullable: true),
                    subject_id = table.Column<int>(type: "integer", nullable: true),
                    requester_id = table.Column<int>(type: "integer", nullable: false),
                    supervisor_id = table.Column<int>(type: "integer", nullable: true),
                    assistant_id = table.Column<int>(type: "integer", nullable: true),
                    reviewer_id = table.Column<int>(type: "integer", nullable: true),
                    formatter_id = table.Column<int>(type: "integer", nullable: true),
                    mode = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    source_request_id = table.Column<long>(type: "bigint", nullable: true),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, defaultValue: "Pending"),
                    should_print = table.Column<bool>(type: "boolean", nullable: false),
                    copy_count = table.Column<int>(type: "integer", nullable: true),
                    shift = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    class_group = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: true),
                    notes = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    requested_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    application_date = table.Column<DateOnly>(type: "date", nullable: false),
                    minimum_application_date = table.Column<DateOnly>(type: "date", nullable: false),
                    delivered_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    review_already_formatted = table.Column<bool>(type: "boolean", nullable: true),
                    review_included_copydesk = table.Column<bool>(type: "boolean", nullable: true),
                    legacy_id = table.Column<int>(type: "integer", nullable: true),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_document_requests", x => x.id);
                    table.CheckConstraint("ck_document_requests_copy_count", "copy_count > 0");
                    table.CheckConstraint("ck_document_requests_mode", "mode IN ('Full', 'PrintOnly')");
                    table.CheckConstraint("ck_document_requests_status", "status IN ('Pending', 'InReview', 'Reviewed', 'InVerification', 'Verified', 'AwaitingResubmission', 'InRelease', 'Released', 'InFormatting', 'Formatted', 'AwaitingPublication', 'Published', 'Printed')");
                    table.ForeignKey(
                        name: "fk_document_requests_document_requests_source_request_id",
                        column: x => x.source_request_id,
                        principalTable: "document_requests",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_document_requests_document_types_document_type_id",
                        column: x => x.document_type_id,
                        principalTable: "document_types",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_document_requests_grades_grade_id",
                        column: x => x.grade_id,
                        principalTable: "grades",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_document_requests_segments_segment_id",
                        column: x => x.segment_id,
                        principalTable: "segments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_document_requests_subjects_subject_id",
                        column: x => x.subject_id,
                        principalTable: "subjects",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_document_requests_units_unit_id",
                        column: x => x.unit_id,
                        principalTable: "units",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_document_requests_users_assistant_id",
                        column: x => x.assistant_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_document_requests_users_formatter_id",
                        column: x => x.formatter_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_document_requests_users_requester_id",
                        column: x => x.requester_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_document_requests_users_reviewer_id",
                        column: x => x.reviewer_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_document_requests_users_supervisor_id",
                        column: x => x.supervisor_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "file_versions",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    document_request_id = table.Column<long>(type: "bigint", nullable: false),
                    number = table.Column<int>(type: "integer", nullable: false),
                    type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    storage_key = table.Column<string>(type: "character varying(400)", maxLength: 400, nullable: false),
                    original_name = table.Column<string>(type: "character varying(260)", maxLength: 260, nullable: false),
                    content_type = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    size_in_bytes = table.Column<long>(type: "bigint", nullable: false),
                    uploaded_by_id = table.Column<int>(type: "integer", nullable: false),
                    uploaded_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_file_versions", x => x.id);
                    table.CheckConstraint("ck_file_versions_number", "number >= 1");
                    table.CheckConstraint("ck_file_versions_size_in_bytes", "size_in_bytes >= 0");
                    table.CheckConstraint("ck_file_versions_type", "type IN ('Original', 'Reviewed', 'Verified', 'Final', 'Formatted', 'Resubmission')");
                    table.ForeignKey(
                        name: "fk_file_versions_document_requests_document_request_id",
                        column: x => x.document_request_id,
                        principalTable: "document_requests",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_file_versions_users_uploaded_by_id",
                        column: x => x.uploaded_by_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "status_changes",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    document_request_id = table.Column<long>(type: "bigint", nullable: false),
                    previous_status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    new_status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    user_id = table.Column<int>(type: "integer", nullable: false),
                    occurred_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    reason = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_status_changes", x => x.id);
                    table.CheckConstraint("ck_status_changes_new_status", "new_status IN ('Pending', 'InReview', 'Reviewed', 'InVerification', 'Verified', 'AwaitingResubmission', 'InRelease', 'Released', 'InFormatting', 'Formatted', 'AwaitingPublication', 'Published', 'Printed')");
                    table.CheckConstraint("ck_status_changes_previous_status", "previous_status IN ('Pending', 'InReview', 'Reviewed', 'InVerification', 'Verified', 'AwaitingResubmission', 'InRelease', 'Released', 'InFormatting', 'Formatted', 'AwaitingPublication', 'Published', 'Printed')");
                    table.ForeignKey(
                        name: "fk_status_changes_document_requests_document_request_id",
                        column: x => x.document_request_id,
                        principalTable: "document_requests",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_status_changes_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "roles",
                columns: new[] { "id", "name" },
                values: new object[,]
                {
                    { (short)1, "Administrador" },
                    { (short)2, "Solicitante" },
                    { (short)3, "Supervisor" },
                    { (short)4, "Assistente" },
                    { (short)5, "Revisor" },
                    { (short)6, "Formatador" },
                    { (short)7, "Impressão" },
                    { (short)8, "Analista" }
                });

            migrationBuilder.InsertData(
                table: "segments",
                columns: new[] { "id", "is_active", "legacy_code", "name", "requires_supervision", "sort_order" },
                values: new object[,]
                {
                    { 1, true, 1, "Infantil", true, 1 },
                    { 2, true, 2, "Fundamental 1", true, 2 },
                    { 3, true, 3, "Fundamental 2", false, 3 },
                    { 4, true, 4, "Médio", false, 4 },
                    { 5, true, 5, "Integral", false, 5 },
                    { 6, true, 0, "Administrativo", false, 6 }
                });

            migrationBuilder.InsertData(
                table: "units",
                columns: new[] { "id", "abbreviation", "is_active", "legacy_code", "name" },
                values: new object[,]
                {
                    { 1, "BH", true, 2, "Belo Horizonte" },
                    { 2, "CT", true, 3, "Contagem" },
                    { 3, "NL", true, 13, "Nova Lima" },
                    { 4, "GZ", true, 15, "GZ" }
                });

            migrationBuilder.CreateIndex(
                name: "ix_document_requests_application_date",
                table: "document_requests",
                column: "application_date");

            migrationBuilder.CreateIndex(
                name: "ix_document_requests_assistant_id",
                table: "document_requests",
                column: "assistant_id");

            migrationBuilder.CreateIndex(
                name: "ix_document_requests_document_type_id",
                table: "document_requests",
                column: "document_type_id");

            migrationBuilder.CreateIndex(
                name: "ix_document_requests_formatter_id",
                table: "document_requests",
                column: "formatter_id");

            migrationBuilder.CreateIndex(
                name: "ix_document_requests_grade_id",
                table: "document_requests",
                column: "grade_id");

            migrationBuilder.CreateIndex(
                name: "ix_document_requests_legacy_id",
                table: "document_requests",
                column: "legacy_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_document_requests_requested_at",
                table: "document_requests",
                column: "requested_at");

            migrationBuilder.CreateIndex(
                name: "ix_document_requests_requester_id",
                table: "document_requests",
                column: "requester_id");

            migrationBuilder.CreateIndex(
                name: "ix_document_requests_reviewer_id",
                table: "document_requests",
                column: "reviewer_id");

            migrationBuilder.CreateIndex(
                name: "ix_document_requests_segment_id",
                table: "document_requests",
                column: "segment_id");

            migrationBuilder.CreateIndex(
                name: "ix_document_requests_source_request_id",
                table: "document_requests",
                column: "source_request_id");

            migrationBuilder.CreateIndex(
                name: "ix_document_requests_status_unit_id",
                table: "document_requests",
                columns: new[] { "status", "unit_id" });

            migrationBuilder.CreateIndex(
                name: "ix_document_requests_subject_id",
                table: "document_requests",
                column: "subject_id");

            migrationBuilder.CreateIndex(
                name: "ix_document_requests_supervisor_id",
                table: "document_requests",
                column: "supervisor_id");

            migrationBuilder.CreateIndex(
                name: "ix_document_requests_unit_id",
                table: "document_requests",
                column: "unit_id");

            migrationBuilder.CreateIndex(
                name: "ix_document_types_name",
                table: "document_types",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_file_versions_document_request_id_number",
                table: "file_versions",
                columns: new[] { "document_request_id", "number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_file_versions_storage_key",
                table: "file_versions",
                column: "storage_key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_file_versions_uploaded_by_id",
                table: "file_versions",
                column: "uploaded_by_id");

            migrationBuilder.CreateIndex(
                name: "ix_grades_segment_id_name",
                table: "grades",
                columns: new[] { "segment_id", "name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_holidays_date_unit_id",
                table: "holidays",
                columns: new[] { "date", "unit_id" },
                unique: true)
                .Annotation("Npgsql:NullsDistinct", false);

            migrationBuilder.CreateIndex(
                name: "ix_holidays_unit_id",
                table: "holidays",
                column: "unit_id");

            migrationBuilder.CreateIndex(
                name: "ix_roles_name",
                table: "roles",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_segments_legacy_code",
                table: "segments",
                column: "legacy_code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_segments_name",
                table: "segments",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_status_changes_document_request_id_occurred_at",
                table: "status_changes",
                columns: new[] { "document_request_id", "occurred_at" });

            migrationBuilder.CreateIndex(
                name: "ix_status_changes_new_status_occurred_at",
                table: "status_changes",
                columns: new[] { "new_status", "occurred_at" });

            migrationBuilder.CreateIndex(
                name: "ix_status_changes_user_id",
                table: "status_changes",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ix_subjects_name",
                table: "subjects",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_units_abbreviation",
                table: "units",
                column: "abbreviation",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_units_legacy_code",
                table: "units",
                column: "legacy_code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_user_roles_role_id",
                table: "user_roles",
                column: "role_id");

            migrationBuilder.CreateIndex(
                name: "ix_user_roles_segment_id",
                table: "user_roles",
                column: "segment_id");

            migrationBuilder.CreateIndex(
                name: "ix_user_roles_subject_id",
                table: "user_roles",
                column: "subject_id");

            migrationBuilder.CreateIndex(
                name: "ix_user_roles_unit_id",
                table: "user_roles",
                column: "unit_id");

            migrationBuilder.CreateIndex(
                name: "ix_user_roles_user_id_role_id_unit_id_segment_id_subject_id",
                table: "user_roles",
                columns: new[] { "user_id", "role_id", "unit_id", "segment_id", "subject_id" },
                unique: true)
                .Annotation("Npgsql:NullsDistinct", false);

            migrationBuilder.CreateIndex(
                name: "ix_users_email",
                table: "users",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_users_legacy_id",
                table: "users",
                column: "legacy_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_users_sso_identifier",
                table: "users",
                column: "sso_identifier",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "file_versions");

            migrationBuilder.DropTable(
                name: "holidays");

            migrationBuilder.DropTable(
                name: "status_changes");

            migrationBuilder.DropTable(
                name: "user_roles");

            migrationBuilder.DropTable(
                name: "document_requests");

            migrationBuilder.DropTable(
                name: "roles");

            migrationBuilder.DropTable(
                name: "document_types");

            migrationBuilder.DropTable(
                name: "grades");

            migrationBuilder.DropTable(
                name: "subjects");

            migrationBuilder.DropTable(
                name: "units");

            migrationBuilder.DropTable(
                name: "users");

            migrationBuilder.DropTable(
                name: "segments");
        }
    }
}
