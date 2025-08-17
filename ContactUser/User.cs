using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContactUser
{
    public class User
    {

        public int Uid { get; set; }

        public string Fname { get; set; }

        public string Lname { get; set; }

        public Boolean IsAdmin { get; set; }

        public Boolean IsActive {  get; set; }


        public User(int uid, string fname,string lname, Boolean isAdmin,Boolean isActive) 
        {
        
            Uid = uid;
            Fname = fname;
            Lname = lname;
            IsAdmin = isAdmin;
            IsActive = isActive;

        
        }



    }
}
