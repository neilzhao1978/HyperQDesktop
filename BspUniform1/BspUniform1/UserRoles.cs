using System;

namespace BspUniform1
{
    // The user roles. user.db stores the code (admin / doctor / nurse / other), which the
    // launcher checks (Setting: IsAdmin) and publishes in the login session; the user
    // editor shows the Chinese name.
    internal sealed class UserRole
    {
        internal UserRole(string code, string name)
        {
            Code = code;
            Name = name;
        }

        internal string Code { get; }
        internal string Name { get; }

        // The combo box shows ToString().
        public override string ToString()
        {
            return Name;
        }
    }

    internal static class UserRoles
    {
        internal static readonly UserRole[] Standard =
        {
            new UserRole("admin", "管理员"),
            new UserRole("doctor", "医生"),
            new UserRole("nurse", "护士"),
            new UserRole("other", "其他")
        };

        // The standard role with this code, or a role showing the code itself for a value
        // the list does not know (a database edited by hand or by an older version).
        internal static UserRole Find(string code)
        {
            string trimmed = (code ?? "").Trim();
            foreach (UserRole role in Standard)
            {
                if (string.Equals(role.Code, trimmed, StringComparison.OrdinalIgnoreCase))
                {
                    return role;
                }
            }
            return new UserRole(trimmed, trimmed);
        }

        internal static bool IsAdmin(string code)
        {
            return string.Equals((code ?? "").Trim(), "admin", StringComparison.OrdinalIgnoreCase);
        }

        internal static string DisplayName(string code)
        {
            return Find(code).Name;
        }
    }
}
