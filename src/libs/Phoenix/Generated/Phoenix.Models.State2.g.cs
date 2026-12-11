#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct State2 : global::System.IEquatable<State2>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionVersionDataStateDiscriminatorType? Type { get; }

        /// <summary>
        /// The state is text: a template rendered with the version's template format.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Phoenix.DecisionTextState? Text { get; init; }
#else
        public global::Phoenix.DecisionTextState? Text { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Text))]
#endif
        public bool IsText => Text != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickText(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Phoenix.DecisionTextState? value)
        {
            value = Text;
            return IsText;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionTextState PickText() => Text is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Text' but the value was {ToString()}.");

        /// <summary>
        /// The state is JSON: any JSON value whose string leaves are templates.<br/>
        /// A string leaf that is exactly one variable tag is replaced by the variable's value with its<br/>
        /// JSON type kept; any other string leaf renders as text. Object keys are literal.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Phoenix.DecisionJsonState? Json { get; init; }
#else
        public global::Phoenix.DecisionJsonState? Json { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Json))]
#endif
        public bool IsJson => Json != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickJson(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Phoenix.DecisionJsonState? value)
        {
            value = Json;
            return IsJson;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionJsonState PickJson() => Json is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Json' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator State2(global::Phoenix.DecisionTextState value) => new State2((global::Phoenix.DecisionTextState?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Phoenix.DecisionTextState?(State2 @this) => @this.Text;

        /// <summary>
        ///
        /// </summary>
        public State2(global::Phoenix.DecisionTextState? value)
        {
            Text = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static State2 FromText(global::Phoenix.DecisionTextState? value) => new State2(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator State2(global::Phoenix.DecisionJsonState value) => new State2((global::Phoenix.DecisionJsonState?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Phoenix.DecisionJsonState?(State2 @this) => @this.Json;

        /// <summary>
        ///
        /// </summary>
        public State2(global::Phoenix.DecisionJsonState? value)
        {
            Json = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static State2 FromJson(global::Phoenix.DecisionJsonState? value) => new State2(value);

        /// <summary>
        ///
        /// </summary>
        public State2(
            global::Phoenix.DecisionVersionDataStateDiscriminatorType? type,
            global::Phoenix.DecisionTextState? text,
            global::Phoenix.DecisionJsonState? json
            )
        {
            Type = type;

            Text = text;
            Json = json;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Json as object ??
            Text as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Text?.ToString() ??
            Json?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsText && !IsJson || !IsText && IsJson;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Phoenix.DecisionTextState, TResult>? text = null,
            global::System.Func<global::Phoenix.DecisionJsonState, TResult>? json = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Text is { } __value0 && text != null)
            {
                return text(__value0);
            }
            else if (Json is { } __value1 && json != null)
            {
                return json(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Phoenix.DecisionTextState>? text = null,

            global::System.Action<global::Phoenix.DecisionJsonState>? json = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Text is { } __value0)
            {
                text?.Invoke(__value0);
            }
            else if (Json is { } __value1)
            {
                json?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Phoenix.DecisionTextState>? text = null,
            global::System.Action<global::Phoenix.DecisionJsonState>? json = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Text is { } __value0)
            {
                text?.Invoke(__value0);
            }
            else if (Json is { } __value1)
            {
                json?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Text,
                typeof(global::Phoenix.DecisionTextState),
                Json,
                typeof(global::Phoenix.DecisionJsonState),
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
        public bool Equals(State2 other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Phoenix.DecisionTextState?>.Default.Equals(Text, other.Text) &&
                global::System.Collections.Generic.EqualityComparer<global::Phoenix.DecisionJsonState?>.Default.Equals(Json, other.Json)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(State2 obj1, State2 obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<State2>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(State2 obj1, State2 obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is State2 o && Equals(o);
        }
    }
}
