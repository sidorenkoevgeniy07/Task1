using System;
using System.Collections;
using System.Linq;
using System.Threading;
using System.Globalization;
using Task1;
using System.Text;

bool gameOn = false;
Resource.Culture = new CultureInfo("en");

// Main loop
while (true) {
    Console.Clear();
    Console.Write(Resource.Menu);

    // Getting player's input
    int option;
    try {
        option = int.Parse(Console.ReadLine());
        if (option < 1 || option > 3) {
            throw new Exception();
        }
    }
    catch {
        continue;
    }
    
    switch (option) {
        case 1:
            StartGame();
            break;
        case 2:
            ChangeLanguage();
            break;
        case 3:
            return 0;
    }
}

void StartGame() {
    List<string> usedWords = new List<string>(5);
    int playerTurn = 1;
    TimerCallback timerCallback = new TimerCallback(GameOver);

    // Input key word
    Console.Clear();
    usedWords.Add(InputKeyWord());
    gameOn = true;

    // Input words by turns
    // Loop will stop when a timer runs out
    while (gameOn) {
        Timer timer = new Timer(timerCallback, playerTurn, 10000, Timeout.Infinite); // Starting 10 sec timer
        usedWords.Add(InputWord(playerTurn, usedWords)); // Adding inputed word to a list of alrady used words
        playerTurn = playerTurn == 1 ? 2 : 1; // Changing player's turn
        timer.Dispose();
    }
}

string InputKeyWord() {
    Console.WriteLine(Resource.KeyWord);
    string keyWord;

    while (true) {
        keyWord = Console.ReadLine();

        // Converting to lower case
        keyWord = keyWord.ToLower();

        // Checking if key word is correct
        if (CheckKeyWord(keyWord)) {
            break;
        }
    }

    return keyWord;
}

bool CheckKeyWord(string keyWord) {
    // Checking for the correct length
    if (keyWord.Length < 8 || keyWord.Length > 30) {
        Console.WriteLine("\n" + Resource.KeyWordLength);
        return false;
    }

    // Checking whether the word consist only of letters
    foreach (char letter in keyWord) {
        if (Resource.AllowedLetters.IndexOf(letter) == -1) {
            Console.WriteLine("\n" + Resource.KeyWordLetters);
            return false;
        }
    }

    // If everything good, then return true
    return true;
}

string InputWord(int player, List<String> usedWords) {
    Console.WriteLine("\n" + Resource.Word, player);
    string word;
    StringBuilder tempWord = new StringBuilder();

    while (true) {
        word = "";
        tempWord.Clear();

        // Reading characters one at a time
        // Loop ends when player presses "Enter" or when timer goes off
        while (gameOn) {
            if (Console.KeyAvailable) {
                ConsoleKeyInfo key = Console.ReadKey();

                if (key.Key == ConsoleKey.Enter) {
                    word = tempWord.ToString();
                    Console.WriteLine();
                    break;
                }
                if (key.Key == ConsoleKey.Backspace) {
                    if (tempWord.Length > 0) {
                        tempWord.Remove(tempWord.Length - 1, 1);
                        Console.Write(" \b");
                    }
                }
                else {
                    tempWord.Append(key.KeyChar);
                }
            }
        }

        // Happens when timer goes off
        if (!gameOn) {
            Thread.Sleep(3000); // Stoping main thread to give player time to see who lost 

            // Clearing input buffer
            while (Console.KeyAvailable) {
                Console.ReadKey(true);
            }
            return "";
        }

        // Converting to lower case
        word = word.ToLower();

        // Checking if word is correct
        if (CheckWord(word, usedWords)) {
            break;
        }
    }

    return word;
}

bool CheckWord(String word, List<string> usedWords) {
    if (word.Length == 0) {
        return false;
    }

    // Checking if the word was already used before
    foreach (string usedWord in usedWords) {
        if (word == usedWord) {
            Console.WriteLine("\n" + Resource.WordUsed);
            return false;
        }
    }

    // Checking if the word consists only of letter from key word
    int letterPosition;
    string keyWord = usedWords[0];
    foreach (char letter in word) {
        if ((letterPosition = keyWord.IndexOf(letter)) != -1) {
            keyWord = keyWord.Substring(0, letterPosition) + keyWord.Substring(letterPosition + 1);
        }
        else {
            Console.WriteLine("\n" + Resource.WordInvalid);
            return false;
        }
    }

    // If everything good, then return true
    return true;
}

void GameOver(object obj) {
    Console.WriteLine("\n" + Resource.TimesUp, obj);
    gameOn = false; // ending game
}

void ChangeLanguage() {
    if (Resource.Culture.Name == "en") {
        Resource.Culture = new CultureInfo("ru");
    }
    else {
        Resource.Culture = new CultureInfo("en"); // default language
    }
    
}


