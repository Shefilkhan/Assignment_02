/*
FILE: GameFileRepository.cs
PROJECT: PROG2126 – WINDOWS NETWORK PROGRAMMING / A02 – TCPIP
PROGRAMMER: Shefilkhan Firozkhan, Shreyans Kalpesh, Chase McCash
FIRST VERSION: 2026-02-10
DESCRIPTION: Loads and manages available game data files from the GameData folder. Provides a method
to retrieve a random game dataset and parses game files into GameData objects.
*/

using System;
using System.Collections.Generic;
using System.IO;

namespace A02Server
{
    internal class GameFileRepository
    {
        private const string GameDataFolderName = "GameData";
        private const string GameFilePattern = "*.txt";
        private const int ExpectedMinimumFiles = 4;

        private readonly List<string> _filePaths;
        private readonly Random _random;

        /*
        FUNCTION: GameFileRepository (Constructor)
        DESCRIPTION:
        Initializes the repository by scanning the GameData folder within the provided base directory
        and collecting all matching game data file paths. Prints a warning if fewer than the expected
        number of files are found.
        PARAMETERS:
        baseDirectory - string - Base directory used to locate the GameData folder.
        RETURNS:
        None.
        */
        internal GameFileRepository(string baseDirectory)
        {
            _filePaths = new List<string>();
            _random = new Random();

            // Build the absolute path to the game data folder.
            string gameDataFolderPath = Path.Combine(baseDirectory, GameDataFolderName);

            // Populate list of available game data files.
            if (Directory.Exists(gameDataFolderPath))
            {
                string[] files = Directory.GetFiles(gameDataFolderPath, GameFilePattern, SearchOption.TopDirectoryOnly);

                for (int i = 0; i < files.Length; i++)
                {
                    _filePaths.Add(files[i]);
                }
            }

            // Warn if minimum expected files are not present (server can still run with fewer).
            if (_filePaths.Count < ExpectedMinimumFiles)
            {
                Console.WriteLine("WARNING: Expected at least {0} game data files in {1} folder.",
                    ExpectedMinimumFiles,
                    GameDataFolderName);
            }
        }

        /*
        FUNCTION: GetRandomGameData
        DESCRIPTION:
        Selects a random game data file from the repository and loads it into a GameData object.
        Throws an exception if no game data files are available.
        PARAMETERS:
        None.
        RETURNS:
        GameData - A randomly selected and loaded game dataset.
        */
        internal GameData GetRandomGameData()
        {
            // No files available: cannot serve a game session.
            if (_filePaths.Count == 0)
            {
                throw new InvalidOperationException(
                    $"No game data files found. Please add {GameFilePattern} files inside the '{GameDataFolderName}' folder.");
            }

            // Choose a random file and load it.
            int index = _random.Next(0, _filePaths.Count);
            string path = _filePaths[index];

            return LoadGameData(path);
        }

        /*
        FUNCTION: LoadGameData
        DESCRIPTION:
        Reads and parses a game data file into a GameData object. The expected file format is:
        - Line 1: puzzle string
        - Line 2: expected word count (integer)
        - Line 3+: words (one per line)
        Ignores blank/whitespace-only word lines. If parsing fails, word count defaults to 0.
        PARAMETERS:
        path - string - Full file path of the game data file to load.
        RETURNS:
        GameData - Parsed puzzle, word count, and word list from the file.
        */
        private GameData LoadGameData(string path)
        {
            // Read all lines from the specified game data file.
            List<string> lines = new List<string>(File.ReadAllLines(path));

            string puzzle = string.Empty;
            int wordCount = 0;
            List<string> words = new List<string>();

            // Ensure minimum required lines are present (puzzle + count).
            if (lines.Count >= 2)
            {
                puzzle = lines[0];

                // Parse declared word count from line 2.
                string countLine = lines[1].Trim();
                if (!int.TryParse(countLine, out wordCount))
                {
                    wordCount = 0;
                }

                // Parse words from remaining lines.
                for (int i = 2; i < lines.Count; i++)
                {
                    string word = lines[i].Trim();

                    if (!string.IsNullOrWhiteSpace(word))
                    {
                        words.Add(word);
                    }
                }
            }

            return new GameData(puzzle, wordCount, words);
        }
    }
}
