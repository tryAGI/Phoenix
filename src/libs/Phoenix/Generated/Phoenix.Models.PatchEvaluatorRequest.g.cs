#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct PatchEvaluatorRequest : global::System.IEquatable<PatchEvaluatorRequest>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchEvaluatorRequestDiscriminatorType? Type { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Phoenix.PatchLLMEvaluatorRequest? Llm { get; init; }
#else
        public global::Phoenix.PatchLLMEvaluatorRequest? Llm { get; }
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
            out global::Phoenix.PatchLLMEvaluatorRequest? value)
        {
            value = Llm;
            return IsLlm;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchLLMEvaluatorRequest PickLlm() => Llm is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Llm' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Phoenix.PatchCodeEvaluatorRequest? Code { get; init; }
#else
        public global::Phoenix.PatchCodeEvaluatorRequest? Code { get; }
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
            out global::Phoenix.PatchCodeEvaluatorRequest? value)
        {
            value = Code;
            return IsCode;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchCodeEvaluatorRequest PickCode() => Code is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Code' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Phoenix.PatchDecisionEvaluatorRequest? Decision { get; init; }
#else
        public global::Phoenix.PatchDecisionEvaluatorRequest? Decision { get; }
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
            out global::Phoenix.PatchDecisionEvaluatorRequest? value)
        {
            value = Decision;
            return IsDecision;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchDecisionEvaluatorRequest PickDecision() => Decision is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Decision' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator PatchEvaluatorRequest(global::Phoenix.PatchLLMEvaluatorRequest value) => new PatchEvaluatorRequest((global::Phoenix.PatchLLMEvaluatorRequest?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Phoenix.PatchLLMEvaluatorRequest?(PatchEvaluatorRequest @this) => @this.Llm;

        /// <summary>
        ///
        /// </summary>
        public PatchEvaluatorRequest(global::Phoenix.PatchLLMEvaluatorRequest? value)
        {
            Llm = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static PatchEvaluatorRequest FromLlm(global::Phoenix.PatchLLMEvaluatorRequest? value) => new PatchEvaluatorRequest(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator PatchEvaluatorRequest(global::Phoenix.PatchCodeEvaluatorRequest value) => new PatchEvaluatorRequest((global::Phoenix.PatchCodeEvaluatorRequest?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Phoenix.PatchCodeEvaluatorRequest?(PatchEvaluatorRequest @this) => @this.Code;

        /// <summary>
        ///
        /// </summary>
        public PatchEvaluatorRequest(global::Phoenix.PatchCodeEvaluatorRequest? value)
        {
            Code = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static PatchEvaluatorRequest FromCode(global::Phoenix.PatchCodeEvaluatorRequest? value) => new PatchEvaluatorRequest(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator PatchEvaluatorRequest(global::Phoenix.PatchDecisionEvaluatorRequest value) => new PatchEvaluatorRequest((global::Phoenix.PatchDecisionEvaluatorRequest?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Phoenix.PatchDecisionEvaluatorRequest?(PatchEvaluatorRequest @this) => @this.Decision;

        /// <summary>
        ///
        /// </summary>
        public PatchEvaluatorRequest(global::Phoenix.PatchDecisionEvaluatorRequest? value)
        {
            Decision = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static PatchEvaluatorRequest FromDecision(global::Phoenix.PatchDecisionEvaluatorRequest? value) => new PatchEvaluatorRequest(value);

        /// <summary>
        ///
        /// </summary>
        public PatchEvaluatorRequest(
            global::Phoenix.PatchEvaluatorRequestDiscriminatorType? type,
            global::Phoenix.PatchLLMEvaluatorRequest? llm,
            global::Phoenix.PatchCodeEvaluatorRequest? code,
            global::Phoenix.PatchDecisionEvaluatorRequest? decision
            )
        {
            Type = type;

            Llm = llm;
            Code = code;
            Decision = decision;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Decision as object ??
            Code as object ??
            Llm as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Llm?.ToString() ??
            Code?.ToString() ??
            Decision?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsLlm && !IsCode && !IsDecision || !IsLlm && IsCode && !IsDecision || !IsLlm && !IsCode && IsDecision;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Phoenix.PatchLLMEvaluatorRequest, TResult>? llm = null,
            global::System.Func<global::Phoenix.PatchCodeEvaluatorRequest, TResult>? code = null,
            global::System.Func<global::Phoenix.PatchDecisionEvaluatorRequest, TResult>? decision = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Llm is { } __value0 && llm != null)
            {
                return llm(__value0);
            }
            else if (Code is { } __value1 && code != null)
            {
                return code(__value1);
            }
            else if (Decision is { } __value2 && decision != null)
            {
                return decision(__value2);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Phoenix.PatchLLMEvaluatorRequest>? llm = null,

            global::System.Action<global::Phoenix.PatchCodeEvaluatorRequest>? code = null,

            global::System.Action<global::Phoenix.PatchDecisionEvaluatorRequest>? decision = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Llm is { } __value0)
            {
                llm?.Invoke(__value0);
            }
            else if (Code is { } __value1)
            {
                code?.Invoke(__value1);
            }
            else if (Decision is { } __value2)
            {
                decision?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Phoenix.PatchLLMEvaluatorRequest>? llm = null,
            global::System.Action<global::Phoenix.PatchCodeEvaluatorRequest>? code = null,
            global::System.Action<global::Phoenix.PatchDecisionEvaluatorRequest>? decision = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Llm is { } __value0)
            {
                llm?.Invoke(__value0);
            }
            else if (Code is { } __value1)
            {
                code?.Invoke(__value1);
            }
            else if (Decision is { } __value2)
            {
                decision?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Llm,
                typeof(global::Phoenix.PatchLLMEvaluatorRequest),
                Code,
                typeof(global::Phoenix.PatchCodeEvaluatorRequest),
                Decision,
                typeof(global::Phoenix.PatchDecisionEvaluatorRequest),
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
        public bool Equals(PatchEvaluatorRequest other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Phoenix.PatchLLMEvaluatorRequest?>.Default.Equals(Llm, other.Llm) &&
                global::System.Collections.Generic.EqualityComparer<global::Phoenix.PatchCodeEvaluatorRequest?>.Default.Equals(Code, other.Code) &&
                global::System.Collections.Generic.EqualityComparer<global::Phoenix.PatchDecisionEvaluatorRequest?>.Default.Equals(Decision, other.Decision)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(PatchEvaluatorRequest obj1, PatchEvaluatorRequest obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<PatchEvaluatorRequest>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(PatchEvaluatorRequest obj1, PatchEvaluatorRequest obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is PatchEvaluatorRequest o && Equals(o);
        }
    }
}
