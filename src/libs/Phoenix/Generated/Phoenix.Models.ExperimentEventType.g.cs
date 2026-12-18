
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum ExperimentEventType
    {
        /// <summary>
        ///
        /// </summary>
        ExperimentCreated,
        /// <summary>
        ///
        /// </summary>
        ExperimentDeleted,
        /// <summary>
        ///
        /// </summary>
        ExperimentUpdated,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ExperimentEventTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ExperimentEventType value)
        {
            return value switch
            {
                ExperimentEventType.ExperimentCreated => "experiment.created",
                ExperimentEventType.ExperimentDeleted => "experiment.deleted",
                ExperimentEventType.ExperimentUpdated => "experiment.updated",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ExperimentEventType? ToEnum(string value)
        {
            return value switch
            {
                "experiment.created" => ExperimentEventType.ExperimentCreated,
                "experiment.deleted" => ExperimentEventType.ExperimentDeleted,
                "experiment.updated" => ExperimentEventType.ExperimentUpdated,
                _ => null,
            };
        }
    }
}