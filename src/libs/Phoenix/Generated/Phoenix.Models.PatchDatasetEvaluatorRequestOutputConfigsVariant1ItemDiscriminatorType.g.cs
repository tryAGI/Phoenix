
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum PatchDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminatorType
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
    public static class PatchDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PatchDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminatorType value)
        {
            return value switch
            {
                PatchDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminatorType.Categorical => "CATEGORICAL",
                PatchDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminatorType.Continuous => "CONTINUOUS",
                PatchDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminatorType.Freeform => "FREEFORM",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PatchDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "CATEGORICAL" => PatchDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminatorType.Categorical,
                "CONTINUOUS" => PatchDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminatorType.Continuous,
                "FREEFORM" => PatchDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminatorType.Freeform,
                _ => null,
            };
        }
    }
}