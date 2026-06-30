/*
FILE: GameSession.cs
PROJECT: PROG2126 – WINDOWS NETWORK PROGRAMMING / A02 – TCPIP
PROGRAMMER: Shefilkhan Firozkhan, Shreyans Kalpesh, Chase McCash
FIRST VERSION: 2026-02-10
DESCRIPTION:
Represents a single timed word-game session. Tracks valid words, words found so far,
guess count, and whether the session has ended due to time expiring or all words found.
*/

using System;
using System.Collections.Generic;

namespace A02Server
{
    internal enum SessionReply
    {
        Found,
        NotFound,
        GameOver
    }

    internal class GameSession
    {
        private readonly HashSet<string> _validWords;
        private readonly HashSet<string> _foundWords;
        private readonly int _timeLimitSeconds;

        private int _submittedGuessCount;
        private bool _timeExpired;

        internal DateTime StartTime { get; private set; }

        internal int SubmittedGuessCount
        {
            get { return _submittedGuessCount; }
        }

        internal bool TimeExpired
        {
            get { return _timeExpired; }
        }

        /*
        FUNCTION: GameSession (Constructor)
        DESCRIPTION:
        Initializes a new game session by loading all valid words from the provided GameData,
        setting the time limit, and initializing counters/state. StartTime is set to the current time.
        PARAMETERS:
        gameData - GameData - Contains the list of valid words for the session.
        timeLimitSeconds - int - Maximum allowed session time in seconds before the session ends.
        RETURNS:
        None.
        */
        internal GameSession(GameData gameData, int timeLimitSeconds)
        {
            _validWords = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            _foundWords = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            // Load all valid words into a lookup set for fast membership checks.
            for (int i = 0; i < gameData.Words.Count; i++)
            {
                _validWords.Add(gameData.Words[i]);
            }

            _timeLimitSeconds = timeLimitSeconds;
            _submittedGuessCount = 0;
            _timeExpired = false;
            StartTime = DateTime.Now;
        }

        /*
        FUNCTION: ProcessGuess
        DESCRIPTION:
        Processes a user guess and returns whether it was found, not found, or if the game is already over.
        Increments the submitted guess count for each processed guess. If the guess is a valid word and
        has not been found previously, it is added to the found set.
        PARAMETERS:
        guess - string - The word submitted by the client.
        RETURNS:
        SessionReply - Found if the guess is a new valid word, NotFound otherwise, or GameOver if the session ended.
        */
        internal SessionReply ProcessGuess(string guess)
        {
            SessionReply reply = SessionReply.NotFound;

            // Do not accept guesses if the session has already ended.
            if (IsGameOver())
            {
                return SessionReply.GameOver;
            }

            // Track total number of guesses submitted.
            _submittedGuessCount++;

            // Validate guess and ensure duplicates are not counted as "Found".
            if (_validWords.Contains(guess) && !_foundWords.Contains(guess))
            {
                _foundWords.Add(guess);
                reply = SessionReply.Found;
            }
            else
            {
                reply = SessionReply.NotFound;
            }

            // Re-check end conditions after processing this guess.
            if (IsGameOver())
            {
                return SessionReply.GameOver;
            }

            return reply;
        }

        /*
        FUNCTION: IsGameOver
        DESCRIPTION:
        Determines whether the session has ended. A session ends if the time limit is reached or
        if all valid words have been found. Updates the TimeExpired flag when time ends the game.
        PARAMETERS:
        None.
        RETURNS:
        bool - True if the session is over; otherwise false.
        */
        private bool IsGameOver()
        {
            // Compute elapsed time since session start.
            TimeSpan elapsed = DateTime.Now - StartTime;

            // End session if time limit reached.
            if (elapsed.TotalSeconds >= _timeLimitSeconds)
            {
                _timeExpired = true;
                return true;
            }

            // End session if all words are found.
            if (_foundWords.Count >= _validWords.Count)
            {
                _timeExpired = false;
                return true;
            }

            return false;
        }
    }
}
