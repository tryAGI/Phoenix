
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum CustomModelProviderEventAction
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
    public static class CustomModelProviderEventActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CustomModelProviderEventAction value)
        {
            return value switch
            {
                CustomModelProviderEventAction.Created => "created",
                CustomModelProviderEventAction.Deleted => "deleted",
                CustomModelProviderEventAction.Updated => "updated",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CustomModelProviderEventAction? ToEnum(string value)
        {
            return value switch
            {
                "created" => CustomModelProviderEventAction.Created,
                "deleted" => CustomModelProviderEventAction.Deleted,
                "updated" => CustomModelProviderEventAction.Updated,
                _ => null,
            };
        }
    }
}