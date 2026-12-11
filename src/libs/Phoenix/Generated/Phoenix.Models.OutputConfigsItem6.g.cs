#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct OutputConfigsItem6 : global::System.IEquatable<OutputConfigsItem6>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionEvaluatorDefinitionOutputConfigDiscriminatorType? Type { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Phoenix.CategoricalAnnotationConfigData? Categorical { get; init; }
#else
        public global::Phoenix.CategoricalAnnotationConfigData? Categorical { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Categorical))]
#endif
        public bool IsCategorical => Categorical != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCategorical(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Phoenix.CategoricalAnnotationConfigData? value)
        {
            value = Categorical;
            return IsCategorical;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CategoricalAnnotationConfigData PickCategorical() => Categorical is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Categorical' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Phoenix.ContinuousAnnotationConfigData? Continuous { get; init; }
#else
        public global::Phoenix.ContinuousAnnotationConfigData? Continuous { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Continuous))]
#endif
        public bool IsContinuous => Continuous != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickContinuous(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Phoenix.ContinuousAnnotationConfigData? value)
        {
            value = Continuous;
            return IsContinuous;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ContinuousAnnotationConfigData PickContinuous() => Continuous is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Continuous' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Phoenix.FreeformAnnotationConfigData? Freeform { get; init; }
#else
        public global::Phoenix.FreeformAnnotationConfigData? Freeform { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Freeform))]
#endif
        public bool IsFreeform => Freeform != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickFreeform(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Phoenix.FreeformAnnotationConfigData? value)
        {
            value = Freeform;
            return IsFreeform;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.FreeformAnnotationConfigData PickFreeform() => Freeform is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Freeform' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator OutputConfigsItem6(global::Phoenix.CategoricalAnnotationConfigData value) => new OutputConfigsItem6((global::Phoenix.CategoricalAnnotationConfigData?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Phoenix.CategoricalAnnotationConfigData?(OutputConfigsItem6 @this) => @this.Categorical;

        /// <summary>
        ///
        /// </summary>
        public OutputConfigsItem6(global::Phoenix.CategoricalAnnotationConfigData? value)
        {
            Categorical = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static OutputConfigsItem6 FromCategorical(global::Phoenix.CategoricalAnnotationConfigData? value) => new OutputConfigsItem6(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator OutputConfigsItem6(global::Phoenix.ContinuousAnnotationConfigData value) => new OutputConfigsItem6((global::Phoenix.ContinuousAnnotationConfigData?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Phoenix.ContinuousAnnotationConfigData?(OutputConfigsItem6 @this) => @this.Continuous;

        /// <summary>
        ///
        /// </summary>
        public OutputConfigsItem6(global::Phoenix.ContinuousAnnotationConfigData? value)
        {
            Continuous = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static OutputConfigsItem6 FromContinuous(global::Phoenix.ContinuousAnnotationConfigData? value) => new OutputConfigsItem6(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator OutputConfigsItem6(global::Phoenix.FreeformAnnotationConfigData value) => new OutputConfigsItem6((global::Phoenix.FreeformAnnotationConfigData?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Phoenix.FreeformAnnotationConfigData?(OutputConfigsItem6 @this) => @this.Freeform;

        /// <summary>
        ///
        /// </summary>
        public OutputConfigsItem6(global::Phoenix.FreeformAnnotationConfigData? value)
        {
            Freeform = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static OutputConfigsItem6 FromFreeform(global::Phoenix.FreeformAnnotationConfigData? value) => new OutputConfigsItem6(value);

        /// <summary>
        ///
        /// </summary>
        public OutputConfigsItem6(
            global::Phoenix.DecisionEvaluatorDefinitionOutputConfigDiscriminatorType? type,
            global::Phoenix.CategoricalAnnotationConfigData? categorical,
            global::Phoenix.ContinuousAnnotationConfigData? continuous,
            global::Phoenix.FreeformAnnotationConfigData? freeform
            )
        {
            Type = type;

            Categorical = categorical;
            Continuous = continuous;
            Freeform = freeform;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Freeform as object ??
            Continuous as object ??
            Categorical as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Categorical?.ToString() ??
            Continuous?.ToString() ??
            Freeform?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsCategorical && !IsContinuous && !IsFreeform || !IsCategorical && IsContinuous && !IsFreeform || !IsCategorical && !IsContinuous && IsFreeform;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Phoenix.CategoricalAnnotationConfigData, TResult>? categorical = null,
            global::System.Func<global::Phoenix.ContinuousAnnotationConfigData, TResult>? continuous = null,
            global::System.Func<global::Phoenix.FreeformAnnotationConfigData, TResult>? freeform = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Categorical is { } __value0 && categorical != null)
            {
                return categorical(__value0);
            }
            else if (Continuous is { } __value1 && continuous != null)
            {
                return continuous(__value1);
            }
            else if (Freeform is { } __value2 && freeform != null)
            {
                return freeform(__value2);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Phoenix.CategoricalAnnotationConfigData>? categorical = null,

            global::System.Action<global::Phoenix.ContinuousAnnotationConfigData>? continuous = null,

            global::System.Action<global::Phoenix.FreeformAnnotationConfigData>? freeform = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Categorical is { } __value0)
            {
                categorical?.Invoke(__value0);
            }
            else if (Continuous is { } __value1)
            {
                continuous?.Invoke(__value1);
            }
            else if (Freeform is { } __value2)
            {
                freeform?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Phoenix.CategoricalAnnotationConfigData>? categorical = null,
            global::System.Action<global::Phoenix.ContinuousAnnotationConfigData>? continuous = null,
            global::System.Action<global::Phoenix.FreeformAnnotationConfigData>? freeform = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Categorical is { } __value0)
            {
                categorical?.Invoke(__value0);
            }
            else if (Continuous is { } __value1)
            {
                continuous?.Invoke(__value1);
            }
            else if (Freeform is { } __value2)
            {
                freeform?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Categorical,
                typeof(global::Phoenix.CategoricalAnnotationConfigData),
                Continuous,
                typeof(global::Phoenix.ContinuousAnnotationConfigData),
                Freeform,
                typeof(global::Phoenix.FreeformAnnotationConfigData),
            };
            const int offset = unchecked((int)2166136261);
            const int prime = 16777619;
            static int HashCodeAggregator(int hashCode, object? value) => value == null
                ? (hashCode ^ 0) * prime
                : (hashCode ^ value.GetHashCode()) * prime;

            return global::System.Linq.Enumerable.Aggregate(fields, offset, HashCodeAggregator);
        }

        /// <summary>
        ///
        /// </summary>
        public bool Equals(OutputConfigsItem6 other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Phoenix.CategoricalAnnotationConfigData?>.Default.Equals(Categorical, other.Categorical) &&
                global::System.Collections.Generic.EqualityComparer<global::Phoenix.ContinuousAnnotationConfigData?>.Default.Equals(Continuous, other.Continuous) &&
                global::System.Collections.Generic.EqualityComparer<global::Phoenix.FreeformAnnotationConfigData?>.Default.Equals(Freeform, other.Freeform)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(OutputConfigsItem6 obj1, OutputConfigsItem6 obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<OutputConfigsItem6>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(OutputConfigsItem6 obj1, OutputConfigsItem6 obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is OutputConfigsItem6 o && Equals(o);
        }
    }
}
