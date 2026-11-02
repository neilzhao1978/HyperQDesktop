using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dataMasker
{
    internal class ResponseData
    {
        public bool Success { get; set; }
        public object Description { get; set; }
        public object ErrorCode { get; set; }
        public bool Result { get; set; }
        public int DataCount { get; set; }
        public object RequestName { get; set; }
        public int TotalNumber { get; set; }
        public int TotalPage { get; set; }
        public object Token { get; set; }
        public List<string> Data { get; set; }
    }
}
