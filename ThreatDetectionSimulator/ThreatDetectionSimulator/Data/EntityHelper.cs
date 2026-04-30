using ThreatDetectionSimulator.Models;

namespace ThreatDetectionSimulator.Data;

internal static class EntityHelper
{
    private static readonly System.Reflection.PropertyInfo IdProp =
        typeof(BaseEntity).GetProperty("Id")!;

    internal static void SetId(BaseEntity entity, int id)
        => IdProp.SetValue(entity, id);
}
