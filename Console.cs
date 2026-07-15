using System;
using System.Threading;
using System.Collections;
using System.Collections.Generic; // Defines C# Library usage
class Program // Define Class
{
    static bool Continue = true; // Boolean to keep the program running, set to false to exit the program
    static string Path = "PC|A|USER1"; // Path of the current directory, used for the command prompt, Currently cosmetic only, but will be used for file management in the future
    static string ExtraContent1 = ""; // Extra content for commands, used for commands that require additional input, such as PRINT and RUN
    static List<string> Files = new List<string> {"DEBUG.EXE ","TWEET.EXE ","COMMUNIST MANIFESTO ","DND.EXE ","SKILLCHECK.EXE ","COMPOUNDINTEREST.EXE", "YBOX.EXE "}; // List of "Files"
    static List<string> YboxNames = new List<string> {"TestUser"}; // List of "Ybox" names, used for the Ybox program, currently unused   
    static List<string> YboxPasswords = new List<string> {"TestPassword"}; // List of "Ybox" Passwords, used for the Ybox program, currently unused   
    static string[] Cmds = { // List of commands, used for the command prompt
"HELP", // 0
"PRINT", // 1
"TEST", // 2
"DIR", // 3
"RUN", // 4
"DEL", // 5
"EXIT", // 6
"FORMAT", // 7
};

static string[] HelpContext = // Context for the help command, to be displayed when the user types HELP
    {
        ": Displays This Message", // 0
        " <Message>: Prints Message To Console", // 1
        ": Runs A Test Function", // 2
        ": Displays All Files In Current Directory", // 3
        " <File>: Runs The File If It Is An Executable", // 4
        " <File>: Deletes The File From The Current Directory", // 5
        ": Exits The Program", // 6
        ": Formats All Drives" // 7
    };
    static void Main() // MAIN FUNCTION THAT RUNS ON RUN, PLEASE DONT EDIT THIS UNLESS YOU KNOW WHAT YOU ARE DOING, IT WILL BREAK THE PROGRAM
    {
        while (Continue == true)
        {
            string BaseCmd = ReceiveCommand(Path); // Receives the command from the user, and returns it as a Uppercase string
            string UserCommand = BaseCmd.Substring(0, BaseCmd.IndexOf(" ")); 
            string ExtraContent1 = BaseCmd.Substring(BaseCmd.IndexOf(" ") + 1); // All of this basically splits the string in half between the base command and the "Extra content" which is the extra content for commands, used for commands that require additional input, such as PRINT and RUN

            if (UserCommand == Cmds[0]) // If checks for every input, if ur command doesnt work add it here as a function
            {
                HELP();
                Console.WriteLine(" ");
            }
            else if (UserCommand == Cmds[1])
            {
                PRINT(ExtraContent1);
                Console.WriteLine(" ");
            }
            else if (UserCommand == Cmds[7])
            {
                FORMAT();
                Console.WriteLine(" ");
            }
            else if (UserCommand == Cmds[6])
            {
                EXIT();
                Console.WriteLine(" ");
            }
            else if (UserCommand == Cmds[2])
            {
                TEST();
                Console.WriteLine(" ");
            }
            else if (UserCommand == Cmds[3])
            {
                DIR(Files);
                Console.WriteLine(" ");
            }
            else if (UserCommand == Cmds[5])
            {
                DEL(ExtraContent1, Files);
                Console.WriteLine(" ");
            }
            else if (UserCommand == Cmds[4])
            {
                RUN(ExtraContent1, Files);
                Console.WriteLine(" ");
            }
        }
    } // End of main program loop

    static string ReceiveCommand(string Path) // Receives the command from the user, and returns it as a Uppercase string
    {
        Console.WriteLine(Path + ": ");
        Console.WriteLine(" ");
        return (Console.ReadLine().ToUpper() + " ");
    }

    static void HELP() // Displays the help message, which is a list of all commands and their descriptions
    {
        Console.WriteLine("Available Commands:");
        for (int L = 0; L < Cmds.Length; L++){ Console.WriteLine(Cmds[L] + HelpContext[L]); }
    }

    static void PRINT(string ExtraContent1){ // Prints the message to the console, used for testing and debugging
        Console.WriteLine(ExtraContent1);
    }

    static bool YNCheck(){ //   Asks the user for a yes or no response, and returns true or false based on the response
        Console.WriteLine("Are You Sure? (Y/N)");
        string response = Console.ReadLine().ToUpper();
        if(response == "Y" || response == "YES"){
            return true;}
        else{
        Console.WriteLine("Operation Aborted.");
        return false;
        }
    }

