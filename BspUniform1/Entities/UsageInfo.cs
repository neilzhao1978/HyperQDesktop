
using FreeSql.DataAnnotations;
using System;

namespace BspUniform1
{

    public class UsageInfo
    {
        [Column(IsIdentity = true, IsPrimary = true)]

        public string Id { get; set; }
        public DateTime LauchTime { get; set; }
        public string FileName { get; set; }
        public string Result { get; set; }
    }


}
