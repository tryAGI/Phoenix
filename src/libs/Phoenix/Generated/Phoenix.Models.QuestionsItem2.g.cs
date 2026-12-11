#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct QuestionsItem2 : global::System.IEquatable<QuestionsItem2>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionVersionDataQuestionDiscriminatorType? Type { get; }

        /// <summary>
        /// A statement or yes/no question, answered with the probability that it is true.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Phoenix.DecisionPredicateQuestion? Predicate { get; init; }
#else
        public global::Phoenix.DecisionPredicateQuestion? Predicate { get; }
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
            out global::Phoenix.DecisionPredicateQuestion? value)
        {
            value = Predicate;
            return IsPredicate;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionPredicateQuestion PickPredicate() => Predicate is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Predicate' but the value was {ToString()}.");

        /// <summary>
        /// One option from a fixed set of 2–255.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Phoenix.DecisionChoiceQuestion? Choice { get; init; }
#else
        public global::Phoenix.DecisionChoiceQuestion? Choice { get; }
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
            out global::Phoenix.DecisionChoiceQuestion? value)
        {
            value = Choice;
            return IsChoice;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionChoiceQuestion PickChoice() => Choice is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Choice' but the value was {ToString()}.");

        /// <summary>
        /// 2–10 ordered levels; a level's position, from zero, is its value.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Phoenix.DecisionScaleQuestion? Scale { get; init; }
#else
        public global::Phoenix.DecisionScaleQuestion? Scale { get; }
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
            out global::Phoenix.DecisionScaleQuestion? value)
        {
            value = Scale;
            return IsScale;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionScaleQuestion PickScale() => Scale is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Scale' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator QuestionsItem2(global::Phoenix.DecisionPredicateQuestion value) => new QuestionsItem2((global::Phoenix.DecisionPredicateQuestion?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Phoenix.DecisionPredicateQuestion?(QuestionsItem2 @this) => @this.Predicate;

        /// <summary>
        ///
        /// </summary>
        public QuestionsItem2(global::Phoenix.DecisionPredicateQuestion? value)
        {
            Predicate = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static QuestionsItem2 FromPredicate(global::Phoenix.DecisionPredicateQuestion? value) => new QuestionsItem2(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator QuestionsItem2(global::Phoenix.DecisionChoiceQuestion value) => new QuestionsItem2((global::Phoenix.DecisionChoiceQuestion?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Phoenix.DecisionChoiceQuestion?(QuestionsItem2 @this) => @this.Choice;

        /// <summary>
        ///
        /// </summary>
        public QuestionsItem2(global::Phoenix.DecisionChoiceQuestion? value)
        {
            Choice = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static QuestionsItem2 FromChoice(global::Phoenix.DecisionChoiceQuestion? value) => new QuestionsItem2(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator QuestionsItem2(global::Phoenix.DecisionScaleQuestion value) => new QuestionsItem2((global::Phoenix.DecisionScaleQuestion?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Phoenix.DecisionScaleQuestion?(QuestionsItem2 @this) => @this.Scale;

        /// <summary>
        ///
        /// </summary>
        public QuestionsItem2(global::Phoenix.DecisionScaleQuestion? value)
        {
            Scale = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static QuestionsItem2 FromScale(global::Phoenix.DecisionScaleQuestion? value) => new QuestionsItem2(value);

        /// <summary>
        ///
        /// </summary>
        public QuestionsItem2(
            global::Phoenix.DecisionVersionDataQuestionDiscriminatorType? type,
            global::Phoenix.DecisionPredicateQuestion? predicate,
            global::Phoenix.DecisionChoiceQuestion? choice,
            global::Phoenix.DecisionScaleQuestion? scale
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
            global::System.Func<global::Phoenix.DecisionPredicateQuestion, TResult>? predicate = null,
            global::System.Func<global::Phoenix.DecisionChoiceQuestion, TResult>? choice = null,
            global::System.Func<global::Phoenix.DecisionScaleQuestion, TResult>? scale = null,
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
            global::System.Action<global::Phoenix.DecisionPredicateQuestion>? predicate = null,

            global::System.Action<global::Phoenix.DecisionChoiceQuestion>? choice = null,

            global::System.Action<global::Phoenix.DecisionScaleQuestion>? scale = null,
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
            global::System.Action<global::Phoenix.DecisionPredicateQuestion>? predicate = null,
            global::System.Action<global::Phoenix.DecisionChoiceQuestion>? choice = null,
            global::System.Action<global::Phoenix.DecisionScaleQuestion>? scale = null,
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
                typeof(global::Phoenix.DecisionPredicateQuestion),
                Choice,
                typeof(global::Phoenix.DecisionChoiceQuestion),
                Scale,
                typeof(global::Phoenix.DecisionScaleQuestion),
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
        public bool Equals(QuestionsItem2 other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Phoenix.DecisionPredicateQuestion?>.Default.Equals(Predicate, other.Predicate) &&
                global::System.Collections.Generic.EqualityComparer<global::Phoenix.DecisionChoiceQuestion?>.Default.Equals(Choice, other.Choice) &&
                global::System.Collections.Generic.EqualityComparer<global::Phoenix.DecisionScaleQuestion?>.Default.Equals(Scale, other.Scale)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(QuestionsItem2 obj1, QuestionsItem2 obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<QuestionsItem2>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(QuestionsItem2 obj1, QuestionsItem2 obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is QuestionsItem2 o && Equals(o);
        }
    }
}
