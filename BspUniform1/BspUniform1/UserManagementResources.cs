using System.Resources;

namespace BspUniform1
{
    internal static class UserManagementResources
    {
        private static readonly ResourceManager Resources =
            new ResourceManager("BspUniform1.UserManagementResources", typeof(UserManagementResources).Assembly);

        internal static string Get(string name)
        {
            return Resources.GetString(name);
        }
    }
}
