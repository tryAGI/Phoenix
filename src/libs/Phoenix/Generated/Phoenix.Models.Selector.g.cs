#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Phoenix
{
    /// <summary>
    /// How the version is chosen. version: pinned to one version. latest: the prompt's newest version, for evaluators whose pin was removed; writes accept version only. Treat an unrecognized type as not pinned.
    /// </summary>
    public readonly partial struct Selector : global::System.IEquatable<Selector>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LLMEvaluatorPromptSelectorDiscriminatorType? Type { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Phoenix.PromptVersionSelector? Version { get; init; }
#else
        public global::Phoenix.PromptVersionSelector? Version { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Version))]
#endif
        public bool IsVersion => Version != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickVersion(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Phoenix.PromptVersionSelector? value)
        {
            value = Version;
            return IsVersion;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionSelector PickVersion() => Version is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Version' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Phoenix.LatestPromptVersionSelector? Latest { get; init; }
#else
        public global::Phoenix.LatestPromptVersionSelector? Latest { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Latest))]
#endif
        public bool IsLatest => Latest != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickLatest(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Phoenix.LatestPromptVersionSelector? value)
        {
            value = Latest;
            return IsLatest;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LatestPromptVersionSelector PickLatest() => Latest is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Latest' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator Selector(global::Phoenix.PromptVersionSelector value) => new Selector((global::Phoenix.PromptVersionSelector?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Phoenix.PromptVersionSelector?(Selector @this) => @this.Version;

        /// <summary>
        ///
        /// </summary>
        public Selector(global::Phoenix.PromptVersionSelector? value)
        {
            Version = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Selector FromVersion(global::Phoenix.PromptVersionSelector? value) => new Selector(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Selector(global::Phoenix.LatestPromptVersionSelector value) => new Selector((global::Phoenix.LatestPromptVersionSelector?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Phoenix.LatestPromptVersionSelector?(Selector @this) => @this.Latest;

        /// <summary>
        ///
        /// </summary>
        public Selector(global::Phoenix.LatestPromptVersionSelector? value)
        {
            Latest = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Selector FromLatest(global::Phoenix.LatestPromptVersionSelector? value) => new Selector(value);

        /// <summary>
        ///
        /// </summary>
        public Selector(
            global::Phoenix.LLMEvaluatorPromptSelectorDiscriminatorType? type,
            global::Phoenix.PromptVersionSelector? version,
            global::Phoenix.LatestPromptVersionSelector? latest
            )
        {
            Type = type;

            Version = version;
            Latest = latest;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Latest as object ??
            Version as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Version?.ToString() ??
            Latest?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsVersion && !IsLatest || !IsVersion && IsLatest;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Phoenix.PromptVersionSelector, TResult>? version = null,
            global::System.Func<global::Phoenix.LatestPromptVersionSelector, TResult>? latest = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Version is { } __value0 && version != null)
            {
                return version(__value0);
            }
            else if (Latest is { } __value1 && latest != null)
            {
                return latest(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Phoenix.PromptVersionSelector>? version = null,

            global::System.Action<global::Phoenix.LatestPromptVersionSelector>? latest = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Version is { } __value0)
            {
                version?.Invoke(__value0);
            }
            else if (Latest is { } __value1)
            {
                latest?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Phoenix.PromptVersionSelector>? version = null,
            global::System.Action<global::Phoenix.LatestPromptVersionSelector>? latest = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Version is { } __value0)
            {
                version?.Invoke(__value0);
            }
            else if (Latest is { } __value1)
            {
                latest?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Version,
                typeof(global::Phoenix.PromptVersionSelector),
                Latest,
                typeof(global::Phoenix.LatestPromptVersionSelector),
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
        public bool Equals(Selector other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Phoenix.PromptVersionSelector?>.Default.Equals(Version, other.Version) &&
                global::System.Collections.Generic.EqualityComparer<global::Phoenix.LatestPromptVersionSelector?>.Default.Equals(Latest, other.Latest)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(Selector obj1, Selector obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<Selector>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(Selector obj1, Selector obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is Selector o && Equals(o);
        }
    }
}
