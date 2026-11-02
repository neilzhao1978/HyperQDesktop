using System;
using System.Collections.Generic;
using System.Text;

namespace BspUniform1
{
    class User
    {
        private string name;
        private string role;
        public string Name
        {
            get
            {
                return name;
            }
            set
            {
                name = value;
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

        public User(string telNum, string role)
        {
            this.name = telNum;
            this.role = role;
        }

        public User()
        {
        }

        public override bool Equals(object obj)
        {
            return obj is User user &&
                   name == user.name &&
                   role == user.role;
        }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        public override string ToString()
        {
            string temp = "telNum: {0}, role: {1}";
            return string.Format(temp, name, role); 
        }
    }
}
