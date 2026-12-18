
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum ProjectEventType
    {
        /// <summary>
        ///
        /// </summary>
        ProjectCreated,
        /// <summary>
        ///
        /// </summary>
        ProjectDeleted,
        /// <summary>
        ///
        /// </summary>
        ProjectUpdated,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ProjectEventTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ProjectEventType value)
        {
            return value switch
            {
                ProjectEventType.ProjectCreated => "project.created",
                ProjectEventType.ProjectDeleted => "project.deleted",
                ProjectEventType.ProjectUpdated => "project.updated",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ProjectEventType? ToEnum(string value)
        {
            return value switch
            {
                "project.created" => ProjectEventType.ProjectCreated,
                "project.deleted" => ProjectEventType.ProjectDeleted,
                "project.updated" => ProjectEventType.ProjectUpdated,
                _ => null,
            };
        }
    }
}