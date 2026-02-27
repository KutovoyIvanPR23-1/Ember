using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace Practika
{
    public class checkUsercs
    {
        public string login { get; set; }

        public bool IsAdmin { get; }

        public string Status => IsAdmin ? "Admin" : "User";

        public checkUsercs(string login, bool isAdmin)
        {
            login = login.Trim();
            IsAdmin = isAdmin;
        }
    }
}
