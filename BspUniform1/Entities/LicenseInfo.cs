
using FreeSql.DataAnnotations;
using System;

namespace BspUniform1
{
    public class LicenseInfo
    {
        public string Id { get; set; }
        public int Total { get; set; }
        public int Left { get; set; }
        public DateTime UpdateTime { get; set; }
        public string VerCode { get; set; }
    }
}
