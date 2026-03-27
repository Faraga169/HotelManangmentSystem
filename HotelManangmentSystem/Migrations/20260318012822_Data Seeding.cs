using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HotelManangmentSystem.Migrations
{
    /// <inheritdoc />
    public partial class DataSeeding : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Guests",
                columns: new[] { "GuestId", "AptSuite", "birth_day", "City", "email_address", "first_name", "gender", "last_name", "NumberGuest", "phone_number", "State", "StreetAddress", "ZipCode" },
                values: new object[,]
                {
                    { 1, "A1", new DateTime(2000, 5, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Cairo", "ahmed@example.com", "Ahmed", "Male", "Hani", 2, "01012345678", "Cairo", "Nasr City", "12345" },
                    { 2, "B2", new DateTime(1998, 8, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Cairo", "sara@example.com", "Sara", "Female", "Ali", 1, "01198765432", "Cairo", "Maadi", "54321" }
                });

            migrationBuilder.InsertData(
                table: "Login",
                columns: new[] { "UserName", "Password", "Role" },
                values: new object[,]
                {
                    { "admin", "123", 1 },
                    { "guest1", "123", 0 }
                });

            migrationBuilder.InsertData(
                table: "Rooms",
                columns: new[] { "RoomId", "IsAvailable", "PricePerNight", "RoomFloor", "RoomNumber", "RoomType" },
                values: new object[,]
                {
                    { 1, false, 500m, "1", "101", "Single" },
                    { 2, false, 800m, "1", "102", "Double" },
                    { 3, false, 1500m, "2", "201", "Suite" }
                });

            migrationBuilder.InsertData(
                table: "Reservations",
                columns: new[] { "ReservationId", "ArrivalTime", "BreakFast", "CheckIn", "Cleaning", "Dinner", "FoodBill", "GuestId", "LeavingTime", "Lunch", "RoomId", "SSurprise", "SupplyStatus", "TotalBill", "Towel" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 3, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, true, true, 1, 300m, 1, new DateTime(2026, 3, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, false, true, 1500m, true },
                    { 2, new DateTime(2026, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, false, true, 1, 200m, 2, new DateTime(2026, 4, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 2, true, false, 2000m, false }
                });

            migrationBuilder.InsertData(
                table: "Payments",
                columns: new[] { "PaymentId", "CardCVC", "CardExpiry", "CardNumber", "CardType", "PaymentType", "ReservationId" },
                values: new object[,]
                {
                    { 1, "123", "12/28", "1234567812345678", "Visa", "Card", 1 },
                    { 2, null, null, null, null, "Cash", 2 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Login",
                keyColumn: "UserName",
                keyValue: "admin");

            migrationBuilder.DeleteData(
                table: "Login",
                keyColumn: "UserName",
                keyValue: "guest1");

            migrationBuilder.DeleteData(
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "RoomId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "ReservationId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "ReservationId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "GuestId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "GuestId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "RoomId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "RoomId",
                keyValue: 2);
        }
    }
}
