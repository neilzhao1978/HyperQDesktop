using System;
using System.Collections.Generic;
using System.Text;

namespace BspUniform1
{
    public class OrgItem
    {
        public string orgUuid { get; set; }

        public string name { get; set; }

        public int longitude { get; set; }

        public int latitude { get; set; }

        public string activated { get; set; }

        public string address { get; set; }

        public string workingHour { get; set; }

        public int capacity { get; set; }

        public string relatedChannel { get; set; }
    }



    public class JsonReturnRoot<T>
    {

        public string success { get; set; }

        public string description { get; set; }

        public string errorCode { get; set; }

        public string result { get; set; }

        public int dataCount { get; set; }

        public string requestName { get; set; }

        public int totalNumber { get; set; }

        public int totalPage { get; set; }

        public string token { get; set; }

        public List<T> data { get; set; }
    }


    public class Datum
    {
        public string userTeleNum { get; set; }
        public object name { get; set; }
        public string role { get; set; }
        public string orgId { get; set; }
        public object userInfo { get; set; }
        public object userMedHistory { get; set; }
        public Medorganization medOrganization { get; set; }
        public object[] userExams { get; set; }
        public object userAfterExam { get; set; }
    }

    public class Medorganization
    {
        public string orgUuid { get; set; }
        public string name { get; set; }
        public float longitude { get; set; }
        public float latitude { get; set; }
        public bool activated { get; set; }
        public string address { get; set; }
        public string workingHour { get; set; }
        public int capacity { get; set; }
        public string relatedChannel { get; set; }
    }



}
