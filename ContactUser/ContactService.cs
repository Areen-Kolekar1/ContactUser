using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContactUser
{
    public class ContactService
    {
        public static void addcontact(int userid)
        {

            SqlConnection connection = null;

            string connectstring = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=contactuser;Integrated Security=True;Connect Timeout=30";

            connection = new SqlConnection(connectstring);

            connection.Open();

            Console.WriteLine("Enter Contact ID:");
            int contactid = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter First Name:");
            string fname = Console.ReadLine();

            Console.WriteLine("Enter Last Name:");
            string lname = Console.ReadLine();

            Console.WriteLine("Is Active?");
            int active = int.Parse(Console.ReadLine());

            //Console.WriteLine("Enter User Id:");
            //int userid = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter Contact Number:");
            int contactnumber = int.Parse(Console.ReadLine());

            string insertquery2 = "Insert into contact values(@cid,@fn,@ln,@ac,@uid,@cn)";
            SqlCommand cmd2 = new SqlCommand(insertquery2, connection);

            SqlParameter cidparameter = new SqlParameter("@cid", contactid);
            SqlParameter fnameparameter = new SqlParameter("@fn", fname);
            SqlParameter lnameparameter = new SqlParameter("@ln", lname);
            SqlParameter acparameter = new SqlParameter("@ac", active);
            SqlParameter uidparameter = new SqlParameter("@uid", userid);
            SqlParameter cnparameter = new SqlParameter("@cn", contactnumber);

            cmd2.Parameters.Add(cidparameter);
            cmd2.Parameters.Add(fnameparameter);
            cmd2.Parameters.Add(lnameparameter);
            cmd2.Parameters.Add(acparameter);
            cmd2.Parameters.Add(uidparameter);
            cmd2.Parameters.Add(cnparameter);

            cmd2.ExecuteNonQuery();

            Console.WriteLine("Data Entered Successfully");

        }


        public static void updatecontact(int userid)
        {

            SqlConnection connection = null;

            string connectstring = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=contactuser;Integrated Security=True;Connect Timeout=30";

            connection = new SqlConnection(connectstring);

            connection.Open();

            Console.WriteLine("Enter Id");
            int id = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter Contact Number");
            int nummber = int.Parse(Console.ReadLine());

            string query4 = "update contact set contact_number=@contact_number where  contact_id=@contact_id and user_id@uid";
            SqlCommand cmd4 = new SqlCommand(query4, connection);
            SqlParameter idparam = new SqlParameter("@contact_id", id);
            SqlParameter contactparam = new SqlParameter("@contact_number", nummber);
            SqlParameter uidparam = new SqlParameter("@contact_uid", userid);
            cmd4.Parameters.Add(idparam);
            cmd4.Parameters.Add(contactparam);
            cmd4.Parameters.Add(uidparam);
            



            cmd4.ExecuteNonQuery();
            Console.WriteLine("Table updated successfully..!!!");
        }


        public static void deletecontact(int userid)
        {
            SqlConnection connection = null;

            string connectstring = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=contactuser;Integrated Security=True;Connect Timeout=30";

            connection = new SqlConnection(connectstring);

            connection.Open();

            Console.WriteLine("Enter Contact Id you want to delete:");
            int id2 = int.Parse(Console.ReadLine());

            string query5 = "Delete from contact where contact_id=@contact and user_id=@uid";
            SqlCommand cmd5 = new SqlCommand(query5, connection);
            SqlParameter cidparameter = new SqlParameter("@contact", id2);
            SqlParameter uidparameter = new SqlParameter("@uid",userid);
            cmd5.Parameters.Add(cidparameter);
            cmd5.Parameters.Add(uidparameter);

            cmd5.ExecuteNonQuery();
            Console.WriteLine("Data Deleted Successfully");
        }


        public static void viewcontact(int userid)
        {
            SqlConnection connection = null;

            string connectstring = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=contactuser;Integrated Security=True;Connect Timeout=30";

            connection = new SqlConnection(connectstring);

            connection.Open();

            string query7 = "select * from contact where user_id=@uid";
            SqlCommand cmd7 = new SqlCommand(query7, connection);
            SqlParameter uidparameter = new SqlParameter("@uid",userid);
            cmd7.Parameters.Add(uidparameter);

            SqlDataReader read = cmd7.ExecuteReader();

            while (read.Read())
            {
                Console.WriteLine("Contact ID:"+read.GetInt32(0));
                Console.WriteLine("First Name:"+read.GetString(1));
                Console.WriteLine("Last Name:"+read.GetString(2));
                Console.WriteLine("Is ACtive:"+read.GetBoolean(3));
                Console.WriteLine("User ID:"+read.GetInt32(4));
                Console.WriteLine("Contact Number:"+read.GetInt32(5));

            }
        }
    }
}
