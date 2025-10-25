// این فایل در زمان 02:45 روز 14-10-2025 - نسخه 13 تولید شده است.
using Dapper;
using System;
using System.Data;

namespace Attendance.Data.Handlers
{
    public class TimeSpanHandler : SqlMapper.TypeHandler<TimeSpan?>
    {
        public override void SetValue(IDbDataParameter parameter, TimeSpan? value)
        {
            parameter.Value = value?.ToString("c");
        }

        public override TimeSpan? Parse(object value)
        {
            if (value is string timeString && TimeSpan.TryParse(timeString, out var timeSpan))
            {
                return timeSpan;
            }
            return null;
        }
    }
}