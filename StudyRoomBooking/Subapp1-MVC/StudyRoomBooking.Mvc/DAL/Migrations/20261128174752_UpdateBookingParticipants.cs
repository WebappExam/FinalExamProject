using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudyRoomBooking.Mvc.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateBookingParticipants : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BookingParticipant_AspNetUsers_UserId",
                table: "BookingParticipant");

            migrationBuilder.DropForeignKey(
                name: "FK_BookingParticipant_RoomBooking_RoomBookingId",
                table: "BookingParticipant");

            migrationBuilder.DropPrimaryKey(
                name: "PK_BookingParticipant",
                table: "BookingParticipant");

            migrationBuilder.DropColumn(
                name: "NumberOfParticipants",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "BookingParticipants",
                table: "BookingParticipant");

            migrationBuilder.RenameTable(
                name: "BookingParticipant",
                newName: "RoomBookingParticipants");

            migrationBuilder.RenameIndex(
                name: "IX_BookingParticipant_UserId",
                table: "RoomBookingParticipants",
                newName: "IX_RoomBookingParticipants_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_BookingParticipant_RoomBookingId",
                table: "RoomBookingParticipants",
                newName: "IX_RoomBookingParticipants_RoomBookingId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RoomBookingParticipants",
                table: "RoomBookingParticipants",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_RoomBookingParticipants_AspNetUsers_UserId",
                table: "RoomBookingParticipants",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RoomBookingParticipants_RoomBooking_RoomBookingId",
                table: "RoomBookingParticipants",
                column: "RoomBookingId",
                principalTable: "RoomBooking",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RoomBookingParticipants_AspNetUsers_UserId",
                table: "RoomBookingParticipants");

            migrationBuilder.DropForeignKey(
                name: "FK_RoomBookingParticipants_RoomBooking_RoomBookingId",
                table: "RoomBookingParticipants");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RoomBookingParticipants",
                table: "RoomBookingParticipants");

            migrationBuilder.RenameTable(
                name: "RoomBookingParticipants",
                newName: "BookingParticipant");

            migrationBuilder.RenameIndex(
                name: "IX_RoomBookingParticipants_UserId",
                table: "BookingParticipant",
                newName: "IX_BookingParticipant_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_RoomBookingParticipants_RoomBookingId",
                table: "BookingParticipant",
                newName: "IX_BookingParticipant_RoomBookingId");

            migrationBuilder.AddColumn<int>(
                name: "NumberOfParticipants",
                table: "AspNetUsers",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "BookingParticipants",
                table: "BookingParticipant",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_BookingParticipant",
                table: "BookingParticipant",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BookingParticipant_AspNetUsers_UserId",
                table: "BookingParticipant",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_BookingParticipant_RoomBooking_RoomBookingId",
                table: "BookingParticipant",
                column: "RoomBookingId",
                principalTable: "RoomBooking",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