    static void FORMAT(){if(YNCheck() == true){ // Formats all drives and leaves the program in a non-functional state, use with caution (Joke)
    Console.WriteLine("FORMATTING.");
    Thread.Sleep(1000);
    Console.WriteLine("FORMATTING..");
    Thread.Sleep(1000);
    Console.WriteLine("FORMATTING...");
    Thread.Sleep(1000);
    Console.WriteLine("FORMATTING....");
    Thread.Sleep(1000);
    Console.WriteLine("FORMATTING.....");
    Thread.Sleep(1000);
    Console.WriteLine("FORMATTING......");
    Thread.Sleep(1000);
    Console.WriteLine("FORMATTING.......");
    Thread.Sleep(1000);
    Console.WriteLine("FORMATTING........");
    Thread.Sleep(1000);
    Console.WriteLine("FORMATTING.........");
    Thread.Sleep(1000);
    Console.WriteLine("All Drives Formatted, Have a nice day ^w^");
    Environment.Exit(67);
    }
    else{}}
     static void EXIT(){if(YNCheck() == true){ // Exits the program
    Console.WriteLine("Exiting...");
    Environment.Exit(67);
    }
    }

    static void TEST(){ // Test function, used for testing and debugging
        Console.WriteLine("TEST");
    }

    static void DIR(List<string> Files) // Displays all files in the current directory
    {
        for (int i = 0; i < Files.Count ; i++)
        {
            Console.WriteLine(Files[i]);
        }
    }

