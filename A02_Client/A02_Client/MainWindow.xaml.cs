/*
* FILE : MainWindow.xaml.cs
* PROJECT : PROG2126 - A02 - TCP/IP
* PROGRAMMER : Chase McCash, Shefilkhan Firozkhan, Shreyans Kalpesh
* FIRST VERSION : 2026-02-08
* DESCRIPTION :
* This file contains the logic for the main window of the word puzzle game
*/

using System.Configuration;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace A02_Client
{
    public partial class MainWindow : Window
    {
        //Set up TCP/IP connection variables
        TcpClient client;
        StreamReader reader;
        StreamWriter writer;

        DispatcherTimer gameTimer;

        //Set up game variables
        int totalWords;
        int correctCount;
        int secondsRemaining = 120;

        //Guessed word banks
        List<string> correctWords = new();
        List<string> incorrectWords = new();

        public MainWindow()
        {
            InitializeComponent();
            btnSubmit.Click += BtnSubmit_Click;

            StartClient();
        }

        // FUNCTION : StartClient
        // DESCRIPTION :
        // This method creates the TCP/IP connection between this client and the server
        // PARAMETERS : None
        // RETURNS : None
        async void StartClient()
        {
            try
            {
                //Create TCP/IP connection
                string ip = ConfigurationManager.AppSettings["ServerIP"];
                int port = int.Parse(ConfigurationManager.AppSettings["ServerPort"]);

                client = new TcpClient();
                await client.ConnectAsync(ip, port);

                NetworkStream stream = client.GetStream();
                reader = new StreamReader(stream);
                writer = new StreamWriter(stream) { AutoFlush = true };

                //Wait for servers initial response
                await ReceiveInitial();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
            return;
        }

        // FUNCTION : Recieve Initial
        // DESCRIPTION :
        // This method parses the initial game setup response from the server
        // PARAMETERS : None
        // RETURNS : None
        async System.Threading.Tasks.Task ReceiveInitial()
        {
            //Save puzzle string and total hidden word count
            string puzzle = await reader.ReadLineAsync();
            string count = await reader.ReadLineAsync();

            totalWords = int.Parse(count);

            //Set up game, clear previous game data if rerunning
            Dispatcher.Invoke(() =>
            {
                ServerTextBox.Text = puzzle;
                ProgressTextBox.Text = $"0 / {totalWords}";

                CorrectTextBox.Clear();
                IncorrectTextBox.Clear();

                correctWords.Clear();
                incorrectWords.Clear();

                secondsRemaining = 60;
                StartTimer();
            });
            return;
        }

        // FUNCTION : StartTimer
        // DESCRIPTION :
        // This method starts a timer to let the client know roughly when the game is over
        // PARAMETERS : None
        // RETURNS : None
        void StartTimer()
        {
            gameTimer?.Stop();

            gameTimer = new DispatcherTimer();
            gameTimer.Interval = TimeSpan.FromSeconds(1);

            //Set up timer countdown for game
            gameTimer.Tick += (_, __) =>
            {
                secondsRemaining--;
                TimerTextBlock.Text = $"Seconds Remaining: {secondsRemaining:00}";

                if (secondsRemaining <= 0)
                {
                    gameTimer.Stop();
                }
            };
            //Start timer
            gameTimer.Start();
            return;
        }

        // FUNCTION : btnSubmit_Click
        // DESCRIPTION :
        // This method sends the client guessed word to the server to check if it is correct
        // PARAMETERS :
        // object sender : standard WPF arguement
        // RoutedEventArgs e : standard WPF arguement
        // RETURNS : None
        async void BtnSubmit_Click(object sender, RoutedEventArgs e)
        {
            bool doSubmit = true;
            ClearError();

            string guess = GuessTextBox.Text.Trim();

            //If word is too short, don't submit
            if (guess.Length < 3)
            {
                ShowError("Word must be longer than 3 letters.");
                //Use doSubmit to prevent message sending
                doSubmit = false;
            }
            //If word is too long, don't submit
            if (guess.Length > 30)
            {
                ShowError("Word must be shorter than 30 letters.");
                doSubmit = false;
            }
            //If no text is entered, don't submit
            if (string.IsNullOrWhiteSpace(guess))
            {
                ShowError("Guess cannot be empty.");
                doSubmit = false;
            }
            //If word has already been guessed, don't submit
            if (correctWords.Contains(guess) || incorrectWords.Contains(guess))
            {
                ShowError("Word already guessed.");
                doSubmit = false;
            }
            //Check doSubmit here to avoid wasting server resources with guranteeed incorrect guesses
            if (doSubmit)
            {
                try
                {
                    await writer.WriteLineAsync(guess);

                    string response = await reader.ReadLineAsync();

                    //If game is over, handle it
                    if (response == "GAME_OVER")
                    {
                        HandleGameOver();
                        doSubmit = false;
                    }

                    if (doSubmit)
                    {
                        bool isCorrect = bool.Parse(response);

                        //If word was correct, add it to the bank and increment the correct word counter
                        if (isCorrect)
                        {
                            correctWords.Add(guess);
                            CorrectTextBox.AppendText(guess + Environment.NewLine);
                            correctCount++;
                        }
                        //If not, add it to the other bank and continue
                        else
                        {
                            incorrectWords.Add(guess);
                            IncorrectTextBox.AppendText(guess + Environment.NewLine);
                        }
                        //Update word counter and clear guess box
                        ProgressTextBox.Text = $"{correctCount} / {totalWords}";
                        GuessTextBox.Clear();
                    }
                }
                catch (Exception ex)
                {
                    ShowError(ex.Message);
                }
            }
            return;
        }

        // FUNCTION : HandleGameOver
        // DESCRIPTION :
        // This method stops the game and displays the game over screen
        // PARAMETERS : None
        // RETURNS : None
        async void HandleGameOver()
        {
            gameTimer.Stop();

            //REMINDER: no var variables allowed
            GameOverWindow window = new GameOverWindow();
            window.ShowDialog();

            //Send play again or disconnect message depending on what user chooses
            if (window.PlayAgain)
            {
                await writer.WriteLineAsync("PLAY_AGAIN");
                await ReceiveInitial();
            }
            else
            {
                await writer.WriteLineAsync("DISCONNECT");
                client.Close();
                Close();
            }
            return;
        }

        // FUNCTION : ShowError
        // DESCRIPTION :
        // This method displays error messages to the user in the dedicated error text block
        // PARAMETERS :
        // string meg : The custom error message to display
        // RETURNS : None
        void ShowError(string msg)
        {
            //Display error to user
            ErrorTextBlock.Text = msg;
            ErrorTextBlock.Visibility = Visibility.Visible;
            return;
        }

        // FUNCTION : ClearError
        // DESCRIPTION :
        // This method hides the error message from the user when it is no longer relevant
        // PARAMETERS : None
        // RETURNS : None
        void ClearError()
        {
            //Hide error from user once no longer needed
            ErrorTextBlock.Visibility = Visibility.Collapsed;
            return;
        }
    }
}