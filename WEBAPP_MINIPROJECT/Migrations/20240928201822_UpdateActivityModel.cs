using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WEBAPP_MINIPROJECT.Migrations
{
    /// <inheritdoc />
    public partial class UpdateActivityModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Account",
                table: "Account");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "Account");

            migrationBuilder.RenameColumn(
                name: "Username",
                table: "Account",
                newName: "username");

            migrationBuilder.AddColumn<int>(
                name: "account_id",
                table: "Account",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddColumn<string>(
                name: "profile_img",
                table: "Account",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Account",
                table: "Account",
                column: "account_id");

            migrationBuilder.CreateTable(
                name: "Activity",
                columns: table => new
                {
                    activity_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    account_id = table.Column<int>(type: "int", nullable: false),
                    title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    detail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    activity_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    activity_time = table.Column<TimeSpan>(type: "time", nullable: false),
                    closing_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    closing_time = table.Column<TimeSpan>(type: "time", nullable: true),
                    member_count = table.Column<int>(type: "int", nullable: false),
                    activity_type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    member_joined_count = table.Column<int>(type: "int", nullable: true),
                    status_closing = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Activity", x => x.activity_id);
                    table.ForeignKey(
                        name: "FK_Activity_Account_account_id",
                        column: x => x.account_id,
                        principalTable: "Account",
                        principalColumn: "account_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ChatGroup",
                columns: table => new
                {
                    chatgroup_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    activity_id = table.Column<int>(type: "int", nullable: false),
                    ActivityModelactivity_id = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChatGroup", x => x.chatgroup_id);
                    table.ForeignKey(
                        name: "FK_ChatGroup_Activity_ActivityModelactivity_id",
                        column: x => x.ActivityModelactivity_id,
                        principalTable: "Activity",
                        principalColumn: "activity_id");
                    table.ForeignKey(
                        name: "FK_ChatGroup_Activity_activity_id",
                        column: x => x.activity_id,
                        principalTable: "Activity",
                        principalColumn: "activity_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Comment",
                columns: table => new
                {
                    comment_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    activity_id = table.Column<int>(type: "int", nullable: false),
                    comment_txt = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    create_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    commenter_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Comment", x => x.comment_id);
                    table.ForeignKey(
                        name: "FK_Comment_Account_commenter_id",
                        column: x => x.commenter_id,
                        principalTable: "Account",
                        principalColumn: "account_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Comment_Activity_activity_id",
                        column: x => x.activity_id,
                        principalTable: "Activity",
                        principalColumn: "activity_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "JoinActivity",
                columns: table => new
                {
                    join_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    activity_id = table.Column<int>(type: "int", nullable: false),
                    account_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JoinActivity", x => x.join_id);
                    table.ForeignKey(
                        name: "FK_JoinActivity_Account_account_id",
                        column: x => x.account_id,
                        principalTable: "Account",
                        principalColumn: "account_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_JoinActivity_Activity_activity_id",
                        column: x => x.activity_id,
                        principalTable: "Activity",
                        principalColumn: "activity_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Notification",
                columns: table => new
                {
                    noti_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    noti_type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    message = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    create_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    activity_id = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notification", x => x.noti_id);
                    table.ForeignKey(
                        name: "FK_Notification_Activity_activity_id",
                        column: x => x.activity_id,
                        principalTable: "Activity",
                        principalColumn: "activity_id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "ChatGroupMember",
                columns: table => new
                {
                    chatgroup_id = table.Column<int>(type: "int", nullable: false),
                    account_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChatGroupMember", x => new { x.chatgroup_id, x.account_id });
                    table.ForeignKey(
                        name: "FK_ChatGroupMember_Account_account_id",
                        column: x => x.account_id,
                        principalTable: "Account",
                        principalColumn: "account_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ChatGroupMember_ChatGroup_chatgroup_id",
                        column: x => x.chatgroup_id,
                        principalTable: "ChatGroup",
                        principalColumn: "chatgroup_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ChatMessage",
                columns: table => new
                {
                    message_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    chatgroup_id = table.Column<int>(type: "int", nullable: false),
                    account_id = table.Column<int>(type: "int", nullable: false),
                    message = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    timestamp = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChatMessage", x => x.message_id);
                    table.ForeignKey(
                        name: "FK_ChatMessage_Account_account_id",
                        column: x => x.account_id,
                        principalTable: "Account",
                        principalColumn: "account_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ChatMessage_ChatGroup_chatgroup_id",
                        column: x => x.chatgroup_id,
                        principalTable: "ChatGroup",
                        principalColumn: "chatgroup_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "NotiRecipient",
                columns: table => new
                {
                    noti_recipt_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    noti_id = table.Column<int>(type: "int", nullable: false),
                    account_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NotiRecipient", x => x.noti_recipt_id);
                    table.ForeignKey(
                        name: "FK_NotiRecipient_Account_account_id",
                        column: x => x.account_id,
                        principalTable: "Account",
                        principalColumn: "account_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_NotiRecipient_Notification_noti_id",
                        column: x => x.noti_id,
                        principalTable: "Notification",
                        principalColumn: "noti_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Activity_account_id",
                table: "Activity",
                column: "account_id");

            migrationBuilder.CreateIndex(
                name: "IX_ChatGroup_activity_id",
                table: "ChatGroup",
                column: "activity_id");

            migrationBuilder.CreateIndex(
                name: "IX_ChatGroup_ActivityModelactivity_id",
                table: "ChatGroup",
                column: "ActivityModelactivity_id");

            migrationBuilder.CreateIndex(
                name: "IX_ChatGroupMember_account_id",
                table: "ChatGroupMember",
                column: "account_id");

            migrationBuilder.CreateIndex(
                name: "IX_ChatMessage_account_id",
                table: "ChatMessage",
                column: "account_id");

            migrationBuilder.CreateIndex(
                name: "IX_ChatMessage_chatgroup_id",
                table: "ChatMessage",
                column: "chatgroup_id");

            migrationBuilder.CreateIndex(
                name: "IX_Comment_activity_id",
                table: "Comment",
                column: "activity_id");

            migrationBuilder.CreateIndex(
                name: "IX_Comment_commenter_id",
                table: "Comment",
                column: "commenter_id");

            migrationBuilder.CreateIndex(
                name: "IX_JoinActivity_account_id",
                table: "JoinActivity",
                column: "account_id");

            migrationBuilder.CreateIndex(
                name: "IX_JoinActivity_activity_id",
                table: "JoinActivity",
                column: "activity_id");

            migrationBuilder.CreateIndex(
                name: "IX_Notification_activity_id",
                table: "Notification",
                column: "activity_id");

            migrationBuilder.CreateIndex(
                name: "IX_NotiRecipient_account_id",
                table: "NotiRecipient",
                column: "account_id");

            migrationBuilder.CreateIndex(
                name: "IX_NotiRecipient_noti_id",
                table: "NotiRecipient",
                column: "noti_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ChatGroupMember");

            migrationBuilder.DropTable(
                name: "ChatMessage");

            migrationBuilder.DropTable(
                name: "Comment");

            migrationBuilder.DropTable(
                name: "JoinActivity");

            migrationBuilder.DropTable(
                name: "NotiRecipient");

            migrationBuilder.DropTable(
                name: "ChatGroup");

            migrationBuilder.DropTable(
                name: "Notification");

            migrationBuilder.DropTable(
                name: "Activity");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Account",
                table: "Account");

            migrationBuilder.DropColumn(
                name: "account_id",
                table: "Account");

            migrationBuilder.DropColumn(
                name: "profile_img",
                table: "Account");

            migrationBuilder.RenameColumn(
                name: "username",
                table: "Account",
                newName: "Username");

            migrationBuilder.AddColumn<string>(
                name: "Id",
                table: "Account",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Account",
                table: "Account",
                column: "Id");
        }
    }
}
