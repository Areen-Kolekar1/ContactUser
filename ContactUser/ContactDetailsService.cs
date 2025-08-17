using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContactUser
{
    internal class ContactDetailsService
    {
        public void addcontactdetails()
        {
            SqlConnection connection = null;

            string connectstring = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=contactuser;Integrated Security=True;Connect Timeout=30";

            connection = new SqlConnection(connectstring);

            connection.Open();

            Console.WriteLine("Enter Contact ID:");
            int cid = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter Type:");
            string type = Console.ReadLine();

            Console.WriteLine("Enter Number or Email:");
            string numemail = Console.ReadLine();

            string insertquery6 = "insert into contact_details values(@coid,@typevalue,@numbervalue)";
            SqlCommand cmd6 = new SqlCommand(insertquery6, connection);
            SqlParameter coidparameter = new SqlParameter("@coid", cid);
            SqlParameter typeparameter = new SqlParameter("@typevalue", type);
            SqlParameter numemailparameter = new SqlParameter("@numbervalue", numemail);

            cmd6.Parameters.Add(coidparameter);
            cmd6.Parameters.Add(typeparameter);
            cmd6.Parameters.Add(numemailparameter);

            cmd6.ExecuteNonQuery();

        }

        public void viewcontactdetails()
        {
            SqlConnection connection = null;

            string connectstring = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=contactuser;Integrated Security=True;Connect Timeout=30";

            connection = new SqlConnection(connectstring);

            connection.Open();

        }


    }
}
