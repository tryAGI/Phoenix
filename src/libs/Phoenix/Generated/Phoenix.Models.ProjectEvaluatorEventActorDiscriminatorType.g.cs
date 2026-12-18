
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum ProjectEvaluatorEventActorDiscriminatorType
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
    public static class ProjectEvaluatorEventActorDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ProjectEvaluatorEventActorDiscriminatorType value)
        {
            return value switch
            {
                ProjectEvaluatorEventActorDiscriminatorType.System => "system",
                ProjectEvaluatorEventActorDiscriminatorType.SystemApiKey => "system_api_key",
                ProjectEvaluatorEventActorDiscriminatorType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ProjectEvaluatorEventActorDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "system" => ProjectEvaluatorEventActorDiscriminatorType.System,
                "system_api_key" => ProjectEvaluatorEventActorDiscriminatorType.SystemApiKey,
                "user" => ProjectEvaluatorEventActorDiscriminatorType.User,
                _ => null,
            };
        }
    }
}