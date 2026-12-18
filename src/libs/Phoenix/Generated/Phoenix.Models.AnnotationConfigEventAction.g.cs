
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum AnnotationConfigEventAction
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
    public static class AnnotationConfigEventActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AnnotationConfigEventAction value)
        {
            return value switch
            {
                AnnotationConfigEventAction.Created => "created",
                AnnotationConfigEventAction.Deleted => "deleted",
                AnnotationConfigEventAction.Updated => "updated",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AnnotationConfigEventAction? ToEnum(string value)
        {
            return value switch
            {
                "created" => AnnotationConfigEventAction.Created,
                "deleted" => AnnotationConfigEventAction.Deleted,
                "updated" => AnnotationConfigEventAction.Updated,
                _ => null,
            };
        }
    }
}