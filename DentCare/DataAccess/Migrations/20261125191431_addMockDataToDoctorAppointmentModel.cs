using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DentCare.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class addMockDataToDoctorAppointmentModel : Migration
    {
        /// <inheritdoc />
        // تاريخ ثابت (لازم الـ Migration تفضل ثابتة ومش بتتغير مع كل تشغيل)
        private static readonly DateTime FirstDay = new(2026, 12, 1);
        private const int DaysCount = 14;

        // DoctorId -> (ساعة البداية، ساعة النهاية، مدة الكشف بالدقايق)
        private static readonly Dictionary<int, (int Start, int End, int SlotMinutes)> Schedules = new()
        {
            [1] = (9, 17, 30),   // Dr. Ahmed Hassan
            [2] = (10, 16, 60),  // Dr. Mona Ali
            [3] = (12, 20, 30),  // Dr. Omar Khaled
            [4] = (8, 14, 45)    // Dr. Sara Mahmoud
        };

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1) مستخدم تجريبي (لازم يتضاف قبل المعاد المحجوز بسبب الـ Foreign Key)
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "FullName", "NationalId" },
                values: new object[] { 1, "Test Patient", "29901011234567" });

            // 2) كل المواعيد
            var rows = BuildAppointmentRows();
            var values = new object[rows.Count, 6];
            for (int i = 0; i < rows.Count; i++)
                for (int j = 0; j < 6; j++)
                    values[i, j] = rows[i][j];

            migrationBuilder.InsertData(
                table: "DoctorAppointments",
                columns: new[] { "Id", "DoctorId", "StartTime", "IsBooked", "BookedAt", "UserId" },
                values: values);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // المواعيد الأول (بسبب الـ Foreign Key) وبعدين المستخدم
            migrationBuilder.Sql("TRUNCATE TABLE DoctorAppointments");

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1);
        }

        private static List<object[]> BuildAppointmentRows()
        {
            var rows = new List<object[]>();
            int id = 1;

            foreach (var (doctorId, s) in Schedules.OrderBy(x => x.Key).Select(x => (x.Key, x.Value)))
            {
                for (int day = 0; day < DaysCount; day++)
                {
                    var date = FirstDay.AddDays(day);
                    if (date.DayOfWeek == DayOfWeek.Friday) continue; // إجازة

                    var slot = date.AddHours(s.Start);
                    var end = date.AddHours(s.End);

                    while (slot.AddMinutes(s.SlotMinutes) <= end)
                    {
                        // أول معاد (Id = 1) محجوز للتجربة
                        bool booked = id == 1;

                        rows.Add(new object[]
                        {
                            id,
                            doctorId,
                            slot,
                            booked,
                            booked ? new DateTime(2026, 11, 25, 12, 0, 0) : null,
                            booked ? 1 : null
                        });

                        id++;
                        slot = slot.AddMinutes(s.SlotMinutes);
                    }
                }
            }

            return rows;
        }
    }
}
