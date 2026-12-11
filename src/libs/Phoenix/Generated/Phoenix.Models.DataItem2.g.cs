#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct DataItem2 : global::System.IEquatable<DataItem2>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.EvaluatorDefinitionsResponseBodyDataItemDiscriminatorType? Type { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Phoenix.CodeEvaluatorDefinition? Code { get; init; }
#else
        public global::Phoenix.CodeEvaluatorDefinition? Code { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Code))]
#endif
        public bool IsCode => Code != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCode(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Phoenix.CodeEvaluatorDefinition? value)
        {
            value = Code;
            return IsCode;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CodeEvaluatorDefinition PickCode() => Code is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Code' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Phoenix.LLMEvaluatorDefinition? Llm { get; init; }
#else
        public global::Phoenix.LLMEvaluatorDefinition? Llm { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Llm))]
#endif
        public bool IsLlm => Llm != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickLlm(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Phoenix.LLMEvaluatorDefinition? value)
        {
            value = Llm;
            return IsLlm;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LLMEvaluatorDefinition PickLlm() => Llm is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Llm' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Phoenix.BuiltInEvaluatorDefinition? Builtin { get; init; }
#else
        public global::Phoenix.BuiltInEvaluatorDefinition? Builtin { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Builtin))]
#endif
        public bool IsBuiltin => Builtin != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickBuiltin(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Phoenix.BuiltInEvaluatorDefinition? value)
        {
            value = Builtin;
            return IsBuiltin;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.BuiltInEvaluatorDefinition PickBuiltin() => Builtin is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Builtin' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Phoenix.DecisionEvaluatorDefinition? Decision { get; init; }
#else
        public global::Phoenix.DecisionEvaluatorDefinition? Decision { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Decision))]
