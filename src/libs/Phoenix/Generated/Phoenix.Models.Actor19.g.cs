#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Phoenix
{
    /// <summary>
    /// Who made the change. Omitted when authentication is disabled.
    /// </summary>
    public readonly partial struct Actor19 : global::System.IEquatable<Actor19>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CustomModelProviderEventActorDiscriminatorType? Type { get; }

        /// <summary>
        /// A user made the change, in the UI or with one of their API keys.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Phoenix.UserActor? User { get; init; }
#else
        public global::Phoenix.UserActor? User { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(User))]
#endif
        public bool IsUser => User != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUser(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Phoenix.UserActor? value)
        {
            value = User;
            return IsUser;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UserActor PickUser() => User is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'User' but the value was {ToString()}.");

        /// <summary>
        /// A request authenticated with a system API key made the change.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Phoenix.SystemApiKeyActor? SystemApiKey { get; init; }
#else
        public global::Phoenix.SystemApiKeyActor? SystemApiKey { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(SystemApiKey))]
#endif
        public bool IsSystemApiKey => SystemApiKey != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSystemApiKey(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Phoenix.SystemApiKeyActor? value)
        {
            value = SystemApiKey;
            return IsSystemApiKey;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SystemApiKeyActor PickSystemApiKey() => SystemApiKey is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SystemApiKey' but the value was {ToString()}.");

        /// <summary>
        /// Phoenix made the change on its own, such as in a retention job.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Phoenix.SystemActor? System { get; init; }
#else
        public global::Phoenix.SystemActor? System { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(System))]
#endif
        public bool IsSystem => System != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSystem(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Phoenix.SystemActor? value)
        {
            value = System;
            return IsSystem;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SystemActor PickSystem() => System is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'System' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator Actor19(global::Phoenix.UserActor value) => new Actor19((global::Phoenix.UserActor?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Phoenix.UserActor?(Actor19 @this) => @this.User;

        /// <summary>
        ///
        /// </summary>
        public Actor19(global::Phoenix.UserActor? value)
        {
            User = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Actor19 FromUser(global::Phoenix.UserActor? value) => new Actor19(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Actor19(global::Phoenix.SystemApiKeyActor value) => new Actor19((global::Phoenix.SystemApiKeyActor?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Phoenix.SystemApiKeyActor?(Actor19 @this) => @this.SystemApiKey;

        /// <summary>
        ///
        /// </summary>
        public Actor19(global::Phoenix.SystemApiKeyActor? value)
        {
            SystemApiKey = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Actor19 FromSystemApiKey(global::Phoenix.SystemApiKeyActor? value) => new Actor19(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Actor19(global::Phoenix.SystemActor value) => new Actor19((global::Phoenix.SystemActor?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Phoenix.SystemActor?(Actor19 @this) => @this.System;

        /// <summary>
        ///
        /// </summary>
        public Actor19(global::Phoenix.SystemActor? value)
        {
            System = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Actor19 FromSystem(global::Phoenix.SystemActor? value) => new Actor19(value);

        /// <summary>
        ///
        /// </summary>
        public Actor19(
            global::Phoenix.CustomModelProviderEventActorDiscriminatorType? type,
            global::Phoenix.UserActor? user,
            global::Phoenix.SystemApiKeyActor? systemApiKey,
            global::Phoenix.SystemActor? system
            )
        {
            Type = type;

            User = user;
            SystemApiKey = systemApiKey;
            System = system;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            System as object ??
            SystemApiKey as object ??
            User as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            User?.ToString() ??
            SystemApiKey?.ToString() ??
            System?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsUser && !IsSystemApiKey && !IsSystem || !IsUser && IsSystemApiKey && !IsSystem || !IsUser && !IsSystemApiKey && IsSystem;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Phoenix.UserActor, TResult>? user = null,
            global::System.Func<global::Phoenix.SystemApiKeyActor, TResult>? systemApiKey = null,
            global::System.Func<global::Phoenix.SystemActor, TResult>? system = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (User is { } __value0 && user != null)
            {
                return user(__value0);
            }
            else if (SystemApiKey is { } __value1 && systemApiKey != null)
            {
                return systemApiKey(__value1);
            }
            else if (System is { } __value2 && system != null)
            {
                return system(__value2);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Phoenix.UserActor>? user = null,

            global::System.Action<global::Phoenix.SystemApiKeyActor>? systemApiKey = null,

            global::System.Action<global::Phoenix.SystemActor>? system = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (User is { } __value0)
            {
                user?.Invoke(__value0);
            }
            else if (SystemApiKey is { } __value1)
            {
                systemApiKey?.Invoke(__value1);
            }
            else if (System is { } __value2)
            {
                system?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Phoenix.UserActor>? user = null,
            global::System.Action<global::Phoenix.SystemApiKeyActor>? systemApiKey = null,
            global::System.Action<global::Phoenix.SystemActor>? system = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (User is { } __value0)
            {
                user?.Invoke(__value0);
            }
            else if (SystemApiKey is { } __value1)
            {
                systemApiKey?.Invoke(__value1);
            }
            else if (System is { } __value2)
            {
                system?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                User,
                typeof(global::Phoenix.UserActor),
                SystemApiKey,
                typeof(global::Phoenix.SystemApiKeyActor),
                System,
                typeof(global::Phoenix.SystemActor),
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
        public bool Equals(Actor19 other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Phoenix.UserActor?>.Default.Equals(User, other.User) &&
                global::System.Collections.Generic.EqualityComparer<global::Phoenix.SystemApiKeyActor?>.Default.Equals(SystemApiKey, other.SystemApiKey) &&
                global::System.Collections.Generic.EqualityComparer<global::Phoenix.SystemActor?>.Default.Equals(System, other.System)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(Actor19 obj1, Actor19 obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<Actor19>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(Actor19 obj1, Actor19 obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is Actor19 o && Equals(o);
        }
    }
}
