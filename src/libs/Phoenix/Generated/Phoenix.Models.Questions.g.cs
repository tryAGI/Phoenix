#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct Questions : global::System.IEquatable<Questions>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionScoringConfigQuestionsDiscriminatorType? Type { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Phoenix.PredicateScoring? Predicate { get; init; }
#else
        public global::Phoenix.PredicateScoring? Predicate { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Predicate))]
#endif
        public bool IsPredicate => Predicate != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickPredicate(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Phoenix.PredicateScoring? value)
        {
            value = Predicate;
            return IsPredicate;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PredicateScoring PickPredicate() => Predicate is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Predicate' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Phoenix.ChoiceScoring? Choice { get; init; }
#else
        public global::Phoenix.ChoiceScoring? Choice { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Choice))]
#endif
        public bool IsChoice => Choice != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickChoice(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Phoenix.ChoiceScoring? value)
        {
            value = Choice;
            return IsChoice;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ChoiceScoring PickChoice() => Choice is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Choice' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Phoenix.ScaleScoring? Scale { get; init; }
#else
        public global::Phoenix.ScaleScoring? Scale { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Scale))]
#endif
        public bool IsScale => Scale != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickScale(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Phoenix.ScaleScoring? value)
        {
            value = Scale;
            return IsScale;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ScaleScoring PickScale() => Scale is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Scale' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator Questions(global::Phoenix.PredicateScoring value) => new Questions((global::Phoenix.PredicateScoring?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Phoenix.PredicateScoring?(Questions @this) => @this.Predicate;

        /// <summary>
        ///
        /// </summary>
        public Questions(global::Phoenix.PredicateScoring? value)
        {
            Predicate = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Questions FromPredicate(global::Phoenix.PredicateScoring? value) => new Questions(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Questions(global::Phoenix.ChoiceScoring value) => new Questions((global::Phoenix.ChoiceScoring?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Phoenix.ChoiceScoring?(Questions @this) => @this.Choice;

        /// <summary>
        ///
        /// </summary>
        public Questions(global::Phoenix.ChoiceScoring? value)
        {
            Choice = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Questions FromChoice(global::Phoenix.ChoiceScoring? value) => new Questions(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Questions(global::Phoenix.ScaleScoring value) => new Questions((global::Phoenix.ScaleScoring?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Phoenix.ScaleScoring?(Questions @this) => @this.Scale;

        /// <summary>
        ///
        /// </summary>
        public Questions(global::Phoenix.ScaleScoring? value)
        {
            Scale = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Questions FromScale(global::Phoenix.ScaleScoring? value) => new Questions(value);

        /// <summary>
        ///
        /// </summary>
        public Questions(
            global::Phoenix.DecisionScoringConfigQuestionsDiscriminatorType? type,
            global::Phoenix.PredicateScoring? predicate,
            global::Phoenix.ChoiceScoring? choice,
            global::Phoenix.ScaleScoring? scale
            )
        {
            Type = type;

            Predicate = predicate;
            Choice = choice;
            Scale = scale;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Scale as object ??
            Choice as object ??
            Predicate as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Predicate?.ToString() ??
            Choice?.ToString() ??
            Scale?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsPredicate && !IsChoice && !IsScale || !IsPredicate && IsChoice && !IsScale || !IsPredicate && !IsChoice && IsScale;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Phoenix.PredicateScoring, TResult>? predicate = null,
            global::System.Func<global::Phoenix.ChoiceScoring, TResult>? choice = null,
            global::System.Func<global::Phoenix.ScaleScoring, TResult>? scale = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Predicate is { } __value0 && predicate != null)
            {
                return predicate(__value0);
            }
            else if (Choice is { } __value1 && choice != null)
            {
                return choice(__value1);
            }
            else if (Scale is { } __value2 && scale != null)
            {
                return scale(__value2);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Phoenix.PredicateScoring>? predicate = null,

            global::System.Action<global::Phoenix.ChoiceScoring>? choice = null,

            global::System.Action<global::Phoenix.ScaleScoring>? scale = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Predicate is { } __value0)
            {
                predicate?.Invoke(__value0);
            }
            else if (Choice is { } __value1)
            {
                choice?.Invoke(__value1);
            }
            else if (Scale is { } __value2)
            {
                scale?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Phoenix.PredicateScoring>? predicate = null,
            global::System.Action<global::Phoenix.ChoiceScoring>? choice = null,
            global::System.Action<global::Phoenix.ScaleScoring>? scale = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Predicate is { } __value0)
            {
                predicate?.Invoke(__value0);
            }
            else if (Choice is { } __value1)
            {
                choice?.Invoke(__value1);
            }
            else if (Scale is { } __value2)
            {
                scale?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Predicate,
                typeof(global::Phoenix.PredicateScoring),
                Choice,
                typeof(global::Phoenix.ChoiceScoring),
                Scale,
                typeof(global::Phoenix.ScaleScoring),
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
        public bool Equals(Questions other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Phoenix.PredicateScoring?>.Default.Equals(Predicate, other.Predicate) &&
                global::System.Collections.Generic.EqualityComparer<global::Phoenix.ChoiceScoring?>.Default.Equals(Choice, other.Choice) &&
                global::System.Collections.Generic.EqualityComparer<global::Phoenix.ScaleScoring?>.Default.Equals(Scale, other.Scale)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(Questions obj1, Questions obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<Questions>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(Questions obj1, Questions obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is Questions o && Equals(o);
        }
    }
}
