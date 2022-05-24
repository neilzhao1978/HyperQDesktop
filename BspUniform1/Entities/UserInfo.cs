
using FreeSql.DataAnnotations;


namespace BspUniform1
{

    public class UserInfo
    {
        [Column(IsIdentity = true, IsPrimary = true)]

        public string Name { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }

    }
}
