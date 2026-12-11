#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct CreateEvaluatorRequest : global::System.IEquatable<CreateEvaluatorRequest>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateEvaluatorRequestDiscriminatorType? Type { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Phoenix.CreateLLMEvaluatorRequest? Llm { get; init; }
#else
        public global::Phoenix.CreateLLMEvaluatorRequest? Llm { get; }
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
            out global::Phoenix.CreateLLMEvaluatorRequest? value)
        {
            value = Llm;
            return IsLlm;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateLLMEvaluatorRequest PickLlm() => Llm is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Llm' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Phoenix.CreateCodeEvaluatorRequest? Code { get; init; }
#else
        public global::Phoenix.CreateCodeEvaluatorRequest? Code { get; }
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
            out global::Phoenix.CreateCodeEvaluatorRequest? value)
        {
            value = Code;
            return IsCode;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateCodeEvaluatorRequest PickCode() => Code is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Code' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Phoenix.CreateDecisionEvaluatorRequest? Decision { get; init; }
#else
        public global::Phoenix.CreateDecisionEvaluatorRequest? Decision { get; }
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
            out global::Phoenix.CreateDecisionEvaluatorRequest? value)
        {
            value = Decision;
            return IsDecision;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateDecisionEvaluatorRequest PickDecision() => Decision is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Decision' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator CreateEvaluatorRequest(global::Phoenix.CreateLLMEvaluatorRequest value) => new CreateEvaluatorRequest((global::Phoenix.CreateLLMEvaluatorRequest?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Phoenix.CreateLLMEvaluatorRequest?(CreateEvaluatorRequest @this) => @this.Llm;

        /// <summary>
        ///
        /// </summary>
        public CreateEvaluatorRequest(global::Phoenix.CreateLLMEvaluatorRequest? value)
        {
            Llm = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static CreateEvaluatorRequest FromLlm(global::Phoenix.CreateLLMEvaluatorRequest? value) => new CreateEvaluatorRequest(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator CreateEvaluatorRequest(global::Phoenix.CreateCodeEvaluatorRequest value) => new CreateEvaluatorRequest((global::Phoenix.CreateCodeEvaluatorRequest?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Phoenix.CreateCodeEvaluatorRequest?(CreateEvaluatorRequest @this) => @this.Code;

        /// <summary>
        ///
        /// </summary>
        public CreateEvaluatorRequest(global::Phoenix.CreateCodeEvaluatorRequest? value)
        {
            Code = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static CreateEvaluatorRequest FromCode(global::Phoenix.CreateCodeEvaluatorRequest? value) => new CreateEvaluatorRequest(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator CreateEvaluatorRequest(global::Phoenix.CreateDecisionEvaluatorRequest value) => new CreateEvaluatorRequest((global::Phoenix.CreateDecisionEvaluatorRequest?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Phoenix.CreateDecisionEvaluatorRequest?(CreateEvaluatorRequest @this) => @this.Decision;

        /// <summary>
        ///
        /// </summary>
        public CreateEvaluatorRequest(global::Phoenix.CreateDecisionEvaluatorRequest? value)
        {
            Decision = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static CreateEvaluatorRequest FromDecision(global::Phoenix.CreateDecisionEvaluatorRequest? value) => new CreateEvaluatorRequest(value);

        /// <summary>
        ///
        /// </summary>
        public CreateEvaluatorRequest(
            global::Phoenix.CreateEvaluatorRequestDiscriminatorType? type,
            global::Phoenix.CreateLLMEvaluatorRequest? llm,
            global::Phoenix.CreateCodeEvaluatorRequest? code,
            global::Phoenix.CreateDecisionEvaluatorRequest? decision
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
            global::System.Func<global::Phoenix.CreateLLMEvaluatorRequest, TResult>? llm = null,
            global::System.Func<global::Phoenix.CreateCodeEvaluatorRequest, TResult>? code = null,
            global::System.Func<global::Phoenix.CreateDecisionEvaluatorRequest, TResult>? decision = null,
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
            global::System.Action<global::Phoenix.CreateLLMEvaluatorRequest>? llm = null,

            global::System.Action<global::Phoenix.CreateCodeEvaluatorRequest>? code = null,

            global::System.Action<global::Phoenix.CreateDecisionEvaluatorRequest>? decision = null,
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
            global::System.Action<global::Phoenix.CreateLLMEvaluatorRequest>? llm = null,
            global::System.Action<global::Phoenix.CreateCodeEvaluatorRequest>? code = null,
            global::System.Action<global::Phoenix.CreateDecisionEvaluatorRequest>? decision = null,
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
                typeof(global::Phoenix.CreateLLMEvaluatorRequest),
                Code,
                typeof(global::Phoenix.CreateCodeEvaluatorRequest),
                Decision,
                typeof(global::Phoenix.CreateDecisionEvaluatorRequest),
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
        public bool Equals(CreateEvaluatorRequest other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Phoenix.CreateLLMEvaluatorRequest?>.Default.Equals(Llm, other.Llm) &&
                global::System.Collections.Generic.EqualityComparer<global::Phoenix.CreateCodeEvaluatorRequest?>.Default.Equals(Code, other.Code) &&
                global::System.Collections.Generic.EqualityComparer<global::Phoenix.CreateDecisionEvaluatorRequest?>.Default.Equals(Decision, other.Decision)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(CreateEvaluatorRequest obj1, CreateEvaluatorRequest obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<CreateEvaluatorRequest>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(CreateEvaluatorRequest obj1, CreateEvaluatorRequest obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is CreateEvaluatorRequest o && Equals(o);
        }
    }
}
