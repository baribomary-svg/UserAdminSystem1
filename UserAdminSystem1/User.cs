using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserAdminSystem1
{
    internal class User
    {
        private string user_id;
        protected string user_password;

        public User(string id, string pass)
        {
            user_id = id;
            user_password = pass;
        }

        public bool verifyLogin(string id, string pass)
        {
            return user_id == id && user_password == pass;
        }

        public virtual void updatePassword(string newPassword)
        {
            user_password = newPassword;
        }
    }
}
