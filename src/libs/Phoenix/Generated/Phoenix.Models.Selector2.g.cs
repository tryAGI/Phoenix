#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Phoenix
{
    /// <summary>
    /// How the version is chosen. version: pinned to one version. latest: the decision's newest version, for evaluators whose pin was removed; writes accept version only. Treat an unrecognized type as not pinned.
    /// </summary>
    public readonly partial struct Selector2 : global::System.IEquatable<Selector2>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionEvaluatorDecisionSelectorDiscriminatorType? Type { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Phoenix.DecisionVersionSelector? Version { get; init; }
#else
        public global::Phoenix.DecisionVersionSelector? Version { get; }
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
            out global::Phoenix.DecisionVersionSelector? value)
        {
            value = Version;
            return IsVersion;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionVersionSelector PickVersion() => Version is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Version' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Phoenix.LatestDecisionVersionSelector? Latest { get; init; }
#else
        public global::Phoenix.LatestDecisionVersionSelector? Latest { get; }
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
            out global::Phoenix.LatestDecisionVersionSelector? value)
        {
            value = Latest;
            return IsLatest;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LatestDecisionVersionSelector PickLatest() => Latest is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Latest' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator Selector2(global::Phoenix.DecisionVersionSelector value) => new Selector2((global::Phoenix.DecisionVersionSelector?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Phoenix.DecisionVersionSelector?(Selector2 @this) => @this.Version;

        /// <summary>
        ///
        /// </summary>
        public Selector2(global::Phoenix.DecisionVersionSelector? value)
        {
            Version = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Selector2 FromVersion(global::Phoenix.DecisionVersionSelector? value) => new Selector2(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Selector2(global::Phoenix.LatestDecisionVersionSelector value) => new Selector2((global::Phoenix.LatestDecisionVersionSelector?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Phoenix.LatestDecisionVersionSelector?(Selector2 @this) => @this.Latest;

        /// <summary>
        ///
        /// </summary>
        public Selector2(global::Phoenix.LatestDecisionVersionSelector? value)
        {
            Latest = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Selector2 FromLatest(global::Phoenix.LatestDecisionVersionSelector? value) => new Selector2(value);

        /// <summary>
        ///
        /// </summary>
        public Selector2(
            global::Phoenix.DecisionEvaluatorDecisionSelectorDiscriminatorType? type,
            global::Phoenix.DecisionVersionSelector? version,
            global::Phoenix.LatestDecisionVersionSelector? latest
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
            global::System.Func<global::Phoenix.DecisionVersionSelector, TResult>? version = null,
            global::System.Func<global::Phoenix.LatestDecisionVersionSelector, TResult>? latest = null,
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
            global::System.Action<global::Phoenix.DecisionVersionSelector>? version = null,

            global::System.Action<global::Phoenix.LatestDecisionVersionSelector>? latest = null,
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
            global::System.Action<global::Phoenix.DecisionVersionSelector>? version = null,
            global::System.Action<global::Phoenix.LatestDecisionVersionSelector>? latest = null,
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
                typeof(global::Phoenix.DecisionVersionSelector),
                Latest,
                typeof(global::Phoenix.LatestDecisionVersionSelector),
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
        public bool Equals(Selector2 other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Phoenix.DecisionVersionSelector?>.Default.Equals(Version, other.Version) &&
                global::System.Collections.Generic.EqualityComparer<global::Phoenix.LatestDecisionVersionSelector?>.Default.Equals(Latest, other.Latest)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(Selector2 obj1, Selector2 obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<Selector2>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(Selector2 obj1, Selector2 obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is Selector2 o && Equals(o);
        }
    }
}
