using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace ContactUser
{
    public class DisplayMenu
    {
      public static void MenuDisplay()
        {
            int choice;
            do
            {
                Console.WriteLine("Select Option:\n1.Select User\n2.Exit");
                choice= int.Parse(Console.ReadLine());
                switch (choice)
                {
                    case 1:
                        Console.WriteLine("You have selected Users Option");

                        DisplayOperations.UserOperations();


                     break;
                  

            


                }

            }
            while (choice !=2);
            
            

        }



    }
}
