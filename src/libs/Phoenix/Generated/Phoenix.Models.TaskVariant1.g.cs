#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct TaskVariant1 : global::System.IEquatable<TaskVariant1>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PlaygroundInstanceUIContextTaskVariant1DiscriminatorKind? Kind { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Phoenix.PlaygroundPromptTaskUIContext? Prompt { get; init; }
#else
        public global::Phoenix.PlaygroundPromptTaskUIContext? Prompt { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Prompt))]
#endif
        public bool IsPrompt => Prompt != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickPrompt(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Phoenix.PlaygroundPromptTaskUIContext? value)
        {
            value = Prompt;
            return IsPrompt;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PlaygroundPromptTaskUIContext PickPrompt() => Prompt is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Prompt' but the value was {ToString()}.");

        /// <summary>
        /// An evaluator draft judged over the dataset; its judge prompt is the instance's prompt.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Phoenix.PlaygroundEvaluatorTaskUIContext? Evaluator { get; init; }
#else
        public global::Phoenix.PlaygroundEvaluatorTaskUIContext? Evaluator { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Evaluator))]
#endif
        public bool IsEvaluator => Evaluator != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickEvaluator(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Phoenix.PlaygroundEvaluatorTaskUIContext? value)
        {
            value = Evaluator;
            return IsEvaluator;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PlaygroundEvaluatorTaskUIContext PickEvaluator() => Evaluator is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Evaluator' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator TaskVariant1(global::Phoenix.PlaygroundPromptTaskUIContext value) => new TaskVariant1((global::Phoenix.PlaygroundPromptTaskUIContext?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Phoenix.PlaygroundPromptTaskUIContext?(TaskVariant1 @this) => @this.Prompt;

        /// <summary>
        ///
        /// </summary>
        public TaskVariant1(global::Phoenix.PlaygroundPromptTaskUIContext? value)
        {
            Prompt = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static TaskVariant1 FromPrompt(global::Phoenix.PlaygroundPromptTaskUIContext? value) => new TaskVariant1(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator TaskVariant1(global::Phoenix.PlaygroundEvaluatorTaskUIContext value) => new TaskVariant1((global::Phoenix.PlaygroundEvaluatorTaskUIContext?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Phoenix.PlaygroundEvaluatorTaskUIContext?(TaskVariant1 @this) => @this.Evaluator;

        /// <summary>
        ///
        /// </summary>
        public TaskVariant1(global::Phoenix.PlaygroundEvaluatorTaskUIContext? value)
        {
            Evaluator = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static TaskVariant1 FromEvaluator(global::Phoenix.PlaygroundEvaluatorTaskUIContext? value) => new TaskVariant1(value);

        /// <summary>
        ///
        /// </summary>
        public TaskVariant1(
            global::Phoenix.PlaygroundInstanceUIContextTaskVariant1DiscriminatorKind? kind,
            global::Phoenix.PlaygroundPromptTaskUIContext? prompt,
            global::Phoenix.PlaygroundEvaluatorTaskUIContext? evaluator
            )
        {
            Kind = kind;

            Prompt = prompt;
            Evaluator = evaluator;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Evaluator as object ??
            Prompt as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Prompt?.ToString() ??
            Evaluator?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsPrompt && !IsEvaluator || !IsPrompt && IsEvaluator;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Phoenix.PlaygroundPromptTaskUIContext, TResult>? prompt = null,
            global::System.Func<global::Phoenix.PlaygroundEvaluatorTaskUIContext, TResult>? evaluator = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Prompt is { } __value0 && prompt != null)
            {
                return prompt(__value0);
            }
            else if (Evaluator is { } __value1 && evaluator != null)
            {
                return evaluator(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Phoenix.PlaygroundPromptTaskUIContext>? prompt = null,

            global::System.Action<global::Phoenix.PlaygroundEvaluatorTaskUIContext>? evaluator = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Prompt is { } __value0)
            {
                prompt?.Invoke(__value0);
            }
            else if (Evaluator is { } __value1)
            {
                evaluator?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Phoenix.PlaygroundPromptTaskUIContext>? prompt = null,
            global::System.Action<global::Phoenix.PlaygroundEvaluatorTaskUIContext>? evaluator = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Prompt is { } __value0)
            {
                prompt?.Invoke(__value0);
            }
            else if (Evaluator is { } __value1)
            {
                evaluator?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Prompt,
                typeof(global::Phoenix.PlaygroundPromptTaskUIContext),
                Evaluator,
                typeof(global::Phoenix.PlaygroundEvaluatorTaskUIContext),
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
        public bool Equals(TaskVariant1 other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Phoenix.PlaygroundPromptTaskUIContext?>.Default.Equals(Prompt, other.Prompt) &&
                global::System.Collections.Generic.EqualityComparer<global::Phoenix.PlaygroundEvaluatorTaskUIContext?>.Default.Equals(Evaluator, other.Evaluator)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(TaskVariant1 obj1, TaskVariant1 obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<TaskVariant1>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(TaskVariant1 obj1, TaskVariant1 obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is TaskVariant1 o && Equals(o);
        }
    }
}
