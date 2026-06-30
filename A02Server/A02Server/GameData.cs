/*
FILE: GameData.cs
PROJECT: PROG2126 – WINDOWS NETWORK PROGRAMMING / A02 – TCPIP
PROGRAMMER: Shefilkhan Firozkhan, Shreyans Kalpesh, Chase McCash
FIRST VERSION: 2026-02-10
DESCRIPTION: Data model for a single game dataset. Stores the puzzle string, the declared word count,
and the list of valid words loaded from a game data file.
*/

using System;
using System.Collections.Generic;

namespace A02Server
{
    internal class GameData
    {
        internal string Puzzle { get; private set; }
        internal int WordCount { get; private set; }
        internal List<string> Words { get; private set; }

        /*
        FUNCTION: GameData (Constructor)
        DESCRIPTION:
        Initializes a new GameData object containing the puzzle text, the declared number of words,
        and the list of valid words for the game.
        PARAMETERS:
        puzzle - string - The puzzle string (e.g., letters/grid/seed text depending on game format).
        wordCount - int - The declared number of valid words expected for the puzzle.
        words - List<string> - The list of valid words associated with the puzzle.
        RETURNS:
        None.
        */
        internal GameData(string puzzle, int wordCount, List<string> words)
        {
            Puzzle = puzzle;
            WordCount = wordCount;
            Words = words;
        }
    }
}