#endif
        public bool IsDecision => Decision != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickDecision(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Phoenix.DecisionEvaluatorDefinition? value)
        {
            value = Decision;
            return IsDecision;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionEvaluatorDefinition PickDecision() => Decision is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Decision' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator DataItem2(global::Phoenix.CodeEvaluatorDefinition value) => new DataItem2((global::Phoenix.CodeEvaluatorDefinition?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Phoenix.CodeEvaluatorDefinition?(DataItem2 @this) => @this.Code;

        /// <summary>
        ///
        /// </summary>
        public DataItem2(global::Phoenix.CodeEvaluatorDefinition? value)
        {
            Code = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static DataItem2 FromCode(global::Phoenix.CodeEvaluatorDefinition? value) => new DataItem2(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator DataItem2(global::Phoenix.LLMEvaluatorDefinition value) => new DataItem2((global::Phoenix.LLMEvaluatorDefinition?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Phoenix.LLMEvaluatorDefinition?(DataItem2 @this) => @this.Llm;

        /// <summary>
        ///
        /// </summary>
        public DataItem2(global::Phoenix.LLMEvaluatorDefinition? value)
        {
            Llm = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static DataItem2 FromLlm(global::Phoenix.LLMEvaluatorDefinition? value) => new DataItem2(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator DataItem2(global::Phoenix.BuiltInEvaluatorDefinition value) => new DataItem2((global::Phoenix.BuiltInEvaluatorDefinition?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Phoenix.BuiltInEvaluatorDefinition?(DataItem2 @this) => @this.Builtin;

        /// <summary>
        ///
        /// </summary>
        public DataItem2(global::Phoenix.BuiltInEvaluatorDefinition? value)
        {
            Builtin = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static DataItem2 FromBuiltin(global::Phoenix.BuiltInEvaluatorDefinition? value) => new DataItem2(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator DataItem2(global::Phoenix.DecisionEvaluatorDefinition value) => new DataItem2((global::Phoenix.DecisionEvaluatorDefinition?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Phoenix.DecisionEvaluatorDefinition?(DataItem2 @this) => @this.Decision;

        /// <summary>
        ///
        /// </summary>
        public DataItem2(global::Phoenix.DecisionEvaluatorDefinition? value)
        {
            Decision = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static DataItem2 FromDecision(global::Phoenix.DecisionEvaluatorDefinition? value) => new DataItem2(value);

        /// <summary>
        ///
        /// </summary>
        public DataItem2(
            global::Phoenix.EvaluatorDefinitionsResponseBodyDataItemDiscriminatorType? type,
            global::Phoenix.CodeEvaluatorDefinition? code,
            global::Phoenix.LLMEvaluatorDefinition? llm,
            global::Phoenix.BuiltInEvaluatorDefinition? builtin,
            global::Phoenix.DecisionEvaluatorDefinition? decision
            )
        {
            Type = type;

            Code = code;
            Llm = llm;
            Builtin = builtin;
            Decision = decision;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Decision as object ??
            Builtin as object ??
            Llm as object ??
            Code as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Code?.ToString() ??
            Llm?.ToString() ??
            Builtin?.ToString() ??
            Decision?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsCode && !IsLlm && !IsBuiltin && !IsDecision || !IsCode && IsLlm && !IsBuiltin && !IsDecision || !IsCode && !IsLlm && IsBuiltin && !IsDecision || !IsCode && !IsLlm && !IsBuiltin && IsDecision;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Phoenix.CodeEvaluatorDefinition, TResult>? code = null,
            global::System.Func<global::Phoenix.LLMEvaluatorDefinition, TResult>? llm = null,
            global::System.Func<global::Phoenix.BuiltInEvaluatorDefinition, TResult>? builtin = null,
            global::System.Func<global::Phoenix.DecisionEvaluatorDefinition, TResult>? decision = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Code is { } __value0 && code != null)
            {
                return code(__value0);
            }
            else if (Llm is { } __value1 && llm != null)
            {
                return llm(__value1);
            }
            else if (Builtin is { } __value2 && builtin != null)
            {
                return builtin(__value2);
            }
            else if (Decision is { } __value3 && decision != null)
            {
                return decision(__value3);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Phoenix.CodeEvaluatorDefinition>? code = null,

            global::System.Action<global::Phoenix.LLMEvaluatorDefinition>? llm = null,

            global::System.Action<global::Phoenix.BuiltInEvaluatorDefinition>? builtin = null,

            global::System.Action<global::Phoenix.DecisionEvaluatorDefinition>? decision = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Code is { } __value0)
            {
                code?.Invoke(__value0);
            }
            else if (Llm is { } __value1)
            {
                llm?.Invoke(__value1);
            }
            else if (Builtin is { } __value2)
            {
                builtin?.Invoke(__value2);
            }
            else if (Decision is { } __value3)
            {
                decision?.Invoke(__value3);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Phoenix.CodeEvaluatorDefinition>? code = null,
            global::System.Action<global::Phoenix.LLMEvaluatorDefinition>? llm = null,
            global::System.Action<global::Phoenix.BuiltInEvaluatorDefinition>? builtin = null,
            global::System.Action<global::Phoenix.DecisionEvaluatorDefinition>? decision = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Code is { } __value0)
            {
                code?.Invoke(__value0);
            }
            else if (Llm is { } __value1)
            {
                llm?.Invoke(__value1);
            }
            else if (Builtin is { } __value2)
            {
                builtin?.Invoke(__value2);
            }
            else if (Decision is { } __value3)
            {
                decision?.Invoke(__value3);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Code,
                typeof(global::Phoenix.CodeEvaluatorDefinition),
                Llm,
                typeof(global::Phoenix.LLMEvaluatorDefinition),
                Builtin,
                typeof(global::Phoenix.BuiltInEvaluatorDefinition),
                Decision,
                typeof(global::Phoenix.DecisionEvaluatorDefinition),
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
        public bool Equals(DataItem2 other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Phoenix.CodeEvaluatorDefinition?>.Default.Equals(Code, other.Code) &&
                global::System.Collections.Generic.EqualityComparer<global::Phoenix.LLMEvaluatorDefinition?>.Default.Equals(Llm, other.Llm) &&
                global::System.Collections.Generic.EqualityComparer<global::Phoenix.BuiltInEvaluatorDefinition?>.Default.Equals(Builtin, other.Builtin) &&
                global::System.Collections.Generic.EqualityComparer<global::Phoenix.DecisionEvaluatorDefinition?>.Default.Equals(Decision, other.Decision)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(DataItem2 obj1, DataItem2 obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<DataItem2>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(DataItem2 obj1, DataItem2 obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is DataItem2 o && Equals(o);
        }
    }
}
