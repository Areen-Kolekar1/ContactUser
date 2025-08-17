using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContactUser
{
    public class DisplayOperations
    {
        public static void UserOperations()
        {
            Console.WriteLine("Enter choice \n1.AddUser\n2.Display User\n3.Select User");
            int choice = int.Parse(Console.ReadLine());
            switch (choice)
            {

                case 1:

                    UsersService.adduser();
                    
                    break;

                    case 2:

                    UsersService.viewuser();

                    break;

                    case 3:
                    UsersService.selectuser();
                    break;
            }
        }

    }
}
