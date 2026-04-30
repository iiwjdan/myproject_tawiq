using System.Data;
using System.Globalization;
using Dapper;
using ThreatDetectionSimulator.Models;

namespace ThreatDetectionSimulator.Data;

public static class DapperConfig
{
    private static bool _configured;

    public static void Configure()
    {
        if (_configured) return;
        SqlMapper.AddTypeHandler(new DateTimeHandler());
        SqlMapper.AddTypeHandler(new EventTypeHandler());
        _configured = true;
    }

    private sealed class DateTimeHandler : SqlMapper.TypeHandler<DateTime>
    {
        public override void SetValue(IDbDataParameter parameter, DateTime value)
            => parameter.Value = value.ToString("o");

        public override DateTime Parse(object value)
            => DateTime.Parse((string)value, null, DateTimeStyles.RoundtripKind);
    }

    private sealed class EventTypeHandler : SqlMapper.TypeHandler<EventType>
    {
        public override void SetValue(IDbDataParameter parameter, EventType value)
            => parameter.Value = value.ToString();

        public override EventType Parse(object value)
            => Enum.Parse<EventType>((string)value);
    }
}
