using System;
using System.Collections;

namespace soundPlayer
{
    public class chats
    {
        // Global arrays
        ArrayList answers = new ArrayList();
        ArrayList ignoring = new ArrayList();

        public void ai_chats(string name)
        {
            // --- ANSWERS: keyword|response format ---
            answers.Add("password|Use a strong password that is at least 8 characters long, includes uppercase and lowercase letters, numbers, and special symbols. Never reuse passwords across different sites.");
            answers.Add("passwords|Use a strong password that is at least 8 characters long, includes uppercase and lowercase letters, numbers, and special symbols. Never reuse passwords across different sites.");
            answers.Add("phishing|Phishing is when attackers send fake emails or messages to trick you into giving personal info. Never click on suspicious links or attachments from unknown senders.");
            answers.Add("link|Be careful with links in emails or messages. Hover over a link to check its real destination before clicking. If it looks suspicious, do not click it.");
            answers.Add("browsing|For safe browsing: always look for HTTPS in the website address, avoid downloading files from unknown sites, and keep your browser updated.");
            answers.Add("safe|For safe browsing: always look for HTTPS in the website address, avoid downloading files from unknown sites, and keep your browser updated.");
            answers.Add("https|HTTPS means the website encrypts your connection. Always check for HTTPS before entering personal information on any website.");
            answers.Add("malware|Malware is malicious software designed to damage or gain unauthorised access to your device. Always use antivirus software and avoid downloading files from unknown sources.");
            answers.Add("virus|A computer virus is a type of malware that spreads by attaching itself to files. Keep your antivirus software up to date to protect your device.");
            answers.Add("firewall|A firewall monitors and controls incoming and outgoing network traffic. It acts as a barrier between your device and potential threats from the internet.");
            answers.Add("2fa|Two-factor authentication (2FA) adds an extra layer of security by requiring a second form of verification beyond just your password. Always enable it where possible.");
            answers.Add("authentication|Two-factor authentication (2FA) adds an extra layer of security by requiring a second form of verification beyond just your password. Always enable it where possible.");
            answers.Add("privacy|Protect your privacy online by limiting what personal information you share, reviewing app permissions, and using strong privacy settings on social media.");
            answers.Add("social|Be careful about what you share on social media. Cybercriminals can use personal information to target you with scams or identity theft.");
            answers.Add("scam|Scams often promise something too good to be true. If you receive an unexpected prize, offer, or urgent request for money or personal info, it is likely a scam.");
            answers.Add("purpose|I am a Cybersecurity Awareness Chatbot. I can help you learn about staying safe online, including password safety, phishing, safe browsing, and more.");
            answers.Add("ask|You can ask me about: passwords, phishing, safe browsing, malware, firewalls, two-factor authentication, privacy, and online scams.");
            answers.Add("hello|Hello! I am your Cybersecurity Awareness Assistant. How can I help you stay safe online today?");
            answers.Add("hi|Hello! I am your Cybersecurity Awareness Assistant. How can I help you stay safe online today?");
            answers.Add("help|You can ask me about: passwords, phishing, safe browsing, malware, firewalls, two-factor authentication, privacy, and online scams.");

            // --- STOPWORDS ---
            ignoring.Add("what"); ignoring.Add("is"); ignoring.Add("about");
            ignoring.Add("a"); ignoring.Add("above"); ignoring.Add("across");
            ignoring.Add("after"); ignoring.Add("again"); ignoring.Add("all");
            ignoring.Add("also"); ignoring.Add("am"); ignoring.Add("an");
            ignoring.Add("and"); ignoring.Add("any"); ignoring.Add("are");
            ignoring.Add("as"); ignoring.Add("at"); ignoring.Add("be");
            ignoring.Add("been"); ignoring.Add("but"); ignoring.Add("by");
            ignoring.Add("can"); ignoring.Add("could"); ignoring.Add("did");
            ignoring.Add("do"); ignoring.Add("does"); ignoring.Add("for");
            ignoring.Add("from"); ignoring.Add("had"); ignoring.Add("has");
            ignoring.Add("have"); ignoring.Add("he"); ignoring.Add("her");
            ignoring.Add("here"); ignoring.Add("him"); ignoring.Add("his");
            ignoring.Add("how"); ignoring.Add("i"); ignoring.Add("if");
            ignoring.Add("in"); ignoring.Add("it"); ignoring.Add("its");
            ignoring.Add("me"); ignoring.Add("my"); ignoring.Add("no");
            ignoring.Add("not"); ignoring.Add("of"); ignoring.Add("on");
            ignoring.Add("or"); ignoring.Add("our"); ignoring.Add("out");
            ignoring.Add("should"); ignoring.Add("so"); ignoring.Add("some");
            ignoring.Add("that"); ignoring.Add("the"); ignoring.Add("their");
            ignoring.Add("them"); ignoring.Add("then"); ignoring.Add("there");
            ignoring.Add("these"); ignoring.Add("they"); ignoring.Add("this");
            ignoring.Add("to"); ignoring.Add("too"); ignoring.Add("up");
            ignoring.Add("us"); ignoring.Add("was"); ignoring.Add("we");
            ignoring.Add("were"); ignoring.Add("will"); ignoring.Add("with");
            ignoring.Add("would"); ignoring.Add("you"); ignoring.Add("your");
            ignoring.Add("yours"); ignoring.Add("yourself"); ignoring.Add("tell");
            ignoring.Add("me"); ignoring.Add("give"); ignoring.Add("more");
            ignoring.Add("please"); ignoring.Add("know"); ignoring.Add("want");

            // Chat loop
            string asking = string.Empty;
            do
            {
                Console.Write(name + " : ");
                asking = Console.ReadLine();

            } while (end_chat(asking));
        }

        private Boolean end_chat(string question)
        {
            // Handle null or empty input
            if (string.IsNullOrWhiteSpace(question))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("ChatBot: I didn't quite understand that. Could you rephrase?");
                Console.ResetColor();
                return true;
            }

            if (question.ToLower() == "exit")
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("ChatBot: Stay safe online! Goodbye " + "!");
                Console.ResetColor();
                return false;
            }

            string[] find_words = question.Split(' ');
            bool found = false;

            foreach (string words in find_words)
            {
                if (ignoring.Contains(words.ToLower()))
                    continue;

                foreach (string entry in answers)
                {
                    // Split keyword|response
                    string[] parts = entry.ToString().Split('|');
                    if (parts.Length == 2)
                    {
                        string keyword = parts[0];
                        string response = parts[1];

                        if (words.ToLower().Contains(keyword) || keyword.Contains(words.ToLower()))
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("ChatBot: " + response);
                            Console.ResetColor();
                            found = true;
                            break;
                        }
                    }
                }
                if (found) break;
            }

            // Default fallback
            if (!found)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("ChatBot: I didn't quite understand that. Could you rephrase?");
                Console.ResetColor();
            }

            return true;
        }
    }
}