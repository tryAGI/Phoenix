
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum DatasetEventAction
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
    public static class DatasetEventActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DatasetEventAction value)
        {
            return value switch
            {
                DatasetEventAction.Created => "created",
                DatasetEventAction.Deleted => "deleted",
                DatasetEventAction.Updated => "updated",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DatasetEventAction? ToEnum(string value)
        {
            return value switch
            {
                "created" => DatasetEventAction.Created,
                "deleted" => DatasetEventAction.Deleted,
                "updated" => DatasetEventAction.Updated,
                _ => null,
            };
        }
    }
}