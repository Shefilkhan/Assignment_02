/*
FILE: Program.cs
PROJECT: PROG2126 – WINDOWS NETWORK PROGRAMMING / A02 – TCPIP
PROGRAMMER: Shefilkhan Firozkhan, Shreyans Kalpesh, Chase McCash
FIRST VERSION: 2026-02-10
DESCRIPTION: TCP server entry point. Starts a TcpListener, accepts clients forever (until shutdown),
spawns a handler task per client, and periodically prints an idle status message when no clients are connected.
*/

using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace A02Server
{
    internal class Program
    {
        private const int ServerPort = 5000;
        private static readonly IPAddress ServerIp = IPAddress.Any;
        private const int IdleStatusDelayMs = 5000;

        private static int _activeClientCount = 0;

        /*
        FUNCTION: Main
        DESCRIPTION:
        Initializes the server repository and TCP listener, starts an idle-status printer task,
        and then accepts clients continuously until the server stops. Ensures resources are
        cleaned up on exit.
        PARAMETERS:
        args - string[] - Command-line arguments (not used).
        RETURNS:
        Task - Completes when the server shuts down.
        */
        private static async Task Main(string[] args)
        {
            // Repository used by client handlers to load game files from the application directory.
            GameFileRepository repository = new GameFileRepository(AppContext.BaseDirectory);

            TcpListener? listener = null;
            CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
            CancellationToken cancellationToken = cancellationTokenSource.Token;

            try
            {
                // Start listening for incoming TCP connections.
                listener = new TcpListener(ServerIp, ServerPort);
                listener.Start();

                Console.WriteLine("Server started on {0}:{1}", ServerIp, ServerPort);

                // Background task: periodically prints a message when no clients are connected.
                Task idlePrinterTask = PrintIdleStatusAsync(cancellationToken);

                // Main server loop: accept and service clients until cancelled/stopped.
                await AcceptClientsForeverAsync(listener, repository, cancellationToken);

                // Signal shutdown and wait for the idle printer to stop.
                cancellationTokenSource.Cancel();
                await idlePrinterTask;
            }
            catch (Exception ex)
            {
                Console.WriteLine("SERVER ERROR: " + ex.Message);
            }
            finally
            {
                // Ensure listener is stopped and the CTS is disposed.
                try { listener?.Stop(); } catch { }
                cancellationTokenSource.Dispose();
            }
        }

        /*
        FUNCTION: AcceptClientsForeverAsync
        DESCRIPTION:
        Accepts client connections in a loop. For each accepted client, assigns a unique client number,
        increments the active client count, and starts a background task to run the ClientHandler.
        Decrements the active client count when the handler completes.
        PARAMETERS:
        listener - TcpListener - Listener used to accept incoming TCP clients.
        repository - GameFileRepository - Repository passed to handlers for file operations.
        cancellationToken - CancellationToken - Signals when the server should stop accepting clients.
        RETURNS:
        Task - Runs until cancellation is requested or the listener is disposed/stopped.
        */
        private static async Task AcceptClientsForeverAsync(
            TcpListener listener,
            GameFileRepository repository,
            CancellationToken cancellationToken)
        {
            int clientIdSeed = 0;

            while (!cancellationToken.IsCancellationRequested)
            {
                TcpClient? tcpClient = null;

                try
                {
                    // Block until a client connects (or the listener is stopped).
                    tcpClient = await listener.AcceptTcpClientAsync();

                    // Assign a unique client number and track active clients (thread-safe).
                    int clientNumber = Interlocked.Increment(ref clientIdSeed);
                    Interlocked.Increment(ref _activeClientCount);

                    Console.WriteLine("Client {0} connected at {1}",
                        clientNumber,
                        DateTime.Now.ToString("HH:mm:ss"));

                    // Create the per-client handler responsible for serving requests.
                    ClientHandler handler = new ClientHandler(clientNumber, tcpClient, repository);

                    // Fire-and-forget: run client handling on a background task so the server can accept more clients.
                    _ = Task.Run(async () =>
                    {
                        try
                        {
                            await handler.RunAsync();
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Client {0} ERROR: {1}", clientNumber, ex.Message);
                        }
                        finally
                        {
                            // Always decrement active count when a client session ends.
                            Interlocked.Decrement(ref _activeClientCount);
                        }
                    });
                }
                catch (ObjectDisposedException)
                {
                    // Expected when the listener is stopped during shutdown.
                    break;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Accept error: " + ex.Message);

                    // Cleanup partially accepted client on error.
                    try { tcpClient?.Close(); } catch { }
                }
            }
        }

        /*
        FUNCTION: PrintIdleStatusAsync
        DESCRIPTION:
        Periodically checks the number of active clients. If there are zero active clients,
        prints a "Waiting for clients..." message. Delays between checks using a cancellable delay.
        PARAMETERS:
        cancellationToken - CancellationToken - Cancels the loop and the delay.
        RETURNS:
        Task - Runs until cancellation is requested.
        */
        private static async Task PrintIdleStatusAsync(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                // Read active client count safely without locking.
                int count = Volatile.Read(ref _activeClientCount);

                if (count == 0)
                {
                    Console.WriteLine("Waiting for clients... ({0})", DateTime.Now.ToString("HH:mm:ss"));
                }

                try
                {
                    // Wait before checking again; cancel immediately on shutdown.
                    await Task.Delay(IdleStatusDelayMs, cancellationToken);
                }
                catch (TaskCanceledException)
                {
                    // Delay was cancelled during shutdown.
                    break;
                }
            }
        }
    }
}
