
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum AnnotationConfigEventActorDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        System,
        /// <summary>
        ///
        /// </summary>
        SystemApiKey,
        /// <summary>
        ///
        /// </summary>
        User,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AnnotationConfigEventActorDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AnnotationConfigEventActorDiscriminatorType value)
        {
            return value switch
            {
                AnnotationConfigEventActorDiscriminatorType.System => "system",
                AnnotationConfigEventActorDiscriminatorType.SystemApiKey => "system_api_key",
                AnnotationConfigEventActorDiscriminatorType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AnnotationConfigEventActorDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "system" => AnnotationConfigEventActorDiscriminatorType.System,
                "system_api_key" => AnnotationConfigEventActorDiscriminatorType.SystemApiKey,
                "user" => AnnotationConfigEventActorDiscriminatorType.User,
                _ => null,
            };
        }
    }
}