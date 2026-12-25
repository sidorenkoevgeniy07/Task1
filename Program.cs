using System;
using System.Collections;
using System.Linq;
using System.Threading;

bool gameOn = false;
string[,] messages = {
    { "Select option:\n1 - Start game\n2 - Change Language\n3 - Exit\n-> ", "Выберите пункт:\n1 - Начать игру\n2 - Изменить язык\n3 - Выйти\n-> " },
    { "Input key word:", "Введите ключевое слово:"},
    { "Word's length must be between 8 and 30 symbols. Try again:", "Длина слова должна быть от 8 до 30 символов. Попробуйте еще раз:" },
    { "Word must consist of letters. Try again:", "Слово должно состоять только из букв. Попробуйте еще раз:" },
    { "Player's {0} word:", "Слово игрока {0}:" },
    { "This word was already used. Try again:", "Это слово уже использовалось. Попробуйте еще раз:" },
    { "This word is invalid. Try again:", "Это слово не подходит. Попробуйте еще раз:" },
    { "Times up.\nPlayer {0} lost.", "Время вышло.\nИгрок {0} проиграл." }
};
char[,] letters = {
    { 'a', 'z' },
    { 'а', 'ё' }
};
Language language = Language.ENGLISH;

// Main loop
while (true) {
    Console.Clear();
    Console.Write(messages[0, (int)language]);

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
        Timer timer = new Timer(timerCallback, playerTurn, 5000, Timeout.Infinite); // Starting 5 sec timer
        usedWords.Add(InputWord(playerTurn, usedWords)); // Adding inputed word to a list of alrady used words
        playerTurn = playerTurn == 1 ? 2 : 1; // Changing player's turn
        timer.Dispose();
    }
}

string InputKeyWord() {
    Console.WriteLine(messages[1, (int)language]);
    string keyWord;

    while (true) {
        keyWord = Console.ReadLine();

        // Converting to lower case
        keyWord = keyWord.ToLower();

        // Checking for the correct length
        if (keyWord.Length < 8 || keyWord.Length > 30) {
            Console.WriteLine("\n" + messages[2, (int)language]);
            continue;
        }

        // Checking whether the word consist only of letters
        bool onlyLetters = true;
        foreach (char symbol in keyWord) {
            if (symbol < letters[(int)language, 0] || symbol > letters[(int)language, 1]) {
                onlyLetters = false;
                break;
            }
        }
        if (!onlyLetters) {
            Console.WriteLine("\n" + messages[3, (int)language]);
            continue;
        }

        // If everything good, then loop breaks
        break;
    }

    return keyWord;
}

string InputWord(int player, List<String> usedWords) {
    Console.WriteLine("\n" + messages[4, (int)language], player);
    string word;

    while (true) {
        word = Console.ReadLine();

        // If the timer run out, ignore inputed word;
        if (!gameOn) {
            return "";
        }

        if (word.Length == 0) {
            continue;
        }

        // Converting to lower case
        word = word.ToLower();

        // Checking if the word was already used before
        bool isCorrect = true;
        foreach (string usedWord in usedWords) {
            if (word == usedWord) {
                isCorrect = false;
                break;
            }
        }
        if (!isCorrect) {
            Console.WriteLine("\n" + messages[5, (int)language]);
            continue;
        }

        // Checking if the word consists only of letter from key word
        int symbolPosition;
        string keyWord = usedWords[0];
        foreach (char symbol in word) {
            if ((symbolPosition = keyWord.IndexOf(symbol)) != -1) {
                keyWord = keyWord.Substring(0, symbolPosition) + keyWord.Substring(symbolPosition + 1);
            }
            else {
                isCorrect = false;
            }
        }
        if (!isCorrect) {
            Console.WriteLine("\n" + messages[6, (int)language]);
            continue;
        }

        // If everything good, then loop breaks
        break;
    }

    return word;
}

void GameOver(object obj) {
    Console.WriteLine("\n" + messages[7, (int)language], obj);
    gameOn = false; // ending game
}

void ChangeLanguage() {
    language = language + 1;
    if (language == Language.LENGTH) {
        language = Language.ENGLISH;
    }
}

enum Language { ENGLISH, RUSSIAN, LENGTH }


