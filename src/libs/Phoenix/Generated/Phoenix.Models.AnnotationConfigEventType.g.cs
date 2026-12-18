
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum AnnotationConfigEventType
    {
        /// <summary>
        ///
        /// </summary>
        AnnotationConfigCreated,
        /// <summary>
        ///
        /// </summary>
        AnnotationConfigDeleted,
        /// <summary>
        ///
        /// </summary>
        AnnotationConfigUpdated,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AnnotationConfigEventTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AnnotationConfigEventType value)
        {
            return value switch
            {
                AnnotationConfigEventType.AnnotationConfigCreated => "annotation_config.created",
                AnnotationConfigEventType.AnnotationConfigDeleted => "annotation_config.deleted",
                AnnotationConfigEventType.AnnotationConfigUpdated => "annotation_config.updated",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AnnotationConfigEventType? ToEnum(string value)
        {
            return value switch
            {
                "annotation_config.created" => AnnotationConfigEventType.AnnotationConfigCreated,
                "annotation_config.deleted" => AnnotationConfigEventType.AnnotationConfigDeleted,
                "annotation_config.updated" => AnnotationConfigEventType.AnnotationConfigUpdated,
                _ => null,
            };
        }
    }
}