# TCP/IP Word Puzzle Game (WPF Client & Asynchronous Socket Server)

> [!NOTE]
> This project is a college academic assignment completed for the **PROG2126 – Windows Network Programming** course at Conestoga College.

---

## 👥 Contributors (Programmers)
* **Shefilkhan Firozkhan**
* **Shreyans Kalpesh**
* **Chase McCash**

---

## 📝 Project Description

This application implements a multi-threaded, asynchronous, timed **Word Puzzle Game** using a custom TCP/IP socket protocol. It consists of a backend C# console server and a Windows Presentation Foundation (WPF) GUI client.

### How it Works:
1. **Server Startup**: The backend console server starts, binds a `TcpListener` on port `5000`, and loads dictionary puzzle files (containing a puzzle seed string and a list of valid matching words) from the `GameData` folder.
2. **Client Connection**: When a WPF client connects, the server spawns a dedicated `ClientHandler` on a background thread (`Task.Run`) to handle communication asynchronously.
3. **Game Session Protocol**:
   - The server selects a random game data puzzle and transmits the puzzle string and the count of hidden valid words to the client.
   - The client UI populates these details and starts a countdown timer.
   - The player enters word guesses into the WPF interface. Each submission is sent over the TCP socket stream.
   - The server processes the guess: checks if the word is in the valid list, ensures it hasn't been guessed yet, and responds with `True` (correct/found), `False` (incorrect or duplicate), or `GAME_OVER` if conditions are met.
4. **End Game**: When the timer expires or all hidden words are successfully guessed, the game ends. A "Game Over" window popup is presented to the user to choose either `PLAY_AGAIN` (which starts a new session with a new puzzle) or `DISCONNECT` (which closes the TCP socket and exits the application).

---

## 🛠️ Technology Stack
* **Language**: C# (.NET Framework / .NET Core)
* **Networking**: `System.Net.Sockets` (`TcpListener`, `TcpClient`, `NetworkStream`)
* **Asynchronous Programming**: Tasks and Task-based Asynchronous Pattern (`async/await`)
* **Client UI**: Windows Presentation Foundation (WPF) XAML
* **Configuration**: `App.config` configuration settings

---

## 📂 Project Directory Structure

```text
Assignment_02/
├── A02Server/               # C# Console TCP/IP Server Project
│   ├── A02Server/
│   │   ├── ClientHandler.cs # Serves individual client streams & implements protocol
│   │   ├── GameData.cs      # Data model representing puzzle & word lists
│   │   ├── GameFileRepository.cs # Manages reading puzzle files from disk
│   │   ├── GameSession.cs   # Tracks session state, guesses, and timer
│   │   ├── Program.cs       # Server entry point, TcpListener loop
│   │   └── A02Server.csproj
│   └── A02Server.slnx       # Solution configuration file
│
├── A02_Client/              # WPF Client Project
│   ├── A02_Client/
│   │   ├── MainWindow.xaml  # Main UI gameplay layout
│   │   ├── MainWindow.xaml.cs # Client socket connection, input handlers, & timer
│   │   ├── GameOverWindow.xaml # popup dialog on game termination
│   │   ├── GameOverWindow.xaml.cs
│   │   └── A02_Client.csproj
│   └── A02_Client.sln       # Solution file
│
├── GameData/                # Puzzle dictionary text files
│   ├── String1.txt
│   ├── String2.txt
│   ├── String3.txt
│   └── String4.txt
│
└── A02Report.pdf            # Assignment document / report detailing architecture
```

---

## 🏁 Getting Started

### 📋 Prerequisites
* [.NET 8.0 SDK / .NET Framework SDK](https://dotnet.microsoft.com/)
* [Visual Studio 2022](https://visualstudio.microsoft.com/) with workload ".NET Desktop Development" (for WPF application development)

### 💻 Running the Application

1. **Launch the Server**:
   - Open a terminal at the project directory and build/run the server:
     ```bash
     cd A02Server/A02Server
     dotnet run
     ```
   - The server will start and print `Server started on 0.0.0.0:5000`, periodically showing `Waiting for clients...` status when no players are active.

2. **Launch the Client**:
   - In another terminal (or inside Visual Studio), build and run the client:
     ```bash
     cd A02_Client/A02_Client
     dotnet run
     ```
   - The client UI will open, automatically establish a TCP connection to `127.0.0.1:5000`, receive the puzzle, and start the timer.
