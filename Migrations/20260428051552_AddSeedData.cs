using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace OnlineBookMS.Migrations
{
    /// <inheritdoc />
    public partial class AddSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "Author", "CategoryId", "CoverImage", "CreatedAt", "Description", "ISBN", "IsDeleted", "Price", "Stock", "Title" },
                values: new object[,]
                {
                    { 1, "余华", 1, null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "讲述了一个人历经磨难却坚韧活着的故事，是中国当代文学的经典之作。", "9787506365437", false, 45.00m, 30, "活着" },
                    { 2, "刘慈欣", 2, null, new DateTime(2024, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "中国科幻文学的里程碑，讲述地球文明与三体文明之间的恩怨纠葛。", "9787536692930", false, 68.00m, 25, "三体" },
                    { 3, "尤瓦尔·赫拉利", 3, null, new DateTime(2024, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "从认知革命到科学革命，以宏观视角讲述人类的整个历史。", "9787508660752", false, 75.00m, 20, "人类简史" },
                    { 4, "加西亚·马尔克斯", 1, null, new DateTime(2024, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "魔幻现实主义文学的代表作，布恩迪亚家族七代人的传奇故事。", "9787544253994", false, 55.00m, 18, "百年孤独" },
                    { 5, "埃里克·马瑟斯", 2, null, new DateTime(2024, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "最受欢迎的Python入门教程，理论结合项目实战，适合零基础读者。", "9787115428028", false, 89.00m, 40, "Python编程：从入门到实践" },
                    { 6, "司马迁", 3, null, new DateTime(2024, 1, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "中国历史上第一部纪传体通史，被鲁迅誉为'史家之绝唱，无韵之离骚'。", "9787101003048", false, 128.00m, 15, "史记" },
                    { 7, "贡布里希", 4, null, new DateTime(2024, 1, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "世界上最著名的艺术通史，从史前洞窟壁画到现代艺术，深入浅出。", "9787508613642", false, 168.00m, 12, "艺术的故事" },
                    { 8, "圣埃克苏佩里", 1, null, new DateTime(2024, 1, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "一部写给大人看的童话，温柔而深刻，关于爱、责任与生命的意义。", "9787020042494", false, 32.00m, 50, "小王子" },
                    { 9, "伊恩·古德费洛", 2, null, new DateTime(2024, 1, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "深度学习领域的权威教材，涵盖神经网络基础到前沿研究方向。", "9787115461476", false, 168.00m, 22, "深度学习" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 9);
        }
    }
}
