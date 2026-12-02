using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Enterprise_Service_Request_Management_System__ESRMS_.Migrations
{
    /// <inheritdoc />
    public partial class CorrectRelationshipMappings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_application_user_departments_DepartmentId1",
                table: "application_user");

            migrationBuilder.DropForeignKey(
                name: "FK_request_comments_service_requests_ServiceRequestId1",
                table: "request_comments");

            migrationBuilder.DropForeignKey(
                name: "FK_request_status_history_service_requests_ServiceRequestId1",
                table: "request_status_history");

            migrationBuilder.DropForeignKey(
                name: "FK_service_requests_application_user_ApplicationUserId",
                table: "service_requests");

            migrationBuilder.DropForeignKey(
                name: "FK_service_requests_application_user_ApplicationUserId1",
                table: "service_requests");

            migrationBuilder.DropForeignKey(
                name: "FK_service_requests_request_categories_RequestCategoryId1",
                table: "service_requests");

            migrationBuilder.DropIndex(
                name: "IX_service_requests_ApplicationUserId",
                table: "service_requests");

            migrationBuilder.DropIndex(
                name: "IX_service_requests_ApplicationUserId1",
                table: "service_requests");

            migrationBuilder.DropIndex(
                name: "IX_service_requests_RequestCategoryId1",
                table: "service_requests");

            migrationBuilder.DropIndex(
                name: "IX_request_status_history_changed_by_id",
                table: "request_status_history");

            migrationBuilder.DropIndex(
                name: "IX_request_status_history_ServiceRequestId1",
                table: "request_status_history");

            migrationBuilder.DropIndex(
                name: "IX_request_comments_ServiceRequestId1",
                table: "request_comments");

            migrationBuilder.DropIndex(
                name: "IX_application_user_DepartmentId1",
                table: "application_user");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "service_requests");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId1",
                table: "service_requests");

            migrationBuilder.DropColumn(
                name: "RequestCategoryId1",
                table: "service_requests");

            migrationBuilder.DropColumn(
                name: "ServiceRequestId1",
                table: "request_status_history");

            migrationBuilder.DropColumn(
                name: "ServiceRequestId1",
                table: "request_comments");

            migrationBuilder.DropColumn(
                name: "DepartmentId1",
                table: "application_user");

            migrationBuilder.AlterColumn<string>(
                name: "reason",
                table: "request_status_history",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "previous_status",
                table: "request_status_history",
                type: "varchar(50)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "boolean",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "new_status",
                table: "request_status_history",
                type: "varchar(50)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "boolean");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ApplicationUserId",
                table: "service_requests",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ApplicationUserId1",
                table: "service_requests",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "RequestCategoryId1",
                table: "service_requests",
                type: "uuid",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "reason",
                table: "request_status_history",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "previous_status",
                table: "request_status_history",
                type: "boolean",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(50)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "new_status",
                table: "request_status_history",
                type: "boolean",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(50)");

            migrationBuilder.AddColumn<Guid>(
                name: "ServiceRequestId1",
                table: "request_status_history",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "ServiceRequestId1",
                table: "request_comments",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "DepartmentId1",
                table: "application_user",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_service_requests_ApplicationUserId",
                table: "service_requests",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_service_requests_ApplicationUserId1",
                table: "service_requests",
                column: "ApplicationUserId1");

            migrationBuilder.CreateIndex(
                name: "IX_service_requests_RequestCategoryId1",
                table: "service_requests",
                column: "RequestCategoryId1");

            migrationBuilder.CreateIndex(
                name: "IX_request_status_history_changed_by_id",
                table: "request_status_history",
                column: "changed_by_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_request_status_history_ServiceRequestId1",
                table: "request_status_history",
                column: "ServiceRequestId1");

            migrationBuilder.CreateIndex(
                name: "IX_request_comments_ServiceRequestId1",
                table: "request_comments",
                column: "ServiceRequestId1");

            migrationBuilder.CreateIndex(
                name: "IX_application_user_DepartmentId1",
                table: "application_user",
                column: "DepartmentId1");

            migrationBuilder.AddForeignKey(
                name: "FK_application_user_departments_DepartmentId1",
                table: "application_user",
                column: "DepartmentId1",
                principalTable: "departments",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_request_comments_service_requests_ServiceRequestId1",
                table: "request_comments",
                column: "ServiceRequestId1",
                principalTable: "service_requests",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_request_status_history_service_requests_ServiceRequestId1",
                table: "request_status_history",
                column: "ServiceRequestId1",
                principalTable: "service_requests",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_service_requests_application_user_ApplicationUserId",
                table: "service_requests",
                column: "ApplicationUserId",
                principalTable: "application_user",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_service_requests_application_user_ApplicationUserId1",
                table: "service_requests",
                column: "ApplicationUserId1",
                principalTable: "application_user",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_service_requests_request_categories_RequestCategoryId1",
                table: "service_requests",
                column: "RequestCategoryId1",
                principalTable: "request_categories",
                principalColumn: "id");
        }
    }
}
