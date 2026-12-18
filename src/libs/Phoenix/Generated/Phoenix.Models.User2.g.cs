#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct User2 : global::System.IEquatable<User2>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateUserRequestBodyUserDiscriminatorAuthMethod? AuthMethod { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Phoenix.LocalUserData? Local { get; init; }
#else
        public global::Phoenix.LocalUserData? Local { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Local))]
#endif
        public bool IsLocal => Local != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickLocal(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Phoenix.LocalUserData? value)
        {
            value = Local;
            return IsLocal;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LocalUserData PickLocal() => Local is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Local' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Phoenix.OAuth2UserData? Oauth2 { get; init; }
#else
        public global::Phoenix.OAuth2UserData? Oauth2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Oauth2))]
#endif
        public bool IsOauth2 => Oauth2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickOauth2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Phoenix.OAuth2UserData? value)
        {
            value = Oauth2;
            return IsOauth2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OAuth2UserData PickOauth2() => Oauth2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Oauth2' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Phoenix.LDAPUserData? Ldap { get; init; }
#else
        public global::Phoenix.LDAPUserData? Ldap { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Ldap))]
#endif
        public bool IsLdap => Ldap != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickLdap(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Phoenix.LDAPUserData? value)
        {
            value = Ldap;
            return IsLdap;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LDAPUserData PickLdap() => Ldap is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Ldap' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator User2(global::Phoenix.LocalUserData value) => new User2((global::Phoenix.LocalUserData?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Phoenix.LocalUserData?(User2 @this) => @this.Local;

        /// <summary>
        ///
        /// </summary>
        public User2(global::Phoenix.LocalUserData? value)
        {
            Local = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static User2 FromLocal(global::Phoenix.LocalUserData? value) => new User2(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator User2(global::Phoenix.OAuth2UserData value) => new User2((global::Phoenix.OAuth2UserData?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Phoenix.OAuth2UserData?(User2 @this) => @this.Oauth2;

        /// <summary>
        ///
        /// </summary>
        public User2(global::Phoenix.OAuth2UserData? value)
        {
            Oauth2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static User2 FromOauth2(global::Phoenix.OAuth2UserData? value) => new User2(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator User2(global::Phoenix.LDAPUserData value) => new User2((global::Phoenix.LDAPUserData?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Phoenix.LDAPUserData?(User2 @this) => @this.Ldap;

        /// <summary>
        ///
        /// </summary>
        public User2(global::Phoenix.LDAPUserData? value)
        {
            Ldap = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static User2 FromLdap(global::Phoenix.LDAPUserData? value) => new User2(value);

        /// <summary>
        ///
        /// </summary>
        public User2(
            global::Phoenix.CreateUserRequestBodyUserDiscriminatorAuthMethod? authMethod,
            global::Phoenix.LocalUserData? local,
            global::Phoenix.OAuth2UserData? oauth2,
            global::Phoenix.LDAPUserData? ldap
            )
        {
            AuthMethod = authMethod;

            Local = local;
            Oauth2 = oauth2;
            Ldap = ldap;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Ldap as object ??
            Oauth2 as object ??
            Local as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Local?.ToString() ??
            Oauth2?.ToString() ??
            Ldap?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsLocal && !IsOauth2 && !IsLdap || !IsLocal && IsOauth2 && !IsLdap || !IsLocal && !IsOauth2 && IsLdap;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Phoenix.LocalUserData, TResult>? local = null,
            global::System.Func<global::Phoenix.OAuth2UserData, TResult>? oauth2 = null,
            global::System.Func<global::Phoenix.LDAPUserData, TResult>? ldap = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Local is { } __value0 && local != null)
            {
                return local(__value0);
            }
            else if (Oauth2 is { } __value1 && oauth2 != null)
            {
                return oauth2(__value1);
            }
            else if (Ldap is { } __value2 && ldap != null)
            {
                return ldap(__value2);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Phoenix.LocalUserData>? local = null,

            global::System.Action<global::Phoenix.OAuth2UserData>? oauth2 = null,

            global::System.Action<global::Phoenix.LDAPUserData>? ldap = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Local is { } __value0)
            {
                local?.Invoke(__value0);
            }
            else if (Oauth2 is { } __value1)
            {
                oauth2?.Invoke(__value1);
            }
            else if (Ldap is { } __value2)
            {
                ldap?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Phoenix.LocalUserData>? local = null,
            global::System.Action<global::Phoenix.OAuth2UserData>? oauth2 = null,
            global::System.Action<global::Phoenix.LDAPUserData>? ldap = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Local is { } __value0)
            {
                local?.Invoke(__value0);
            }
            else if (Oauth2 is { } __value1)
            {
                oauth2?.Invoke(__value1);
            }
            else if (Ldap is { } __value2)
            {
                ldap?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Local,
                typeof(global::Phoenix.LocalUserData),
                Oauth2,
                typeof(global::Phoenix.OAuth2UserData),
                Ldap,
                typeof(global::Phoenix.LDAPUserData),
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
        public bool Equals(User2 other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Phoenix.LocalUserData?>.Default.Equals(Local, other.Local) &&
                global::System.Collections.Generic.EqualityComparer<global::Phoenix.OAuth2UserData?>.Default.Equals(Oauth2, other.Oauth2) &&
                global::System.Collections.Generic.EqualityComparer<global::Phoenix.LDAPUserData?>.Default.Equals(Ldap, other.Ldap)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(User2 obj1, User2 obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<User2>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(User2 obj1, User2 obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is User2 o && Equals(o);
        }
    }
}
