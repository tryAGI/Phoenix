
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum DatasetEvaluatorOutputConfigsVariant1ItemDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Categorical,
        /// <summary>
        ///
        /// </summary>
        Continuous,
        /// <summary>
        ///
        /// </summary>
        Freeform,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DatasetEvaluatorOutputConfigsVariant1ItemDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DatasetEvaluatorOutputConfigsVariant1ItemDiscriminatorType value)
        {
            return value switch
            {
                DatasetEvaluatorOutputConfigsVariant1ItemDiscriminatorType.Categorical => "CATEGORICAL",
                DatasetEvaluatorOutputConfigsVariant1ItemDiscriminatorType.Continuous => "CONTINUOUS",
                DatasetEvaluatorOutputConfigsVariant1ItemDiscriminatorType.Freeform => "FREEFORM",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DatasetEvaluatorOutputConfigsVariant1ItemDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "CATEGORICAL" => DatasetEvaluatorOutputConfigsVariant1ItemDiscriminatorType.Categorical,
                "CONTINUOUS" => DatasetEvaluatorOutputConfigsVariant1ItemDiscriminatorType.Continuous,
                "FREEFORM" => DatasetEvaluatorOutputConfigsVariant1ItemDiscriminatorType.Freeform,
                _ => null,
            };
        }
    }
}