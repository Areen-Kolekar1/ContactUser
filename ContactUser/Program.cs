using System.Data.SqlClient;
using System.Data.SqlTypes;

namespace ContactUser
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");


            DisplayMenu.MenuDisplay();

            SqlConnection connection = null;

            string connectstring = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=contactuser;Integrated Security=True;Connect Timeout=30";

            connection = new SqlConnection(connectstring);

            connection.Open();

            Console.WriteLine("Connection Settled");

            //insert query

            //string insertquery = ("insert into users values(1,'Areen','Kolekar',1,1),(2,'Uday','Patil',0,1),(3,'Rohit','Devikar',1,0)");

            //SqlCommand cmd = new SqlCommand(insertquery, connection);

            //Console.WriteLine("Enter User ID:");
            //int userid = int.Parse(Console.ReadLine());

            //Console.WriteLine("Enter First Name:");
            //string fname = Console.ReadLine();

            //Console.WriteLine("Enter Last Name:");
            //string lname = Console.ReadLine();

            //Console.WriteLine("Is Admin?");
            //int admin = int.Parse(Console.ReadLine());

            //Console.WriteLine("Is Active?");
            //int active = int.Parse(Console.ReadLine());

            //string insertquery = "INSERT INTO users (user_id, f_name, l_name, isAdmin, isActive) " + "VALUES (@id,@fn,@ln,@ad,@ac)"; ;
            //SqlCommand cmd = new SqlCommand(insertquery,connection);

            //SqlParameter idparameter = new SqlParameter("@id", userid);
            //SqlParameter fnameparameter = new SqlParameter("@fn", fname);
            //SqlParameter lnameparameter = new SqlParameter("@ln",lname);
            //SqlParameter adminparameter = new SqlParameter("@ad",admin);
            //SqlParameter activeparameter = new SqlParameter("@ac",active);
            //cmd.Parameters.Add(idparameter);
            //cmd.Parameters.Add(fnameparameter);
            //cmd.Parameters.Add(lnameparameter);
            //cmd.Parameters.Add(adminparameter);
            //cmd.Parameters.Add(activeparameter);

            //cmd.ExecuteNonQuery();

            //Console.WriteLine("Data Entered Succesfully");

            //insert query for contact

            //Console.WriteLine("Enter Contact ID:");
            //int contactid = int.Parse(Console.ReadLine());

            //Console.WriteLine("Enter First Name:");
            //string fname = Console.ReadLine();

            //Console.WriteLine("Enter Last Name:");
            //string lname = Console.ReadLine();

            //Console.WriteLine("Is Active?");
            //int active = int.Parse(Console.ReadLine());

            //Console.WriteLine("Enter User Id:");
            //int userid = int.Parse(Console.ReadLine());

            //Console.WriteLine("Enter Contact Number:");
            //int contactnumber = int.Parse(Console.ReadLine());

            //string insertquery2 = "Insert into contact values(@cid,@fn,@ln,@ac,@uid,@cn)";
            //SqlCommand cmd2 = new SqlCommand(insertquery2,connection);

            //SqlParameter cidparameter = new SqlParameter("@cid", contactid);
            //SqlParameter fnameparameter = new SqlParameter("@fn", fname);
            //SqlParameter lnameparameter = new SqlParameter("@ln", lname);
            //SqlParameter acparameter = new SqlParameter("@ac", active);
            //SqlParameter uidparameter = new SqlParameter("@uid",userid);
            //SqlParameter cnparameter = new SqlParameter("@cn",contactnumber);

            //cmd2.Parameters.Add(cidparameter);
            //cmd2.Parameters.Add(fnameparameter);
            //cmd2.Parameters.Add(lnameparameter);
            //cmd2.Parameters.Add(acparameter);
            //cmd2.Parameters.Add(uidparameter);
            //cmd2.Parameters.Add(cnparameter);

            //cmd2.ExecuteNonQuery();


            //Console.WriteLine("Data Entered Successfully");




            //string query3 = "select u.f_name,c.contact_id,c.f_name,c.contact_number from contact c join users u on u.user_id=c.user_id;";
            //SqlCommand cmd3 = new SqlCommand(query3,connection);

            //SqlDataReader read = cmd3.ExecuteReader();

            //while (read.Read())
            //{
            //    Console.WriteLine("User is:" + read.GetString(0));
            //    Console.WriteLine("Contact ID:"+read.GetInt32(1));
            //    Console.WriteLine("Contact Name:"+read.GetString(2));
            //    Console.WriteLine("Contact Number:"+read.GetInt32(3));
            //    Console.WriteLine("\n");
                
            //}
            //read.Close();

            
            //update query



            //Console.WriteLine("Enter Id");
            //int id= int.Parse(Console.ReadLine());

            //Console.WriteLine("Enter Contact Number");
            //int nummber = int.Parse(Console.ReadLine());

            //string query4 = "update contact set contact_number=@contact_number where  contact_id=@contact_id;";
            //SqlCommand cmd4 = new SqlCommand(query4,connection);
            //SqlParameter idparam = new SqlParameter("@contact_id",id);
            //SqlParameter contactparam = new SqlParameter("@contact_number", nummber);
            //cmd4.Parameters.Add(idparam);
            //cmd4.Parameters.Add(contactparam);

            //cmd4.ExecuteNonQuery(); 
            //Console.WriteLine("Table updated successfully..!!!");

            //delete query

            //Console.WriteLine("Enter Contact Id you want to delete:");
            //int id2 = int.Parse(Console.ReadLine()) ;

            //string query5 = "Delete from contact where contact_id=@contact";
            //SqlCommand cmd5 = new SqlCommand(query5 ,connection);
            //SqlParameter cidparameter = new SqlParameter("@contact",id2);
            //cmd5.Parameters.Add(cidparameter);

            //cmd5.ExecuteNonQuery();
            //Console.WriteLine("Data Deleted Successfully");


            //query to insert value into contact_details:



            //Console.WriteLine("Enter Contact ID:");
            //int cid = int.Parse(Console.ReadLine());

            //Console.WriteLine("Enter Type:");
            //string type = Console.ReadLine();

            //Console.WriteLine("Enter Number or Email:");
            //string numemail = Console.ReadLine();

            //string insertquery6 = "insert into contact_details values(@coid,@typevalue,@numbervalue)";
            //SqlCommand cmd6 = new SqlCommand (insertquery6,connection);
            //SqlParameter coidparameter = new SqlParameter("@coid", cid);
            //SqlParameter typeparameter = new SqlParameter ("@typevalue", type);
            //SqlParameter numemailparameter = new SqlParameter("@numbervalue",numemail);
           
            //cmd6.Parameters.Add(coidparameter);
            //cmd6.Parameters.Add(typeparameter);
            //cmd6.Parameters.Add(numemailparameter);

            //cmd6.ExecuteNonQuery();

            







        }
    }
}
