using System;
using System.Collections.Generic;
using System.Text;

namespace BspUniform1
{
    class User
    {
        private string telNum;
        private string role;
        public string TelNum
        {
            get
            {
                return telNum;
            }
            set
            {
                telNum = value;
            }
        }
        public string Role
        {
            get
            {
                return role;
            }
            set
            {
                role = value;
            }
        }

        // The user's 用户签名图片 as user.db stores it (relative to user.db, see
        // UserImageStore); empty when the user has none.
        public string ImagePath { get; set; } = "";

        // What the user typed to log in (登录名). TelNum holds the 用户名, the name shown.
        public string LoginName { get; set; } = "";

        public User(string telNum, string role)
        {
            this.telNum = telNum;
            this.role = role;
        }

        public User()
        {
        }

        public override bool Equals(object obj)
        {
            return obj is User user &&
                   telNum == user.telNum &&
                   role == user.role;
        }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        public override string ToString()
        {
            string temp = "telNum: {0}, role: {1}";
            return string.Format(temp, telNum, role); 
        }
    }
}
