
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum CustomModelProviderEventType
    {
        /// <summary>
        ///
        /// </summary>
        CustomModelProviderCreated,
        /// <summary>
        ///
        /// </summary>
        CustomModelProviderDeleted,
        /// <summary>
        ///
        /// </summary>
        CustomModelProviderUpdated,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CustomModelProviderEventTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CustomModelProviderEventType value)
        {
            return value switch
            {
                CustomModelProviderEventType.CustomModelProviderCreated => "custom_model_provider.created",
                CustomModelProviderEventType.CustomModelProviderDeleted => "custom_model_provider.deleted",
                CustomModelProviderEventType.CustomModelProviderUpdated => "custom_model_provider.updated",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CustomModelProviderEventType? ToEnum(string value)
        {
            return value switch
            {
                "custom_model_provider.created" => CustomModelProviderEventType.CustomModelProviderCreated,
                "custom_model_provider.deleted" => CustomModelProviderEventType.CustomModelProviderDeleted,
                "custom_model_provider.updated" => CustomModelProviderEventType.CustomModelProviderUpdated,
                _ => null,
            };
        }
    }
}