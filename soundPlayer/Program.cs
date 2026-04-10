using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace soundPlayer
{
    public class Program
    {
        static void Main(string[] args)
        {
            // 1. Play the voice greeting first
            playNow sound = new playNow();

            // 2. Then display the ASCII logo
            Logo logo = new Logo();

           

            {//start main method

                //creating an instance for the class prompt_user 
                //with an object name collect_name
                prompt_user collect_name = new prompt_user();
                //call the welcome method
                collect_name.DisplayWelcomeMessage();
                collect_name.asking_name();

                //instance for the class ai_response
                //with an object name chatting chatting
                chats chatting = new chats();

                string name = collect_name.return_name();
                chatting.ai_chats(name);
                // get the returned of the class
            }//end of main method

        }
    }
}
