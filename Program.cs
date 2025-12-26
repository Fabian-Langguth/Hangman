




using System.Xml;

MainMenu();


static void MainMenu()
{
    while (true)
    {


        Console.WriteLine("### HANGMAN ###");
        Console.WriteLine("--------------------");
        Console.WriteLine();
        Console.WriteLine("Wähle eine Aktion aus");
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("[1] Spielen");
        Console.WriteLine("[2] Beenden");
        Console.ResetColor();
        Console.WriteLine();

        Console.Write("Eingabe: ");
        int input = Convert.ToInt32(Console.ReadLine());
        bool end = false;
        switch (input)
        {
            case 1:
                Console.Clear();
                StartGame();
                break;
            case 2:
                end = true;
                break;
            default:
                Console.Clear();
                Console.WriteLine("Ungültige Eingabe. Bitte versuche es erneut.");
                MainMenu();
                break;
        }

        if (end)
        {
            Console.Clear();
            Console.WriteLine("Das Spiel wird beendet...");
            Environment.Exit(0);
        }
        Console.Clear();
    }
}
static void StartGame()
{
   string[] words = new string[]
   {
     "Apfel",
    "Banane",
    "Computer",
    "Tastatur",
    "Maus",
    "Monitor",
    "Fenster",
    "Schreibtisch",
    "Stuhl",
    "Lampe",
    "Buch",
    "Seite",
    "Ordner",
    "Drucker",
    "Kabel",
    "Netzwerk",
    "Server",
    "Router",
    "Firewall",
    "Software",
    "Hardware",
    "Programm",
    "Code",
    "Variable",
    "Methode",
    "Klasse",
    "Objekt",
    "Array",
    "Schleife",
    "Bedingung",
    "Fehler",
    "Debugging",
    "Projekt",
    "Version",
    "Update",
    "System",
    "Benutzer",
    "Passwort",
    "Sicherheit",
    "Datenbank",
    "Abfrage",
    "Tabelle",
    "Spalte",
    "Zeile",
    "Index",
    "Backup",
    "Restore",
    "Prozess",
    "Thread",
    "Speicher",
    "Festplatte",
    "Cloud",
    "Internet",
    "Browser",
    "Website",
    "Domain",
    "Adresse",
    "Protokoll",
    "Verschluesselung",
    "Zugriff",
    "Rechte",
    "Administrator",
    "Benutzerkonto",
    "Login",
    "Logout",
    "Token",
    "Schnittstelle",
    "API",
    "Framework",
    "Bibliothek",
    "Kompilieren",
    "Ausfuehren",
    "Konsole",
    "Fensterrahmen",
    "Eingabe",
    "Ausgabe",
    "Parameter",
    "Rueckgabewert",
    "Ereignis",
    "Listener",
    "Controller",
    "Modell",
    "Ansicht",
    "Architektur",
    "Pattern",
    "Singleton",
    "Repository",
    "Service",
    "Test"

   };
    Random rnd = new Random();
    int index = rnd.Next(0,words.Length);
    string word = words[index].ToLower();
    GameLoop(word);

    
    
    }
    static void GameLoop(string word)
    {
        int lives = 6;
        string hiddenword = "";
        for (int i = 0; i < word.Length; i++)
        {
            hiddenword += "_";
        }
        while (true)
        {
             Console.Clear();
            Console.WriteLine("Wort: " + hiddenword);
            Console.Write("noch übrige Leben: ");

        for(int i = 0; i < lives; i++)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("X ");
            Console.ResetColor();
        }

        Console.WriteLine();
        Console.Write("Buchstabe eingeben: ");
        char input = Convert.ToChar(Console.ReadLine().ToLower());

        bool foundCharakterinWord = false;
        for(int i = 0; i< word.Length; i++)
        {
            if(word[i] == input)
            {
                
                foundCharakterinWord = true;
                break;
            }
        }
        string tempHiddenWord = hiddenword;
        hiddenword = "";
        if (foundCharakterinWord)
        {
            for (int i = 0; i < word.Length; i++)
            {
                if (word[i] == input)
                {
                    hiddenword += input;
                }
                else if(tempHiddenWord[i] != '_')
                    
                {
                    hiddenword += tempHiddenWord[i];
                }
                else
                {
                    hiddenword += "_";
                }

            }
        }
        if(hiddenword == word)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Herzlichen Glückwunsch! Du hast das Wort erraten: " + word);
            Console.ResetColor();
            Console.ReadKey();
            break;
        }
        else
        {
            hiddenword = tempHiddenWord;
            if(lives > 0)
            {
                lives--;
            }
            else
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Game Over! Das Wort war: " + word);
                Console.ResetColor();
                Console.ReadKey();
                break;
            }
        }
      


    }
}