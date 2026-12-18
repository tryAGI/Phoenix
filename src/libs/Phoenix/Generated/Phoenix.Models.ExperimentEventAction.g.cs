
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum ExperimentEventAction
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
    public static class ExperimentEventActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ExperimentEventAction value)
        {
            return value switch
            {
                ExperimentEventAction.Created => "created",
                ExperimentEventAction.Deleted => "deleted",
                ExperimentEventAction.Updated => "updated",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ExperimentEventAction? ToEnum(string value)
        {
            return value switch
            {
                "created" => ExperimentEventAction.Created,
                "deleted" => ExperimentEventAction.Deleted,
                "updated" => ExperimentEventAction.Updated,
                _ => null,
            };
        }
    }
}