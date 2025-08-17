using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContactUser
{
    public class ContactDetails
    {
        public int Id { get; set; }

        public string Type { get; set; }

        public string PhoneOREmail { get; set; }

        public ContactDetails(int id,string type,string phoneOREmail) 
        {
        
            Id = id;
            Type = type;
            PhoneOREmail = phoneOREmail;

        }


    }
}
