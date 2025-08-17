using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContactUser
{
    public class Contact
    {
        public int Cid { get; set; }

        public string Fname { get; set; }

        public string Lname { get; set; }

        public Boolean IsActive { get; set; }

        public int Uid { get; set; }

        public int ContactNumber {  get; set; }


        public Contact(int cid,string fname,string lname,Boolean isActive,int uid,int contactNumber) 
        {
            Cid = cid;
            Fname = fname;
            Lname = lname;
            IsActive = isActive;
            Uid = uid;
            ContactNumber = contactNumber;
        
        }
    }
}