    static void DEL(string ExtraContent1, List<string> Files) // Deletes the file from the current directory, if it exists
    {
        if (Files.Contains(ExtraContent1)){
            if(YNCheck() == true){
                Files.Remove(ExtraContent1);
                Console.WriteLine("File Deleted.");
            }
        }
        else{
            Console.WriteLine("File Not Found.");
        }
    }
    static void TweetReplies() // Displays a random tweet reply, used for testing and debugging
    {
        Random rng = new Random();
        int dice = rng.Next(1, 7);
        string speech = "";
        if(dice == 1){speech = "Based Opinion, 10/10";}
        if(dice == 2){speech = "BOOOO, THIS IS MISANDRY, CANCEL HIM!!";}
        if(dice == 3){speech = "ELON MUSK WOULD AGREE!";}
        if(dice == 4){speech = "ISRAELI MOSSAD OPERATIVE!!!";}
        if(dice == 5){speech = "First!";}
        if(dice == 6){speech = "I approve this message.";}
        int dice2 = rng.Next(1, 7);
        string User = "";
        if(dice2 == 1){User = "@ElonMusk: ";}
        if(dice2 == 2){User = "@BillGates: ";}
        if(dice2 == 3){User = "@JeffBezos: ";}  
        if(dice2 == 4){User = "@BarackObama: ";}
        if(dice2 == 5){User = "@DonaldTrump: ";}
        if(dice2 == 6){User = "@NigelFarage: ";}
        Console.WriteLine(User + speech);
    }
    static void RUN(string ExtraContent1, List<string> Files) // Runs the file if it is an executable, if it exists
    {
        Console.WriteLine("Running: " + ExtraContent1 + "...");
        if (ExtraContent1 == "DEBUG.EXE " && Files.Contains("DEBUG.EXE ")){ // Template
            Console.WriteLine("Yep This Works Lol");
        }
         if (ExtraContent1 == "DND.EXE " && Files.Contains("DND.EXE ")){ // Game Program
            Random rng = new Random();
            List<string> Inventory = new List<string> {};
            List<string> Spells = new List<string> {};
            bool playing = true;
            Console.WriteLine("Welcome to the Spell Game Program ^w^");
            while(playing == true){
            Console.WriteLine("What would you like to do?");
            Console.WriteLine("1. Scavage for herbs");
            Console.WriteLine("2. Brew a potion");
            Console.WriteLine("3. Cast a spell");
            Console.WriteLine("4. Check Inventory");
            Console.WriteLine("5. Exit");
            string response = Console.ReadLine();
            if(response == "1")
                {
                double dice = Convert.ToDouble(rng.Next(1, 6));
                if(dice == 1){Console.WriteLine("You found a Dandelion!"); Inventory.Add("Dandelion");}
                if(dice == 2){Console.WriteLine("You found a Pipewort!"); Inventory.Add("Pipewort");}
                if(dice == 3){Console.WriteLine("You found a Snapdragon!"); Inventory.Add("Snapdragon");}
                if(dice == 4){Console.WriteLine("You found a Burdock!"); Inventory.Add("Burdock");}
                if(dice == 5){Console.WriteLine("You found a Ragwort!"); Inventory.Add("Ragwort");}
                if(dice == 6){Console.WriteLine("You found a Toadflex!"); Inventory.Add("Toadflex");}
                }
            if(response == "2")
                {
                Console.WriteLine("What would you like to brew?");
                Console.WriteLine("1. Teleportation Potion (Dandelion & Burdock)");
                Console.WriteLine("2. Protection Potion (Pipewort & Ragwort)");
                Console.WriteLine("3. Fireball Potion (Snapdragon & Toadflex)");
                string response2 = Console.ReadLine();
                if(response2 == "1")
                    {
                    if(Inventory.Contains("Dandelion") && Inventory.Contains("Burdock"))
                        {
                        Console.WriteLine("You Brewed a Teleportation Potion!");
                        Inventory.Remove("Dandelion");
                        Inventory.Remove("Burdock");
                        Spells.Add("Teleportation");
                        }
                    else{Console.WriteLine("You do not have the required ingredients!");}
                    }
                if(response2 == "2")
                    {
                    if(Inventory.Contains("Pipewort") && Inventory.Contains("Ragwort"))
                        {
                        Console.WriteLine("You Brewed a Protection Potion!");
                        Inventory.Remove("Pipewort");
                        Inventory.Remove("Ragwort");
                        Spells.Add("Protection");
                        }
                    else{Console.WriteLine("You do not have the required ingredients!");}
                    }
                if(response2 == "3")
                    {
                    if(Inventory.Contains("Snapdragon") && Inventory.Contains("Toadflex"))
                        {
                        Console.WriteLine("You Brewed a Fireball Potion!");
                        Inventory.Remove("Snapdragon");
                        Inventory.Remove("Toadflex");
                        Spells.Add("Fireball");
                        }
                    else{Console.WriteLine("You do not have the required ingredients!");}
                    }
                }
            if(response == "3")
                    {
                    Console.WriteLine("Your Spells:");
                    for(int i = 0; i < Spells.Count; i++)
                        {
                        Console.WriteLine(Spells[i]);
                        }
                    Console.WriteLine("What would you like to cast?");
                    string response3 = Console.ReadLine();
                    if(response3 == "Teleportation" && Spells.Contains("Teleportation"))
                        {
                        Console.WriteLine("You Cast Teleportation!");
                        Spells.Remove("Teleportation");
                        }
                    if(response3 == "Protection" && Spells.Contains("Protection"))
                        {
                        Console.WriteLine("You Cast Protection!");
                        Spells.Remove("Protection");
                        }
                    if(response3 == "Fireball" && Spells.Contains("Fireball"))
                        {
                        Console.WriteLine("You Cast Fireball!");
                        Spells.Remove("Fireball");
                        }
                    }
            if(response == "4")
                    {
                    Console.WriteLine("Your Inventory:");
                    for(int i = 0; i < Inventory.Count; i++)
                        {
                        Console.WriteLine(Inventory[i]);
                        }
                    }
            if(response == "5")
                    {
                    Console.WriteLine("Exiting Spell Game Program...");
                    playing = false;
                    }
        }
         }
        
        if (ExtraContent1 == "COMMUNIST MANIFESTO " && Files.Contains("COMMUNIST MANIFESTO ")){ // Text File
            Console.WriteLine("The Industrial Revolution and its consequences have been a disaster for the human race They have greatly increased the (Strings longer than this break the code)");
        }
        if (ExtraContent1 == "TWEET.EXE " && Files.Contains("TWEET.EXE ")){ // Twitter Program
            Console.WriteLine("Welcome To TWEET, Please Enter What your garbage opinion of the day is:");
            string r1 = Console.ReadLine() ?? string.Empty;
            int backup = r1.Length;
            int thing1 = 120;
            Console.WriteLine("Your Tweet Is: ");
            if (backup <= thing1)
            {
                Console.WriteLine(r1);
            }
            else
            {
                Console.WriteLine(r1.Substring(thing1));
                Console.WriteLine("Your Tweet Was Too Long, It Has Been Truncated To 120 Characters.");
            }
            Console.WriteLine("Waiting For Replies...");
            Thread.Sleep(5000);
            TweetReplies();
            Thread.Sleep(2500);
            TweetReplies();

        }
        if (ExtraContent1 == "SKILLCHECK.EXE " && Files.Contains("SKILLCHECK.EXE ")){ // Skill Check Program
            Random rng = new Random();
            Console.WriteLine("Welcome to the Skill Check Program ^w^");
            Console.WriteLine("Enter Your Skill Level: ");
            double skill = Convert.ToDouble(Console.ReadLine());
            double modifier = EvokeModifier(skill);
            Console.WriteLine("Enter The Roll required to Pass this check: ");
            double dm_value = Convert.ToDouble(Console.ReadLine());
            check_skill(skill, modifier, dm_value, rng);
        }
        if (ExtraContent1 == "COMPOUNDINTEREST.EXE " && Files.Contains("COMPOUNDINTEREST.EXE ")){ // Compound Interest Program
            CompoundInterest();
        }
        if (ExtraContent1 == "YBOX.EXE " && Files.Contains("YBOX.EXE ")){ // Ybox Program
            Ybox(ExtraContent1, YboxNames, YboxPasswords);
        }
        if (!Files.Contains(ExtraContent1)){{
            Console.WriteLine("File Not Found Or Is Not An Executable."); // Run if no file found / file is not executable via the implementation of the run command
        }
    }

    	static double EvokeModifier(double skill)
	{
	    if(skill < 2){return -5;}
	    if(skill < 4){return -4;}
	    if(skill < 6){return -3;}
	    if(skill < 8){return -2;}
	    if(skill < 10){return -1;}
	    if(skill < 12){return 0;}
	    if(skill < 14){return 1;}
	    if(skill < 16){return 2;}
	    if(skill < 18){return 3;}
	    if(skill < 20){return 4;}
	    else{return 5;}
	}
	
	static void check_skill(double skill, double modifier, double dm_value, Random rng)
    {
    double dice = Convert.ToDouble(rng.Next(1, 20));
    double number = modifier + dice;
    if(dice == 20){Console.WriteLine("Natural 20, Critical Success");}
    if(dice == 1){Console.WriteLine("Natural 1, Critical Failure");}
    if(number < dm_value){Console.WriteLine("Failed With: " + number);}
    if(number > dm_value){Console.WriteLine("Succeeded With: " + number);}
    if(number == dm_value){Console.WriteLine("Inconclusive Result with: " + number);}
    }
        static void CompoundInterest()
    {
        Console.WriteLine("Enter Your Balance: ");
        double balance = Convert.ToDouble(Console.ReadLine());
        
        Console.WriteLine("Enter Your APR (e.g., 1.05 for 5%): ");
        double interest = Convert.ToDouble(Console.ReadLine());
        
        Console.WriteLine("Enter Your Goal: ");
        double Goal = Convert.ToDouble(Console.ReadLine());
        
        double cbal = 0;
        
        for (int i = 0; cbal < Goal; i++)
        //for (int i = 0; i != 10000000000; i++) // Infinite Money Glitch Working 2027 (leave //'d')
        {
            double comp = Math.Pow(interest, i);
            cbal = Math.Round(balance * comp);
            Console.WriteLine("Year: " + i + " Your Current balance is: " + cbal);
            
        }
    }
        static void Ybox(string ExtraContent1, List<string> YboxNames, List<string> YboxPasswords) // Ybox Program, currently unused
        {
            bool exitnow = false;
            while (!exitnow)
            {
                Console.WriteLine("Welcome to Ybox, Please Enter Your Action: ");
                Console.WriteLine("1. Login");
                Console.WriteLine("2. Register");
                Console.WriteLine("3. Exit");
                string response = Console.ReadLine();
                bool loggedin = false;

                if (response == "1")
            {
                Console.WriteLine("Enter Your Username: ");
                string username = Console.ReadLine();
                Console.WriteLine("Enter Your Password: ");
                string password = Console.ReadLine();
                for (int i = 0; i < YboxNames.Count; i++)
                {
                    if(YboxNames[i] == username && YboxPasswords[i] == password)
                    {
                        Console.WriteLine("Login Successful!");
                        loggedin = true;
                        Console.WriteLine("Welcome to Ybox, " + username + "!");
                    }
                }
                if (loggedin == false)
                {
                    Console.WriteLine("Login Failed!");
                }
            }
            if (response == "2")
            {   
                Console.WriteLine("Enter Your Desired Username: ");
                string username = Console.ReadLine(); 
                if (YboxNames.Contains(username))
                {
                    Console.WriteLine("Username Already Taken!");
                    exitnow = true;
                }
                    else
                    {
                          Console.WriteLine("Enter Your Desired Password: ");
                        string password = Console.ReadLine();
                         YboxNames.Add(username);
                        YboxPasswords.Add(password);
                          Console.WriteLine("Registration Successful!");
                    }
            }
            if (response == "3")
            {
                Console.WriteLine("Exiting Ybox...");
                exitnow = true;
            }
            }


        }

}
}