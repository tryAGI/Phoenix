
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum DatasetEventType
    {
        /// <summary>
        ///
        /// </summary>
        DatasetCreated,
        /// <summary>
        ///
        /// </summary>
        DatasetDeleted,
        /// <summary>
        ///
        /// </summary>
        DatasetUpdated,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DatasetEventTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DatasetEventType value)
        {
            return value switch
            {
                DatasetEventType.DatasetCreated => "dataset.created",
                DatasetEventType.DatasetDeleted => "dataset.deleted",
                DatasetEventType.DatasetUpdated => "dataset.updated",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DatasetEventType? ToEnum(string value)
        {
            return value switch
            {
                "dataset.created" => DatasetEventType.DatasetCreated,
                "dataset.deleted" => DatasetEventType.DatasetDeleted,
                "dataset.updated" => DatasetEventType.DatasetUpdated,
                _ => null,
            };
        }
    }
}