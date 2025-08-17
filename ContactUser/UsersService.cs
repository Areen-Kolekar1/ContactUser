using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContactUser
{
    public class UsersService
    {
        public static void adduser()
        {

            SqlConnection connection = null;

            string connectstring = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=contactuser;Integrated Security=True;Connect Timeout=30";

            connection = new SqlConnection(connectstring);

            connection.Open();

            Console.WriteLine("Enter User ID:");
            int userid = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter First Name:");
            string fname = Console.ReadLine();

            Console.WriteLine("Enter Last Name:");
            string lname = Console.ReadLine();

            Console.WriteLine("Is Admin?");
            int admin = int.Parse(Console.ReadLine());

            Console.WriteLine("Is Active?");
            int active = int.Parse(Console.ReadLine());

            string insertquery = "INSERT INTO users (user_id, f_name, l_name, isAdmin, isActive) " + "VALUES (@id,@fn,@ln,@ad,@ac)"; ;
            SqlCommand cmd = new SqlCommand(insertquery, connection);

            SqlParameter idparameter = new SqlParameter("@id", userid);
            SqlParameter fnameparameter = new SqlParameter("@fn", fname);
            SqlParameter lnameparameter = new SqlParameter("@ln", lname);
            SqlParameter adminparameter = new SqlParameter("@ad", admin);
            SqlParameter activeparameter = new SqlParameter("@ac", active);
            cmd.Parameters.Add(idparameter);
            cmd.Parameters.Add(fnameparameter);
            cmd.Parameters.Add(lnameparameter);
            cmd.Parameters.Add(adminparameter);
            cmd.Parameters.Add(activeparameter);

            cmd.ExecuteNonQuery();

            Console.WriteLine("Data Entered Succesfully");


        }

        public static void viewuser()
        {
            SqlConnection connection = null;

            string connectstring = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=contactuser;Integrated Security=True;Connect Timeout=30";

            connection = new SqlConnection(connectstring);

            connection.Open();

            string query3 = "select * from users";
            SqlCommand cmd3 = new SqlCommand(query3, connection);

            SqlDataReader read = cmd3.ExecuteReader();

            while (read.Read())
            {
                Console.WriteLine("User ID is:" + read.GetInt32(0));
                Console.WriteLine("First Name:" + read.GetString(1));
                Console.WriteLine("Last Name:" + read.GetString(2));
                Console.WriteLine("Is Admin?:" + read.GetBoolean(3));
                Console.WriteLine("Is Active?:" + read.GetBoolean(4));
                Console.WriteLine("\n");

            }
            read.Close();


        }

        public static void selectuser()
        {
            SqlConnection connection = null;

            string connectstring = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=contactuser;Integrated Security=True;Connect Timeout=30";

            connection = new SqlConnection (connectstring);

            connection.Open();

            Console.WriteLine("Enter Your User ID:");

            int userid = int.Parse(Console.ReadLine());

            int option;

            do
            {

                Console.WriteLine("Select Option for Contact:\n1.Add\n2.View\n3.Update\n4.Delete\n5.Exit");

                option = int.Parse(Console.ReadLine());

                switch (option)
                {
                    case 1:
                        ContactService.addcontact(userid);

                        break;
                    case 2:
                        ContactService.viewcontact(userid);
                        break;
                    case 3:
                        ContactService.updatecontact(userid);
                        break;
                    case 4:
                        ContactService.deletecontact(userid);
                        break;
                }
            }
            while (option!=5);


            



        }



    }
}
