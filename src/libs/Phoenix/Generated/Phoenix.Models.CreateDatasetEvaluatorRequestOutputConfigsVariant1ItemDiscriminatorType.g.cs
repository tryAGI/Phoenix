
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminatorType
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
    public static class CreateDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminatorType value)
        {
            return value switch
            {
                CreateDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminatorType.Categorical => "CATEGORICAL",
                CreateDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminatorType.Continuous => "CONTINUOUS",
                CreateDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminatorType.Freeform => "FREEFORM",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "CATEGORICAL" => CreateDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminatorType.Categorical,
                "CONTINUOUS" => CreateDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminatorType.Continuous,
                "FREEFORM" => CreateDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminatorType.Freeform,
                _ => null,
            };
        }
    }
}