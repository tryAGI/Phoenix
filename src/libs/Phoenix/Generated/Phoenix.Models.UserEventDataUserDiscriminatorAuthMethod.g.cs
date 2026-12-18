
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum UserEventDataUserDiscriminatorAuthMethod
    {
        /// <summary>
        ///
        /// </summary>
        Ldap,
        /// <summary>
        ///
        /// </summary>
        Local,
        /// <summary>
        ///
        /// </summary>
        Oauth2,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UserEventDataUserDiscriminatorAuthMethodExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UserEventDataUserDiscriminatorAuthMethod value)
        {
            return value switch
            {
                UserEventDataUserDiscriminatorAuthMethod.Ldap => "LDAP",
                UserEventDataUserDiscriminatorAuthMethod.Local => "LOCAL",
                UserEventDataUserDiscriminatorAuthMethod.Oauth2 => "OAUTH2",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UserEventDataUserDiscriminatorAuthMethod? ToEnum(string value)
        {
            return value switch
            {
                "LDAP" => UserEventDataUserDiscriminatorAuthMethod.Ldap,
                "LOCAL" => UserEventDataUserDiscriminatorAuthMethod.Local,
                "OAUTH2" => UserEventDataUserDiscriminatorAuthMethod.Oauth2,
                _ => null,
            };
        }
    }
}