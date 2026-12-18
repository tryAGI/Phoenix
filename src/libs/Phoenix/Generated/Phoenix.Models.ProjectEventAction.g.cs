
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum ProjectEventAction
    {
        /// <summary>
        ///
        /// </summary>
        Created,
        /// <summary>
        ///
        /// </summary>
        Deleted,
        /// <summary>
        ///
        /// </summary>
        Updated,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ProjectEventActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ProjectEventAction value)
        {
            return value switch
            {
                ProjectEventAction.Created => "created",
                ProjectEventAction.Deleted => "deleted",
                ProjectEventAction.Updated => "updated",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ProjectEventAction? ToEnum(string value)
        {
            return value switch
            {
                "created" => ProjectEventAction.Created,
                "deleted" => ProjectEventAction.Deleted,
                "updated" => ProjectEventAction.Updated,
                _ => null,
            };
        }
    }
}