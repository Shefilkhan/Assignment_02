/*
FILE: ClientHandler.cs
PROJECT: PROG2126 – WINDOWS NETWORK PROGRAMMING / A02 – TCPIP
PROGRAMMER: Shefilkhan Firozkhan, Shreyans Kalpesh, Chase McCash
FIRST VERSION: 2026-02-10
DESCRIPTION: Handles a single TCP client connection. For each session, sends puzzle data to the client,
receives guesses line-by-line, responds with Found/NotFound results, and manages the end-of-game
protocol (GAME_OVER + PLAY_AGAIN decision).
*/

using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace A02Server
{
    internal class ClientHandler
    {
        private const int SessionTimeLimitSeconds = 60;
        private const int StreamBufferSize = 1024;

        private readonly int _clientNumber;
        private readonly TcpClient _tcpClient;
        private readonly GameFileRepository _repository;

        /*
        FUNCTION: ClientHandler (Constructor)
        DESCRIPTION:
        Initializes a per-client handler that will communicate with the client over TCP and use the
        repository to load game data files.
        PARAMETERS:
        clientNumber - int - Unique server-assigned client identifier used for logging.
        tcpClient - TcpClient - The connected TCP client socket.
        repository - GameFileRepository - Repository used to select and load game data for sessions.
        RETURNS:
        None.
        */
        internal ClientHandler(int clientNumber, TcpClient tcpClient, GameFileRepository repository)
        {
            _clientNumber = clientNumber;
            _tcpClient = tcpClient;
            _repository = repository;
        }

        /*
        FUNCTION: RunAsync
        DESCRIPTION:
        Main client service loop. Creates a NetworkStream with UTF-8 StreamReader/StreamWriter, then
        repeatedly starts a new game session by sending the puzzle and word count. Receives guesses
        from the client until the session ends (GAME_OVER) and then reads the client's decision to
        PLAY_AGAIN or disconnect. Cleans up the client connection on exit.
        PARAMETERS:
        None.
        RETURNS:
        Task - Completes when the client disconnects or an error occurs.
        */
        internal async Task RunAsync()
        {
            try
            {
                // Obtain the client's network stream for reading/writing.
                using NetworkStream networkStream = _tcpClient.GetStream();

                // Use buffered UTF-8 text I/O for line-based protocol messages.
                using StreamReader reader = new StreamReader(networkStream, Encoding.UTF8, false, StreamBufferSize, leaveOpen: true);
                using StreamWriter writer = new StreamWriter(networkStream, Encoding.UTF8, StreamBufferSize, leaveOpen: true)
                {
                    AutoFlush = true
                };

                bool connected = true;

                // Outer loop continues until the client disconnects or chooses not to play again.
                while (connected)
                {
                    // Start a new session with a random game file.
                    GameData gameData = _repository.GetRandomGameData();
                    GameSession session = new GameSession(gameData, SessionTimeLimitSeconds);

                    Console.WriteLine("Client {0}: session started at {1}",
                        _clientNumber,
                        session.StartTime.ToString("HH:mm:ss"));

                    // Send puzzle header data to client (protocol: puzzle line, then word count line).
                    await writer.WriteLineAsync(gameData.Puzzle);
                    await writer.WriteLineAsync(gameData.WordCount.ToString());

                    bool sessionActive = true;

                    // Session loop: read guesses until session ends or client disconnects.
                    while (sessionActive)
                    {
                        string? guessLine = await reader.ReadLineAsync();

                        // Null indicates the remote endpoint disconnected.
                        if (guessLine == null)
                        {
                            connected = false;
                            sessionActive = false;
                            break;
                        }

                        string guess = guessLine.Trim();

                        // Process the guess and determine server reply.
                        SessionReply reply = session.ProcessGuess(guess);

                        if (reply == SessionReply.GameOver)
                        {
                            // Notify client that the current session ended.
                            await writer.WriteLineAsync("GAME_OVER");

                            // Log whether time expired or all words were found.
                            if (session.TimeExpired)
                            {
                                Console.WriteLine("Client {0}: time over, waiting for response.", _clientNumber);
                            }
                            else
                            {
                                Console.WriteLine("Client {0}: all words found, waiting for response.", _clientNumber);
                            }

                            Console.WriteLine("Client {0}: words submitted = {1}",
                                _clientNumber,
                                session.SubmittedGuessCount);

                            // Client must respond with PLAY_AGAIN or disconnect/anything else.
                            string? responseLine = await reader.ReadLineAsync();

                            if (responseLine == null)
                            {
                                connected = false;
                                sessionActive = false;
                                break;
                            }

                            string response = responseLine.Trim().ToUpperInvariant();

                            if (response == "PLAY_AGAIN")
                            {
                                // Client chose to start a new session.
                                Console.WriteLine("Client {0}: selected YES (play again).", _clientNumber);
                                sessionActive = false;
                            }
                            else
                            {
                                // Any other response is treated as "no" and the client is disconnected.
                                Console.WriteLine("Client {0}: selected NO and disconnected.", _clientNumber);
                                connected = false;
                                sessionActive = false;
                            }
                        }
                        else
                        {
                            // For non-game-over guesses, respond True/False depending on match status.
                            if (reply == SessionReply.Found)
                            {
                                await writer.WriteLineAsync(bool.TrueString);
                            }
                            else
                            {
                                await writer.WriteLineAsync(bool.FalseString);
                            }
                        }
                    }
                }
            }
            catch (IOException ex)
            {
                Console.WriteLine("Client {0}: connection error: {1}", _clientNumber, ex.Message);
            }
            catch (SocketException ex)
            {
                Console.WriteLine("Client {0}: socket error: {1}", _clientNumber, ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Client {0}: unexpected error: {1}", _clientNumber, ex.Message);
            }
            finally
            {
                // Always close the TCP client to release socket resources.
                try { _tcpClient.Close(); } catch { }
            }
        }
    }
}
